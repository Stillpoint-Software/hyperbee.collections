---
layout: default
title: AhoCorasickTrie Reference
description: "Signatures and rules for AhoCorasickTrie: constructors, Add, Find, and the fields of FindResult."
parent: Reference
nav_order: 1
---

# AhoCorasickTrie Reference

**Namespace:** `Hyperbee.Collections`

Guide: [AhoCorasick Trie](../AhoCorasick-Trie.html)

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
