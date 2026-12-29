---
layout: default
title: Pooled Array
description: "A growable array for .NET that rents its storage from ArrayPool, to reduce allocations. Supports insert, remove, sort, and spans."
nav_order: 9
---
# PooledArray
A dynamic array implementation that uses `ArrayPool` for efficient memory management.

## Important
The `PooledArray` class rents its storage from `ArrayPool`. Dispose it to return the array to the pool. Wrap instances in a `using` block or call `Dispose()`.

## Properties

| Property | Description |
|----------|-------------|
| `Count` | The number of items in the array. |
| `this[int index]` | Gets or sets the item at an index. Setting an index past the end grows the array. |

## Methods

| Method | Description |
|--------|-------------|
| `void Add(T item)` | Adds an item to the array. |
| `Span<T> AsSpan()` | Returns the items as a span. Also takes a start and a count. |
| `ReadOnlySpan<T> AsReadOnlySpan()` | Returns the items as a read-only span. Also takes a start and a count. |
| `PooledArray<T> CopyTo(Func<T, bool> predicate)` | Copies items that match the predicate to a new `PooledArray`. Dispose the new array too. |
| `void CopyTo(PooledArray<T> destination, int sourceIndex, int destinationIndex, int count)` | Copies a range of elements from the array to another `PooledArray`. |
| `void CopyTo(T[] destination, int sourceIndex, int destinationIndex, int count)` | Copies a range of elements from the array to a standard array. |
| `void Insert(int index, T item)` | Inserts an item at the specified index. |
| `void Remove(int index)` | Removes the item at the specified index. |
| `void Remove(Func<T, bool> predicate)` | Removes items that match the predicate. |
| `void Remove(Func<T, int, bool> predicate)` | Removes items that match the predicate with index. |
| `void Resize(int newSize)` | Resizes the array to the specified size. |
| `void Sort(Comparison<T> comparison)` | Sorts the elements in the array using the specified comparison. |
| `void Dispose()` | Returns the array to the pool. |

## Examples

### Example 1: Basic Usage
```csharp
using Hyperbee.Collections.ArrayPool;

using (var array = new PooledArray<int>())
{
    array.Add(42);
    Console.WriteLine(array[0]); // 42
}
```

### Example 2: Copying Items
```csharp
using (var array = new PooledArray<int>())
{
    array.Add(1);
    array.Add(2);
    array.Add(3);

    using var newArray = array.CopyTo(item => item > 1);
    foreach (var item in newArray)
    {
        Console.WriteLine(item); // 2, 3
    }
}
```

### Example 3: Inserting and Removing Items
```csharp
using (var array = new PooledArray<int>())
{
    array.Add(1);
    array.Add(3);
    array.Insert(1, 2);
    Console.WriteLine(array[1]); // 2

    array.Remove(1);
    Console.WriteLine(array[1]); // 3
}
```

### Example 4: Sorting Items
```csharp
using (var array = new PooledArray<int>())
{
    array.Add(3);
    array.Add(1);
    array.Add(2);

    array.Sort((x, y) => x.CompareTo(y));
    foreach (var item in array)
    {
        Console.WriteLine(item); // 1, 2, 3
    }
}
```

### Example 5: Handling Exceptions
```csharp
try
{
    using (var array = new PooledArray<int>())
    {
        array.Remove(0); // This will throw an ArgumentOutOfRangeException
    }
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine(ex.ParamName); // index
}
```
