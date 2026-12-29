---
layout: default
title: Ordered Set
description: "A set for .NET that keeps the order items were added and lets you read them by index."
nav_order: 8
---
# OrderedSet
A set implementation that maintains the order of elements. It derives from `KeyedCollection<T, T>`.

## Important
The `OrderedSet` class ensures that elements are unique and maintains the order in which they were added.
Unlike `HashSet<T>`, `Add` throws an `ArgumentException` when the item already exists. Check `Contains` first if duplicates are possible.

## Properties

| Property | Description |
|----------|-------------|
| `Count` | The number of items in the set. |
| `this[int index]` | Gets or sets the item at an index. For `OrderedSet<int>`, `set[1]` finds the item equal to `1` instead. Cast to `IList<int>` to read by index. |

## Methods

| Method | Description |
|--------|-------------|
| `void Add(T item)` | Adds an item to the set. Throws if the set already contains it. |
| `void Insert(int index, T item)` | Inserts an item at an index. |
| `bool TryGetValue(T key, out T item)` | Gets the stored item that equals the key, if it exists. |
| `bool Remove(T item)` | Removes the specified item from the set. |
| `bool Contains(T item)` | Determines whether the set contains a specific item. |
| `void Clear()` | Removes all items from the set. |
| `GetEnumerator()` | Returns an enumerator that iterates through the set. |

## Examples

### Example 1: Basic Usage
```csharp
using Hyperbee.Collections;

var set = new OrderedSet<int>();
set.Add(1);
set.Add(2);
set.Add(3);
Console.WriteLine(set.Count); // 3
```

### Example 2: Adding and Removing Items
```csharp
var set = new OrderedSet<string>();
set.Add("Hello");
set.Add("World");
Console.WriteLine(set.Contains("Hello")); // True
set.Remove("Hello");
Console.WriteLine(set.Contains("Hello")); // False
```

### Example 3: Iterating Through the Set
```csharp
var set = new OrderedSet<int>();
set.Add(1);
set.Add(2);
set.Add(3);
foreach (var item in set)
{
    Console.WriteLine(item); // 1, 2, 3
}
```

### Example 4: Clearing the Set
```csharp
var set = new OrderedSet<int>();
set.Add(1);
set.Add(2);
set.Clear();
Console.WriteLine(set.Count); // 0
```
