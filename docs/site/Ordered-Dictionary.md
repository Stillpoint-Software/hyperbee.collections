---
layout: default
title: OrderedDictionary
description: "A dictionary that keeps insertion order for projects on netstandard2.1, and how to move to the type built into .NET 9 and later."
parent: Reference
nav_order: 7
---

# OrderedDictionary

`OrderedDictionary<TKey, TValue>` is a dictionary that keeps the order in which you added the keys. You can also read, insert, and remove
by index.

It is only in the `netstandard2.1` build of the package. It is not thread-safe.

**Namespace:** `Hyperbee.Collections`

## Usage examples

### Check which type you get

| Your project targets | Use |
|----------------------|-----|
| `netstandard2.1`, or .NET 8 and earlier | `Hyperbee.Collections.OrderedDictionary<TKey, TValue>` |
| .NET 9 | The built-in `System.Collections.Generic.OrderedDictionary<TKey, TValue>`. The package's type is there too, so write the full namespace. |
| .NET 10 and later | The built-in type. The package doesn't include its own. |

### Add and read values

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

### Use the index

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

### Move to the built-in type

| Hyperbee.Collections | Built in |
|----------------------|----------|
| `dictionary[index]` | `dictionary.GetAt( index )` |
| `dictionary[index] = value` | `dictionary.SetAt( index, value )` |
| `IndexOfKey( key )` | `IndexOf( key )` |
| `Insert( index, key, value )` | The same |
| `RemoveAt( index )` | The same |

These types are only in the `netstandard2.1` build. On .NET 9 and later, use the built-in
[`System.Collections.Generic.OrderedDictionary<TKey, TValue>`](https://learn.microsoft.com/dotnet/api/system.collections.generic.ordereddictionary-2).

## OrderedDictionary&lt;TKey, TValue&gt;

```csharp
public class OrderedDictionary<TKey, TValue> : IOrderedDictionary<TKey, TValue>
```

### Constructors

```csharp
public OrderedDictionary();
public OrderedDictionary( int capacity );
public OrderedDictionary( IEqualityComparer<TKey> comparer );
public OrderedDictionary( int capacity, IEqualityComparer<TKey> comparer );
```

A negative capacity throws an `ArgumentOutOfRangeException`. A `null` comparer means the default one.

### Properties

```csharp
public int Count { get; }
public bool IsReadOnly { get; }
public ICollection<TKey> Keys { get; }
public ICollection<TValue> Values { get; }
```

The order of `Keys` and `Values` is not guaranteed. `IsReadOnly` is always `false`.

### Indexers

```csharp
public TValue this[TKey key] { get; set; }
public TValue this[int index] { get; set; }
```

By key: getting a key that doesn't exist throws a `KeyNotFoundException`. Setting one adds it at the end. Setting a key that exists keeps its
place.

By index: gets or sets the value at a position, and keeps the key. An index outside the dictionary throws an `ArgumentOutOfRangeException`.

When `TKey` is `int`, `dictionary[1]` uses the second one. Cast to `IDictionary<int, TValue>` to use the key.

### Add and Insert

```csharp
public void Add( TKey key, TValue value );
public void Insert( int index, TKey key, TValue value );
```

`Add` adds at the end. `Insert` adds before `index`. Both throw an `ArgumentException` if the key exists. `Insert` throws an
`ArgumentOutOfRangeException` if `index` is negative or more than `Count`.

### Remove, RemoveAt, and Clear

```csharp
public bool Remove( TKey key );
public void RemoveAt( int index );
public void Clear();
```

`Remove` returns `false` if the key doesn't exist. `RemoveAt` throws an `ArgumentOutOfRangeException` for an index outside the dictionary.

### Search

```csharp
public bool ContainsKey( TKey key );
public bool TryGetValue( TKey key, out TValue value );
public int IndexOfKey( TKey key );
```

`IndexOfKey` returns `-1` if the key doesn't exist. It checks the keys one by one.

### Enumerate

Enumerating the dictionary returns the items in order.

## IOrderedDictionary&lt;TKey, TValue&gt;

```csharp
public interface IOrderedDictionary<TKey, TValue> : IDictionary<TKey, TValue>
{
    TValue this[int index] { get; set; }

    void Insert( int index, TKey key, TValue value );
    int IndexOfKey( TKey key );
    void RemoveAt( int index );
}
```
