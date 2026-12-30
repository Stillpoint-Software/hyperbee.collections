---
layout: default
title: PooledStack Reference
description: "Signatures and rules for PooledStack: Push, Pop, Peek, Clear, Count, Dispose, and exceptions."
parent: Reference
nav_order: 10
---

# PooledStack Reference

**Namespace:** `Hyperbee.Collections.ArrayPool`

Guide: [Pooled Stack](../Pooled-Stack.html)

## PooledStack&lt;T&gt;

```csharp
public class PooledStack<T> : IDisposable
```

After `Dispose`, every other member throws an `ObjectDisposedException`. The stack can't be enumerated.

### Constructor

```csharp
public PooledStack( int initialCapacity = 16 );
```

Rents storage for at least `initialCapacity` items from `ArrayPool<T>.Shared`.

### Count

```csharp
public int Count { get; }
```

The number of items.

### Push

```csharp
public void Push( T item );
```

Adds an item on top. The stack grows when it is full.

### Pop and Peek

```csharp
public T Pop();
public T Peek();
```

Return the top item. `Pop` also removes it. Both throw an `InvalidOperationException` if the stack is empty.

### Clear

```csharp
public void Clear();
```

Removes all items and keeps the storage.

### Dispose

```csharp
public void Dispose();
```

Clears the storage and returns it to the pool. Calling it again does nothing.
