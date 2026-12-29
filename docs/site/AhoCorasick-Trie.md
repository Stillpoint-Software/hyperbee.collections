---
layout: default
title: AhoCorasick Trie
description: "Find every occurrence of many phrases in a text with one pass, using AhoCorasickTrie. Supports tags and case-insensitive matching."
nav_order: 2
---

# AhoCorasick Trie 

The `AhoCorasickTrie` class is an implementation of the Aho-Corasick algorithm for pattern matching in text.
It searches for all phrases in one pass, and returns the tag you added with each phrase.

## Constructors

| Constructor | Description |
|-------------|-------------|
| `AhoCorasickTrie<TTag>()` | Creates a case-sensitive trie that returns a tag of type `TTag` with each match. |
| `AhoCorasickTrie<TTag>(bool ignoreCase)` | Creates a trie that can ignore case. |
| `AhoCorasickTrie()` | Creates a trie with `string` tags. Its `Add(string match)` method adds a phrase without a tag. |

## Methods

| Method | Description |
|--------|-------------|
| `void Add(string match, TTag tag)` | Adds a search phrase, and the tag to return when it is found. |
| `IEnumerable<FindResult<TTag>> Find(string text)` | Finds all matches for the given text. |

## Match Results

| Field | Description |
|-------|-------------|
| `Tag` | The tag added with the phrase. |
| `Index` | Where the match starts in the text. |
| `Length` | The length of the phrase. |
| `Overlap` | `0` for the longest match that ends at this position. Higher for shorter matches that end at the same position. |

## Examples

### Example 1: Basic Usage
```csharp
using Hyperbee.Collections;

var trie = new AhoCorasickTrie<string>();
trie.Add("apple", "fruit");
trie.Add("app", "prefix");
var results = trie.Find("apple pie");
foreach (var result in results)
{
    Console.WriteLine($"Match: {result.Tag}, Index: {result.Index}");
}
```

### Example 2: Case Insensitive Matching
```csharp
var trie = new AhoCorasickTrie<string>(ignoreCase: true);
trie.Add("apple", "fruit");
trie.Add("app", "prefix");
var results = trie.Find("Apple pie");
foreach (var result in results)
{
    Console.WriteLine($"Match: {result.Tag}, Index: {result.Index}");
}
```

### Example 3: Multiple Matches
```csharp
var trie = new AhoCorasickTrie<string>();
trie.Add("he", "pronoun");
trie.Add("she", "pronoun");
trie.Add("his", "pronoun");
trie.Add("hers", "pronoun");
var results = trie.Find("ushers");
foreach (var result in results)
{
    Console.WriteLine($"Match: {result.Tag}, Index: {result.Index}");
}
```

### Example 4: Handling Overlaps
```csharp
var trie = new AhoCorasickTrie<string>();
trie.Add("ab", "prefix");
trie.Add("bc", "suffix");
var results = trie.Find("abc");
foreach (var result in results)
{
    Console.WriteLine($"Match: {result.Tag}, Index: {result.Index}, Overlap: {result.Overlap}");
}
```

### Example 5: Empty Trie
```csharp
var trie = new AhoCorasickTrie<string>();
var results = trie.Find("text");
Console.WriteLine($"Number of matches: {results.Count()}"); // 0
```
