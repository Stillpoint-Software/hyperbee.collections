---
layout: default
title: Getting Started
description: "Install Hyperbee.Collections, find the right namespace, and write a first example."
parent: Guide
nav_order: 2
---

# Getting Started

## Install

```bash
dotnet add package Hyperbee.Collections
```

The package targets `net11.0`, `net10.0`, and `netstandard2.1`. Projects on .NET 8 and .NET 9 get the `netstandard2.1` build.

## Namespaces

| Namespace | What is in it |
|-----------|---------------|
| `Hyperbee.Collections` | Every collection type except the pooled ones. |
| `Hyperbee.Collections.ArrayPool` | `PooledArray<T>` and `PooledStack<T>`. |
| `Hyperbee.Collections.Extensions` | [Extension methods](Extension-Methods.html), such as `Enter` for a `LinkedDictionary`. |

## Write your first example

This program keeps default settings in one layer, and masks one of them for a while:

```csharp
using Hyperbee.Collections;
using Hyperbee.Collections.Extensions;

var settings = new LinkedDictionary<string, string>();

settings.Push( "defaults", new Dictionary<string, string>
{
    ["host"] = "localhost",
    ["port"] = "5432"
} );

using ( settings.Enter( new Dictionary<string, string> { ["host"] = "prod-db" } ) )
{
    Console.WriteLine( settings["host"] ); // prod-db
    Console.WriteLine( settings["port"] ); // 5432
}

Console.WriteLine( settings["host"] ); // localhost
```

## Next steps

- Choose a type in the [Overview](Overview.html).
- Each page in the reference starts with usage examples, followed by the signatures and exceptions.
