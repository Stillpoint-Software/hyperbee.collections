---
layout: default
title: Deque
description: "A double-ended queue for .NET that adds and removes items at both ends and implements IList, so items can also be read by index."
parent: Reference
nav_order: 3
---

# Deque

`Deque<T>` is a [double-ended queue](https://en.wikipedia.org/wiki/Double-ended_queue): a list where adding and removing at either end is
fast. It implements `IList<T>`, so you can also read and change items by index.

It is not thread-safe.

**Namespace:** `Hyperbee.Collections`

## Usage examples

### Add and remove at both ends

```csharp
using Hyperbee.Collections;

var deque = new Deque<string>();
deque.AddLast( "b" );
deque.AddLast( "c" );
deque.AddFirst( "a" );

Console.WriteLine( string.Join( ", ", deque ) ); // a, b, c
Console.WriteLine( deque.RemoveFirst() );        // a
Console.WriteLine( deque.RemoveLast() );         // c
Console.WriteLine( deque.Count );                // 1
```

`RemoveFirst` and `RemoveLast` throw an `InvalidOperationException` when the deque is empty. Check `IsEmpty` first.

### Look at the ends without removing them

There is no peek method. Read the first and last index:

```csharp
using Hyperbee.Collections;

var deque = new Deque<int>( [1, 2, 3] );

if ( !deque.IsEmpty )
{
    Console.WriteLine( deque[0] );  // 1
    Console.WriteLine( deque[^1] ); // 3
}
```

On an empty deque, both throw an `IndexOutOfRangeException`.

### Use it as a queue or a stack

| You want | Add with | Remove with |
|----------|----------|-------------|
| A queue (first in, first out) | `AddLast` | `RemoveFirst` |
| A stack (last in, first out) | `AddLast` | `RemoveLast` |

If you only need one of these, use the built-in `Queue<T>` or `Stack<T>`.

### Keep the last few items

```csharp
using Hyperbee.Collections;

var recent = new Deque<int>();

for ( var i = 1; i <= 10; i++ )
{
    if ( recent.Count == 3 )
        recent.RemoveFirst();

    recent.AddLast( i );
}

Console.WriteLine( string.Join( ", ", recent ) ); // 8, 9, 10
```

### Add several items

`AddRangeFirst` and `AddRangeLast` both keep the order of the items you pass:

```csharp
using Hyperbee.Collections;

var deque = new Deque<int>( [3, 4] );
deque.AddRangeFirst( [1, 2] );
deque.AddRangeLast( [5, 6] );

Console.WriteLine( string.Join( ", ", deque ) ); // 1, 2, 3, 4, 5, 6
```

These methods read the collection more than once. Pass a list or an array, not a query that is expensive to run.

### Change items in the middle

```csharp
using Hyperbee.Collections;

var deque = new Deque<string>( ["a", "b", "d"] );
deque.Insert( 2, "c" );
deque[0] = "A";

Console.WriteLine( string.Join( ", ", deque ) ); // A, b, c, d
```

`Insert`, `InsertRange`, `RemoveAt`, and `RemoveRange` move the items on the shorter side of the change, so they take longer in a large deque
than changes at the ends.

### Set the capacity

The deque grows when it is full. If you know how many items you will add, set the capacity to avoid copying. It is rounded up to a power of
two.

```csharp
using Hyperbee.Collections;

var deque = new Deque<int>( 1000 );

Console.WriteLine( deque.Capacity ); // 1024
```

## Deque&lt;T&gt;

```csharp
public class Deque<T> : IList<T>
```

### Constructors

```csharp
public Deque();
public Deque( int capacity );
public Deque( IEnumerable<T> collection );
```

The default capacity is 16. A negative capacity throws an `ArgumentOutOfRangeException`.

### Properties

```csharp
public int Count { get; }
public bool IsEmpty { get; }
public int Capacity { get; set; }
public bool IsReadOnly { get; }
```

`Capacity` is how many items fit before the deque grows. A value that you set is rounded up to a power of two. A negative value throws an
`ArgumentOutOfRangeException`, and a value below `Count` throws an `InvalidOperationException`. `IsReadOnly` is always `false`.

### Read and set by index

```csharp
public T this[int index] { get; set; }

public T GetAt( int index );
public void SetAt( int index, T item );
```

The front is index `0`. `GetAt` and `SetAt` do the same as the indexer. An index outside the deque throws an
`IndexOutOfRangeException`.

### Add at an end

```csharp
public void AddFirst( T item );
public void AddLast( T item );
public void Add( T item );
```

`Add` does the same as `AddLast`.

### Remove at an end

```csharp
public T RemoveFirst();
public T RemoveLast();
```

Remove an item and return it. Both throw an `InvalidOperationException` if the deque is empty.

### Add a range

```csharp
public void AddRange( IEnumerable<T> collection );

public void AddRangeFirst( IEnumerable<T> collection );
public void AddRangeFirst( IEnumerable<T> collection, int fromIndex, int count );

public void AddRangeLast( IEnumerable<T> collection );
public void AddRangeLast( IEnumerable<T> collection, int fromIndex, int count );
```

Add items in the order of the collection. `AddRange` does the same as `AddRangeLast`. `fromIndex` and `count` select a part of the collection.

These methods enumerate the collection more than once.

### Insert

```csharp
public void Insert( int index, T item );

public void InsertRange( int index, IEnumerable<T> collection );
public void InsertRange( int index, IEnumerable<T> collection, int fromIndex, int count );
```

Insert before the item at `index`. Use `Count` to insert at the end.

| Exception | When |
|-----------|------|
| `IndexOutOfRangeException` | `index` is negative or more than `Count` |
| `ArgumentOutOfRangeException` | `fromIndex` is outside the collection |

If `count` is more than the items that are left in the collection, the rest is added.

### Remove

```csharp
public bool Remove( T item );
public void RemoveAt( int index );
public void RemoveRange( int index, int count );
```

`Remove` removes the first item that is equal, and returns `false` if there is none.

| Exception | When |
|-----------|------|
| `InvalidOperationException` | The deque is empty (`RemoveAt`, `RemoveRange`) |
| `IndexOutOfRangeException` | `index` is negative, or the range goes past the end |
| `ArgumentOutOfRangeException` | `count` is negative (`RemoveRange`) |

### Search

```csharp
public bool Contains( T item );
public int IndexOf( T item );
```

`IndexOf` returns `-1` if the item isn't found. Items are compared with `EqualityComparer<T>.Default`.

### Clear, CopyTo, and GetEnumerator

```csharp
public void Clear();
public void CopyTo( T[] array, int arrayIndex );
public IEnumerator<T> GetEnumerator();
```

`Clear` keeps the capacity. `CopyTo` throws an `ArgumentNullException` for a `null` array, an `ArgumentOutOfRangeException` for a negative
index, and an `ArgumentException` if the items don't fit. Enumeration goes from front to back. Don't change the deque while you enumerate it.
