---
layout: default
title: Pooled Array
description: "A growable array for .NET that rents its storage from ArrayPool, to reduce allocations. Supports insert, remove, sort, and spans."
nav_order: 11
---

# Pooled Array

`PooledArray<T>` is a list that rents its storage from `ArrayPool<T>.Shared` instead of allocating it. Use it for temporary lists in code that
runs often.

It is not thread-safe. For signatures, see the [PooledArray reference](reference/Pooled-Array.html).

## Create and dispose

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

## Work with spans

`AsSpan` gives direct access to the items without copying them:

```csharp
using Hyperbee.Collections.ArrayPool;

using var array = new PooledArray<int> { 3, 1, 2 };

var span = array.AsSpan();
span[0] = 30;

Console.WriteLine( array[0] ); // 30
```

Don't use a span after you add items or dispose the array. The storage may already belong to other code.

## Insert and remove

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

## Sort

```csharp
using Hyperbee.Collections.ArrayPool;

using var array = new PooledArray<int> { 3, 1, 2 };
array.Sort( ( x, y ) => x.CompareTo( y ) );

Console.WriteLine( string.Join( ", ", array ) ); // 1, 2, 3
```

## Copy items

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

## Change the size

`Resize` changes `Count`. A smaller size removes items from the end. You can also grow the array by setting an index past the end.

Set every new item yourself when you grow the array. Storage from the pool isn't cleared, so new items can hold values that other code left
there.
