---
layout: default
title: Introduction
description: "What Hyperbee.Collections is and what it adds to a .NET project."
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

## Next steps

- [Getting Started](Getting-Started.html) shows how to install the package and write a first example.
- [Overview](Overview.html) helps you choose a type.
