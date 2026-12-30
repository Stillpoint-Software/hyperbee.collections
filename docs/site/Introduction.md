---
layout: default
title: Introduction
description: "What Hyperbee.Collections is, what it adds to a .NET project, and when to use it or a built-in type."
parent: Guide
nav_order: 1
---

# Introduction

Hyperbee.Collections is a small package of additional .NET collection classes. They work next to the built-in ones and use the same interfaces,
such as `IDictionary<TKey, TValue>`, `IList<T>`, and `ICollection<T>`, so they fit into code you already have.

The package has:

- **Dictionaries** with scopes, with values you can read as properties, or with a fixed order.
- **Sets** that threads can share, that keep insertion order, or that track groups of connected items.
- **A double-ended queue** that you can also read by index.
- **A phrase search** that finds many phrases in a text in one pass.
- **Pooled collections** that rent their storage instead of allocating it.
- **Extension methods** for common .NET types.

It is open source under the MIT license.

## When to use it

**Use Hyperbee.Collections when:**

- You search text for many phrases at once and need to know which phrase matched, and where.
- You need scoped values that can be masked and restored, such as settings or variables.
- You need a double-ended queue, a union-find structure, or a set that threads can share.

**Use something else when:**

- **You only need to know where the first of several phrases occurs.** Use [`SearchValues<string>`](https://learn.microsoft.com/dotnet/api/system.buffers.searchvalues) on .NET 9 or later.
- **You add at one end only.** Use the built-in `Queue<T>` or `Stack<T>`.
- **You need union or intersection on a set shared between threads.** Use a `HashSet<T>` with a lock. `ConcurrentSet<T>` does not implement `ISet<T>`.

## Next steps

- [Getting Started](Getting-Started.html) shows how to install the package and write a first example.
- [Overview](Overview.html) helps you choose a type.
