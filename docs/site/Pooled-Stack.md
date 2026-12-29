---
layout: default
title: Pooled Stack
description: "A stack for .NET that rents its storage from ArrayPool, to reduce allocations."
nav_order: 10
---
# PooledStack
A stack implementation that uses `ArrayPool` for its storage.

## Important
The `PooledStack` class rents its storage from `ArrayPool`. Dispose it to return the array to the pool. Wrap instances in a `using` block or call `Dispose()`.

## Properties

| Property | Description |
|----------|-------------|
| `Count` | The number of items in the stack. |

## Methods

| Method | Description |
|--------|-------------|
| `void Push(T item)` | Pushes an item onto the stack. |
| `T Pop()` | Removes and returns the top item. Throws `InvalidOperationException` if the stack is empty. |
| `T Peek()` | Returns the top item without removing it. |
| `void Clear()` | Removes all items from the stack. |
| `void Dispose()` | Returns the storage to the pool. |

## Examples

### Example 1: Basic Usage
```csharp
using Hyperbee.Collections.ArrayPool;

using (var stack = new PooledStack<int>())
{
    stack.Push(42);
    Console.WriteLine(stack.Pop()); // 42
}
```

### Example 2: Basic Usage with Strings
```csharp
using (var stack = new PooledStack<string>())
{
    stack.Push("Hello");
    stack.Push("World");
    Console.WriteLine(stack.Pop()); // World
    Console.WriteLine(stack.Peek()); // Hello
    stack.Clear();
}
```

### Example 3: Handling Exceptions
```csharp
try
{
    using (var stack = new PooledStack<int>())
    {
        stack.Pop(); // This will throw an InvalidOperationException
    }
}
catch (InvalidOperationException ex)
{
    Console.WriteLine(ex.Message); // Stack is empty.
}
```

### Example 4: Custom Initial Capacity
```csharp
using (var stack = new PooledStack<int>(32))
{
    for (int i = 0; i < 32; i++)
    {
        stack.Push(i);
    }
    Console.WriteLine(stack.Count); // 32
}
```
