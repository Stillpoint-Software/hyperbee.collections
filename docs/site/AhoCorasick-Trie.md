---
layout: default
title: AhoCorasickTrie
description: "Find every occurrence of many phrases in a text with one pass, using AhoCorasickTrie. Supports tags and case-insensitive matching."
parent: Reference
nav_order: 1
---

# AhoCorasickTrie

`AhoCorasickTrie<TTag>` finds every occurrence of many phrases in a text. It reads the text once, however many phrases you add, and returns
the tag you stored with each phrase. It uses the [Aho-Corasick algorithm](https://en.wikipedia.org/wiki/Aho%E2%80%93Corasick_algorithm).

**Namespace:** `Hyperbee.Collections`

## Usage examples

### Find phrases

Add each phrase with a tag, then call `Find`:

```csharp
using Hyperbee.Collections;

var trie = new AhoCorasickTrie<string>();
trie.Add( "timeout", "network" );
trie.Add( "denied", "security" );

foreach ( var match in trie.Find( "access denied after timeout" ) )
    Console.WriteLine( $"{match.Tag} at {match.Index}, length {match.Length}" );

// Output:
// security at 7, length 6
// network at 20, length 7
```

A tag can be any type, such as an enum, a record, or a delegate. If you add the same phrase twice, each tag is returned.

### Ignore case

```csharp
using Hyperbee.Collections;

var trie = new AhoCorasickTrie<string>( ignoreCase: true );
trie.Add( "error", "alert" );

Console.WriteLine( trie.Find( "ERROR: disk full" ).Count() ); // 1
```

Characters are compared in lowercase, with the rules of the invariant culture.

### Search without tags

Use the class without a type argument when you only need the positions:

```csharp
using Hyperbee.Collections;

var text = "one fish, two fish";

var trie = new AhoCorasickTrie();
trie.Add( "fish" );
trie.Add( "two" );

foreach ( var match in trie.Find( text ) )
    Console.WriteLine( text.Substring( match.Index, match.Length ) );

// Output:
// fish
// two
// fish
```

### Handle matches that overlap

`Find` returns every match, including matches inside other matches. They come in the order in which they end. When several end at the same
character, the longest comes first.

```csharp
using Hyperbee.Collections;

var trie = new AhoCorasickTrie<string>();
trie.Add( "he", "he" );
trie.Add( "she", "she" );
trie.Add( "hers", "hers" );

foreach ( var match in trie.Find( "ushers" ) )
    Console.WriteLine( $"{match.Tag} at {match.Index}, overlap {match.Overlap}" );

// Output:
// she at 1, overlap 0
// he at 2, overlap 1
// hers at 2, overlap 0
```

`Overlap` is more than `0` when the match is the end of a longer piece of text that is also the start of a phrase. Here, `he` is the end of `she`.
The longer piece doesn't have to become a match itself.

To keep only the leftmost, longest matches, sort them and skip the ones that start too early:

```csharp
using Hyperbee.Collections;

var trie = new AhoCorasickTrie<string>();
trie.Add( "New York", "city" );
trie.Add( "New York Times", "newspaper" );
trie.Add( "Times", "word" );

var next = 0;

foreach ( var match in trie.Find( "The New York Times" ).OrderBy( m => m.Index ).ThenByDescending( m => m.Length ) )
{
    if ( match.Index < next )
        continue;

    Console.WriteLine( match.Tag );
    next = match.Index + match.Length;
}

// Output:
// newspaper
```

### Match whole words only

`Find` also matches inside words. Check the characters around a match to keep whole words:

```csharp
using Hyperbee.Collections;

var text = "a cat in a category";

var trie = new AhoCorasickTrie();
trie.Add( "cat" );

var words = trie.Find( text ).Where( IsWholeWord );
Console.WriteLine( words.Count() ); // 1

bool IsWholeWord( FindResult<string> match )
{
    var end = match.Index + match.Length;

    return ( match.Index == 0 || !char.IsLetterOrDigit( text[match.Index - 1] ) )
        && ( end == text.Length || !char.IsLetterOrDigit( text[end] ) );
}
```

### Stop after the first match

`Find` searches as you enumerate it. If you only need to know whether any phrase occurs, use `Any`, and the rest of the text is not read:

```csharp
using Hyperbee.Collections;

var trie = new AhoCorasickTrie();
trie.Add( "error" );

Console.WriteLine( trie.Find( "error: disk full" ).Any() ); // True
```

If that is all you need, [`SearchValues<string>`](https://learn.microsoft.com/dotnet/api/system.buffers.searchvalues) on .NET 9 or later is a
better fit.

### Search from several threads

The first search after a call to `Add` builds the links between phrases. Add every phrase and run one search before you share the trie. After
that, searches only read the trie, so threads can search it at the same time.

```csharp
using Hyperbee.Collections;

var trie = new AhoCorasickTrie();
trie.Add( "error" );
trie.Add( "warning" );

_ = trie.Find( "x" ).Any(); // builds the links

var lines = new[] { "error 1", "ok", "warning 2" };
Console.WriteLine( lines.AsParallel().Count( line => trie.Find( line ).Any() ) ); // 2
```

Don't call `Add` while a search is running.

## AhoCorasickTrie&lt;TTag&gt;

```csharp
public class AhoCorasickTrie<TTag>
```

### Constructors

```csharp
public AhoCorasickTrie();
public AhoCorasickTrie( bool ignoreCase );
```

Without `ignoreCase`, the trie is case-sensitive. With `true`, characters are compared after `char.ToLowerInvariant`.

### Add

```csharp
public void Add( string match, TTag tag );
```

Adds a phrase and the tag to return with it. You can add more phrases after a search.

- Adding a phrase again adds a second tag. Both are returned for each match.
- An empty phrase never matches.
- A `null` phrase throws a `NullReferenceException`.

### Find

```csharp
public IEnumerable<FindResult<TTag>> Find( string text );
```

Returns every match, including overlapping ones, in the order in which they end. When several end at the same character, the longest comes
first.

- The search runs while you enumerate the result, and again each time you enumerate it.
- The first search after `Add` also builds the links between phrases. That step is not thread-safe.
- A `null` text throws a `NullReferenceException` when you enumerate the result.

## AhoCorasickTrie

```csharp
public class AhoCorasickTrie : AhoCorasickTrie<string>
```

The same trie with `string` tags, and a method to add a phrase without a tag.

```csharp
public AhoCorasickTrie();
public AhoCorasickTrie( bool ignoreCase );

public void Add( string match );
```

The `Tag` of a phrase added this way is `null`.

## FindResult&lt;TTag&gt;

```csharp
public struct FindResult<TTag>
{
    public int Index;
    public int Length;
    public int Overlap;
    public TTag Tag;
}
```

| Field | Description |
|-------|-------------|
| `Index` | Where the match starts in the text. |
| `Length` | The length of the phrase. |
| `Overlap` | `0` when no longer piece of text that ends at the same character is the start of a phrase. Otherwise, the number of longer pieces that are. |
| `Tag` | The tag added with the phrase. |
