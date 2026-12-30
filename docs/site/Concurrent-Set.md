---
layout: default
title: ConcurrentSet
description: "A thread-safe set for .NET built on ConcurrentDictionary, with TryAdd, TryRemove, Contains, and custom equality comparers."
parent: Reference
nav_order: 2
---

# ConcurrentSet

`ConcurrentSet<T>` is a set that several threads can use at the same time without a lock. It is based on `ConcurrentDictionary`.

It implements `ICollection<T>`, not `ISet<T>`, so it has no union or intersection methods.

**Namespace:** `Hyperbee.Collections`

## Usage examples

### Add and remove items

`TryAdd` and `TryRemove` return `false` when there is nothing to do:

```csharp
using Hyperbee.Collections;

var set = new ConcurrentSet<string>();

Console.WriteLine( set.TryAdd( "a" ) );      // True
Console.WriteLine( set.TryAdd( "a" ) );      // False
Console.WriteLine( set.Contains( "a" ) );    // True
Console.WriteLine( set.TryRemove( "a" ) );   // True
Console.WriteLine( set.TryRemove( "a" ) );   // False
Console.WriteLine( set.IsEmpty );            // True
```

`Add` does not throw when the item is already there. Items can't be `null`.

### Do something once for each item

Exactly one thread gets `true` for each item. Use that to process an item once, even when several threads find it:

```csharp
using Hyperbee.Collections;

var seen = new ConcurrentSet<int>();
var processed = 0;

Parallel.For( 0, 1000, i =>
{
    if ( seen.TryAdd( i % 10 ) )
        Interlocked.Increment( ref processed );
} );

Console.WriteLine( processed ); // 10
```

Don't call `Contains` and then `TryAdd` for this. Another thread can add the item between the two calls.

### Choose how items are compared

```csharp
using Hyperbee.Collections;

var set = new ConcurrentSet<string>( StringComparer.OrdinalIgnoreCase );
set.TryAdd( "Host" );

Console.WriteLine( set.Contains( "HOST" ) ); // True
```

### Start from a collection

Repeated items are added once:

```csharp
using Hyperbee.Collections;

var set = new ConcurrentSet<int>( [1, 2, 2, 3] );

Console.WriteLine( set.Count ); // 3
```

### Enumerate the items

You can enumerate the set while other threads change it. The order is not guaranteed. The items are the ones that were in the set when you
started.

```csharp
using Hyperbee.Collections;

var set = new ConcurrentSet<int>( [1, 2, 3] );

foreach ( var item in set )
    set.TryRemove( item );

Console.WriteLine( set.Count ); // 0
```

## ConcurrentSet&lt;T&gt;

```csharp
public class ConcurrentSet<T> : IConcurrentSet<T>
```

All members are thread-safe. Items can't be `null`.

### Constructors

```csharp
public ConcurrentSet();
public ConcurrentSet( IEnumerable<T> collection );
public ConcurrentSet( IEqualityComparer<T> comparer );
public ConcurrentSet( IEnumerable<T> collection, IEqualityComparer<T> comparer );
```

A `null` collection or comparer throws an `ArgumentNullException`.

### Properties

```csharp
public int Count { get; }
public bool IsEmpty { get; }
public bool IsReadOnly { get; }
```

`Count` locks the whole set for a moment. To check for an empty set, use `IsEmpty`. `IsReadOnly` is always `false`.

### Add and TryAdd

```csharp
public void Add( T item );
public bool TryAdd( T item );
```

Add an item. `TryAdd` returns `false` if the set already contains it. `Add` does nothing in that case, and doesn't throw.

### Remove and TryRemove

```csharp
public bool Remove( T item );
public bool TryRemove( T item );
```

Remove an item. Both return `false` if the set doesn't contain it.

### Contains

```csharp
public bool Contains( T item );
```

Returns `false` for `null`.

### Clear

```csharp
public void Clear();
```

Removes all items.

### CopyTo

```csharp
public void CopyTo( T[] array, int arrayIndex );
```

Copies the items into `array`, starting at `arrayIndex`. The order is not guaranteed.

| Exception | When |
|-----------|------|
| `ArgumentNullException` | `array` is `null` |
| `ArgumentOutOfRangeException` | `arrayIndex` is negative or past the end of the array |
| `ArgumentException` | The items don't fit |

### GetEnumerator

```csharp
public IEnumerator<T> GetEnumerator();
```

Enumerates a copy of the items, made when the enumeration starts. The order is not guaranteed.

## IConcurrentSet&lt;T&gt;

```csharp
public interface IConcurrentSet<T> : ICollection<T>
{
    bool IsEmpty { get; }
    bool TryAdd( T item );
    bool TryRemove( T item );
}
```
