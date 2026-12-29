---
layout: default
title: Deque
description: "A double-ended queue for .NET that adds and removes items at both ends and implements IList, so items can also be read by index."
nav_order: 4
---
# Deque
A double-ended queue implementation that allows adding and removing elements from both ends.

## Properties

| Property | Description |
|----------|-------------|
| `Count` | The number of items in the deque. |
| `IsEmpty` | Indicates whether the deque is empty. |
| `Capacity` | Gets or sets how many items the deque can hold before it grows. |
| `this[int index]` | Gets or sets the item at an index. The front is `deque[0]` and the back is `deque[^1]`. |

## Methods

| Method | Description |
|--------|-------------|
| `void AddFirst(T item)` | Adds an item to the front of the deque. |
| `void AddLast(T item)` | Adds an item to the back of the deque. |
| `T RemoveFirst()` | Removes and returns the front item. Throws `InvalidOperationException` if the deque is empty. |
| `T RemoveLast()` | Removes and returns the back item. Throws `InvalidOperationException` if the deque is empty. |
| `void AddRangeFirst(IEnumerable<T> collection)` | Adds items to the front, in the order of the collection. |
| `void AddRangeLast(IEnumerable<T> collection)` | Adds items to the back. |
| `void Insert(int index, T item)` | Inserts an item at an index. |
| `void InsertRange(int index, IEnumerable<T> collection)` | Inserts items at an index. |
| `void RemoveAt(int index)` | Removes the item at an index. |
| `void RemoveRange(int index, int count)` | Removes a range of items. |
| `int IndexOf(T item)` | Returns the index of an item, or `-1`. |
| `void Clear()` | Removes all items from the deque. |

`Deque<T>` implements `IList<T>`. It is not thread-safe.

## Examples

### Example 1: Basic Usage
```csharp
using Hyperbee.Collections;

var deque = new Deque<int>();
deque.AddFirst(1);
deque.AddLast(2);
Console.WriteLine(deque.RemoveFirst()); // 1
Console.WriteLine(deque.RemoveLast()); // 2
```

### Example 2: Adding and Removing Items
```csharp
var deque = new Deque<string>();
deque.AddFirst("Hello");
deque.AddLast("World");
Console.WriteLine(deque[0]); // Hello
Console.WriteLine(deque[^1]); // World
deque.RemoveFirst();
Console.WriteLine(deque[0]); // World
```

### Example 3: Iterating Through the Deque
```csharp
var deque = new Deque<int>();
deque.AddFirst(1);
deque.AddLast(2);
deque.AddFirst(0);
foreach (var item in deque)
{
    Console.WriteLine(item); // 0, 1, 2
}
```

### Example 4: Clearing the Deque
```csharp
var deque = new Deque<int>();
deque.AddFirst(1);
deque.AddLast(2);
deque.Clear();
Console.WriteLine(deque.Count); // 0
```

### Example 5: Handling Exceptions
```csharp
try
{
    var deque = new Deque<int>();
    deque.RemoveFirst(); // This will throw an InvalidOperationException
}
catch (InvalidOperationException ex)
{
    Console.WriteLine(ex.Message); // The queue is empty.
}
```
