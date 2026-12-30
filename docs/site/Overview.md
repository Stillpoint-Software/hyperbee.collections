---
layout: default
title: Overview
description: "Choose the right type in Hyperbee.Collections, and see which types threads can share and which targets they support."
parent: Guide
nav_order: 3
---

# Overview

## Choose a type

| You want to | Use |
|-------------|-----|
| Find many phrases in a text at once | [`AhoCorasickTrie<TTag>`](AhoCorasick-Trie.html) |
| Share a set between threads | [`ConcurrentSet<T>`](Concurrent-Set.html) |
| Add and remove at both ends of a list | [`Deque<T>`](Deque.html) |
| Know whether two items belong to the same group | [`DisjointSet<T>`](Disjoint-Set.html) |
| Read dictionary values as properties | [`DynamicDictionary`](Dynamic-Dictionary-Base.html) |
| Mask values for a while, then restore them | [`LinkedDictionary<TKey, TValue>`](Linked-Dictionary.html) |
| Keep a dictionary in insertion order before .NET 9 | [`OrderedDictionary<TKey, TValue>`](Ordered-Dictionary.html) |
| Keep a set in insertion order | [`OrderedSet<T>`](Ordered-Set.html) |
| Build a temporary list without allocating an array | [`PooledArray<T>`](Pooled-Array.html) |
| Use a temporary stack without allocating an array | [`PooledStack<T>`](Pooled-Stack.html) |

## Thread safety

| Type | Can threads share it? |
|------|-----------------------|
| `ConcurrentSet<T>` | Yes. |
| `LinkedDictionary<TKey, TValue>` | Single calls are safe. All threads share the same layers, so a layer that one thread pushes masks values for every thread. |
| `AhoCorasickTrie<TTag>` | Yes, for searching, after the [first search has finished](AhoCorasick-Trie.html#search-from-several-threads). |
| All other types | No. Use a lock. |

## Target frameworks

The package has builds for `net11.0`, `net10.0`, and `netstandard2.1`. The types are the same in each, with one exception:
`OrderedDictionary<TKey, TValue>` is only in the `netstandard2.1` build, because .NET 9 and later have a
[built-in one](Ordered-Dictionary.html#check-which-type-you-get).
