---
layout: default
title: Concurrent Set
description: "A thread-safe set for .NET built on ConcurrentDictionary, with TryAdd, TryRemove, Contains, and custom equality comparers."
nav_order: 3
---

# Concurrent Set  

The `ConcurrentSet<T>` provides a thread-safe set implementation, based on `ConcurrentDictionary`.
It implements `ICollection<T>`, not `ISet<T>`, so it has no union or intersection methods.

## Properties

| Property | Description |
|----------|-------------|
| `Count` | The number of items in the set. |
| `IsEmpty` | Indicates whether the set is empty. |

## Methods

| Method | Description |
|--------|-------------|
| `bool TryAdd(T item)` | Adds an item. Returns `false` if the set already contains it. |
| `bool TryRemove(T item)` | Removes an item. Returns `false` if the set does not contain it. |
| `void Clear()` | Removes all items from the set. |
| `bool Contains(T item)` | Checks if the set contains an item. |

## Examples

### Example 1: Basic Usage
```csharp
using Hyperbee.Collections;

var set = new ConcurrentSet<int>();
set.TryAdd(1);
Console.WriteLine(set.Contains(1)); // True
set.TryRemove(1);
```

### Example 2: Adding and Removing Items
```csharp
var set = new ConcurrentSet<string>();
set.TryAdd("Hello");
set.TryAdd("World");
Console.WriteLine(set.Contains("Hello")); // True
set.TryRemove("Hello");
Console.WriteLine(set.Contains("Hello")); // False
```

### Example 3: Iterating Through the Set
```csharp
var set = new ConcurrentSet<int>();
set.TryAdd(1);
set.TryAdd(2);
set.TryAdd(3);
foreach (var item in set)
{
    Console.WriteLine(item); // 1, 2, 3 (the order is not guaranteed)
}
```

### Example 4: Clearing the Set
```csharp
var set = new ConcurrentSet<int>();
set.TryAdd(1);
set.TryAdd(2);
set.Clear();
Console.WriteLine(set.Count); // 0
```

### Example 5: Removing a Missing Item
```csharp
var set = new ConcurrentSet<int>();
Console.WriteLine(set.TryRemove(0)); // False
```
