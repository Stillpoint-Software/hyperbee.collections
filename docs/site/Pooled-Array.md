---
layout: default
title: PooledArray
description: "A growable array for .NET that rents its storage from ArrayPool, to reduce allocations. Supports insert, remove, sort, and spans."
parent: Reference
nav_order: 9
---

# PooledArray

`PooledArray<T>` is a list that rents its storage from `ArrayPool<T>.Shared` instead of allocating it. Use it for temporary lists in code that
runs often.

It is not thread-safe.

**Namespace:** `Hyperbee.Collections.ArrayPool`

## Usage examples

### Create and dispose

Dispose the array to return its storage to the pool:

```csharp
using Hyperbee.Collections.ArrayPool;

using var array = new PooledArray<int>();
array.Add( 1 );
array.Add( 2 );

Console.WriteLine( array.Count ); // 2
Console.WriteLine( array[1] );    // 2
```

After that, every member except `Dispose` throws an `ObjectDisposedException`. If you know how many items you will add, pass the number to the
constructor, so that the array doesn't have to grow.

### Work with spans

`AsSpan` gives direct access to the items without copying them:

```csharp
using Hyperbee.Collections.ArrayPool;

using var array = new PooledArray<int> { 3, 1, 2 };

var span = array.AsSpan();
span[0] = 30;

Console.WriteLine( array[0] ); // 30
```

Don't use a span after you add items or dispose the array. The storage may already belong to other code.

### Insert and remove

```csharp
using Hyperbee.Collections.ArrayPool;

using var array = new PooledArray<int> { 1, 2, 4, 5 };

array.Insert( 2, 3 );
array.Remove( 0 );               // removes by index, not by value
array.Remove( x => x % 2 == 0 ); // removes every even number

Console.WriteLine( string.Join( ", ", array ) ); // 3, 5
```

A predicate can also take an index. It is the index that the item will have after the removals so far, so you can compare an item with the last
one that was kept:

```csharp
using Hyperbee.Collections.ArrayPool;

using var array = new PooledArray<int> { 1, 1, 2, 2, 3 };

// remove repeated neighbors
array.Remove( ( x, i ) => i > 0 && array[i - 1] == x );

Console.WriteLine( string.Join( ", ", array ) ); // 1, 2, 3
```

### Sort

```csharp
using Hyperbee.Collections.ArrayPool;

using var array = new PooledArray<int> { 3, 1, 2 };
array.Sort( ( x, y ) => x.CompareTo( y ) );

Console.WriteLine( string.Join( ", ", array ) ); // 1, 2, 3
```

### Copy items

`CopyTo` with a predicate returns a new `PooledArray<T>`. Dispose that one too:

```csharp
using Hyperbee.Collections.ArrayPool;

using var array = new PooledArray<int> { 1, 2, 3 };
using var large = array.CopyTo( x => x > 1 );

Console.WriteLine( string.Join( ", ", large ) ); // 2, 3
```

To copy a range into an array of your own:

```csharp
using Hyperbee.Collections.ArrayPool;

using var array = new PooledArray<int> { 1, 2, 3 };
var target = new int[2];

array.CopyTo( target, sourceIndex: 1, destinationIndex: 0, count: 2 );

Console.WriteLine( string.Join( ", ", target ) ); // 2, 3
```

### Change the size

`Resize` changes `Count`. A smaller size removes items from the end. You can also grow the array by setting an index past the end.

New items, and items that you skip by setting an index past the end, have the default value of `T`.

## PooledArray&lt;T&gt;

```csharp
public class PooledArray<T> : IDisposable, IReadOnlyList<T>
```

After `Dispose`, every other member throws an `ObjectDisposedException`.

### Constructor

```csharp
public PooledArray( int initialCapacity = 16 );
```

Rents storage for at least `initialCapacity` items from `ArrayPool<T>.Shared`. A negative capacity throws an `ArgumentOutOfRangeException`.

### Count

```csharp
public int Count { get; }
```

The number of items, not the size of the rented storage.

### Indexer

```csharp
public T this[int index] { get; set; }
```

Getting an index outside the array throws an `ArgumentOutOfRangeException`. Setting an index of `Count` or more grows the array, so that `index`
is the last item. The items in between get the default value of `T`.

### Add and Insert

```csharp
public void Add( T item );
public void Insert( int index, T item );
```

`Insert` throws an `ArgumentOutOfRangeException` if `index` is negative or more than `Count`.

### Remove

```csharp
public void Remove( int index );
public void Remove( Func<T, bool> predicate );
public void Remove( Func<T, int, bool> predicate );
```

The first overload removes the item at an index, and throws an `ArgumentOutOfRangeException` for an index outside the array. The others remove
every item for which the predicate returns `true`.

The `int` that the third overload gets is not the old index of the item. It is the number of items kept so far, which is the index the item gets
if it stays.

### Resize

```csharp
public void Resize( int newSize );
```

Sets `Count`. A smaller size removes items from the end. With a larger one, the new items get the default value
of `T`. A negative size throws an `ArgumentOutOfRangeException`.

### Sort

```csharp
public void Sort( Comparison<T> comparison );
```

Sorts the items in place. Items that compare as equal can change their order.

### AsSpan and AsReadOnlySpan

```csharp
public Span<T> AsSpan();
public Span<T> AsSpan( int start, int count );

public ReadOnlySpan<T> AsReadOnlySpan();
public ReadOnlySpan<T> AsReadOnlySpan( int start, int count );
```

Return the items without copying them. If `count` is more than the items that are left after `start`, the span ends at the last item. A `start` that
is negative or more than `Count` throws an `ArgumentOutOfRangeException`.

A span is only valid until the array grows or is disposed.

### CopyTo

```csharp
public PooledArray<T> CopyTo( Func<T, bool> predicate );
```

Returns a new array with the items for which the predicate returns `true`. Dispose it too.

```csharp
public void CopyTo( PooledArray<T> destination, int sourceIndex, int destinationIndex, int count );
public void CopyTo( T[] destination, int sourceIndex, int destinationIndex, int count );
```

Copy a range. A pooled destination doesn't grow, so its `Count` must already be large enough. With an array as destination, a negative `count`
copies everything from `sourceIndex` to the end. A `count` of `0` does nothing.

| Exception | When |
|-----------|------|
| `ArgumentNullException` | `destination` is `null` |
| `ArgumentOutOfRangeException` | `sourceIndex` is outside the array |
| `ArgumentOutOfRangeException` | `count` is negative (pooled destination), or goes past the last item (array destination) |
| `ArgumentException` | `count` goes past the last item (pooled destination), or the destination is too small |

### GetEnumerator

```csharp
public IEnumerator<T> GetEnumerator();
```

Returns the items in order.

### Dispose

```csharp
public void Dispose();
```

Clears the storage and returns it to the pool. Calling it again does nothing.
