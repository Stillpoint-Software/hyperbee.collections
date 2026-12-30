---
layout: default
title: Ordered Dictionary
description: "A dictionary that keeps insertion order for projects on netstandard2.1, and how to move to the type built into .NET 9 and later."
nav_order: 9
---

# Ordered Dictionary

`OrderedDictionary<TKey, TValue>` is a dictionary that keeps the order in which you added the keys. You can also read, insert, and remove
by index.

It is only in the `netstandard2.1` build of the package. It is not thread-safe. For signatures, see the
[OrderedDictionary reference](reference/Ordered-Dictionary.html).

## Check which type you get

| Your project targets | Use |
|----------------------|-----|
| `netstandard2.1`, or .NET 8 and earlier | `Hyperbee.Collections.OrderedDictionary<TKey, TValue>` |
| .NET 9 | The built-in `System.Collections.Generic.OrderedDictionary<TKey, TValue>`. The package's type is there too, so write the full namespace. |
| .NET 10 and later | The built-in type. The package doesn't include its own. |

## Add and read values

```csharp
using Hyperbee.Collections;

var steps = new OrderedDictionary<string, int>();
steps.Add( "build", 10 );
steps.Add( "test", 20 );
steps.Insert( 0, "restore", 5 );

foreach ( var (name, seconds) in steps )
    Console.WriteLine( $"{name}: {seconds}" );

// Output:
// restore: 5
// build: 10
// test: 20
```

Setting `steps["build"]` again changes the value and keeps its place.

## Use the index

```csharp
using Hyperbee.Collections;

var steps = new OrderedDictionary<string, int> { ["build"] = 10, ["test"] = 20 };

Console.WriteLine( steps[1] );                   // 20
Console.WriteLine( steps.IndexOfKey( "test" ) ); // 1

steps.RemoveAt( 0 );
Console.WriteLine( steps.ContainsKey( "build" ) ); // False
```

`IndexOfKey`, `Insert`, `Remove`, and `RemoveAt` take longer as the dictionary grows. So does setting the value of a key that exists.

If the keys are `int`, `dictionary[1]` means the second item, not the key `1`. Cast to `IDictionary<int, TValue>` to use the key.

`Keys` and `Values` don't promise insertion order. Enumerate the dictionary itself when order matters.

## Move to the built-in type

| Hyperbee.Collections | Built in |
|----------------------|----------|
| `dictionary[index]` | `dictionary.GetAt( index )` |
| `dictionary[index] = value` | `dictionary.SetAt( index, value )` |
| `IndexOfKey( key )` | `IndexOf( key )` |
| `Insert( index, key, value )` | The same |
| `RemoveAt( index )` | The same |
