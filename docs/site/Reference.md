---
layout: default
title: Reference
description: "Look up every public type and member of Hyperbee.Collections, with signatures, defaults, and exceptions."
nav_order: 14
---

# Reference

These pages list the public API, with signatures, defaults, and exceptions. To learn how to use a type, start with its guide.

| Page | Namespace | Covers |
|------|-----------|--------|
| [AhoCorasickTrie](reference/AhoCorasick-Trie.html) | `Hyperbee.Collections` | `AhoCorasickTrie<TTag>`, `AhoCorasickTrie`, `FindResult<TTag>` |
| [ConcurrentSet](reference/Concurrent-Set.html) | `Hyperbee.Collections` | `ConcurrentSet<T>`, `IConcurrentSet<T>` |
| [Deque](reference/Deque.html) | `Hyperbee.Collections` | `Deque<T>` |
| [DisjointSet](reference/Disjoint-Set.html) | `Hyperbee.Collections` | `DisjointSet<T>`, `IDisjointSet<T>` |
| [DynamicDictionary](reference/Dynamic-Dictionary.html) | `Hyperbee.Collections` | `DynamicDictionary`, `DynamicDictionaryBase<TValue>` |
| [LinkedDictionary](reference/Linked-Dictionary.html) | `Hyperbee.Collections` | `LinkedDictionary<TKey, TValue>`, `ILinkedDictionary<TKey, TValue>`, `LinkedDictionaryNode<TKey, TValue>`, `LinkedNode` |
| [OrderedDictionary](reference/Ordered-Dictionary.html) | `Hyperbee.Collections` | `OrderedDictionary<TKey, TValue>`, `IOrderedDictionary<TKey, TValue>` |
| [OrderedSet](reference/Ordered-Set.html) | `Hyperbee.Collections` | `OrderedSet<T>`, `IOrderedSet<T>` |
| [PooledArray](reference/Pooled-Array.html) | `Hyperbee.Collections.ArrayPool` | `PooledArray<T>` |
| [PooledStack](reference/Pooled-Stack.html) | `Hyperbee.Collections.ArrayPool` | `PooledStack<T>` |
| [Extensions](reference/Extensions.html) | `Hyperbee.Collections.Extensions` | Extension methods, `Disposable`, and the `KeyValidator` delegate |

## Conventions

- Members that come unchanged from an interface or a base class of .NET are listed without a signature.
- The package is compiled without nullable annotations, so signatures don't show which arguments can be `null`. The text says so where it
  matters.
