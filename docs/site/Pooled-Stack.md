---
layout: default
title: Pooled Stack
description: "A stack for .NET that rents its storage from ArrayPool, to reduce allocations."
nav_order: 12
---

# Pooled Stack

`PooledStack<T>` is a stack that rents its storage from `ArrayPool<T>.Shared` instead of allocating it. Use it for temporary stacks in code
that runs often, such as walking a tree without recursion.

It is not thread-safe. For signatures, see the [PooledStack reference](reference/Pooled-Stack.html).

## Push and pop

Dispose the stack to return its storage to the pool:

```csharp
using Hyperbee.Collections.ArrayPool;

using var stack = new PooledStack<string>();
stack.Push( "a" );
stack.Push( "b" );

Console.WriteLine( stack.Peek() ); // b
Console.WriteLine( stack.Pop() );  // b
Console.WriteLine( stack.Pop() );  // a
Console.WriteLine( stack.Count );  // 0
```

`Pop` and `Peek` throw an `InvalidOperationException` when the stack is empty. There is no `TryPop`, so check `Count` first.

## Walk a tree

```csharp
using Hyperbee.Collections.ArrayPool;

var tree = new Node( "root", new Node( "a", new Node( "a1" ) ), new Node( "b" ) );

using var stack = new PooledStack<Node>();
stack.Push( tree );

while ( stack.Count > 0 )
{
    var node = stack.Pop();
    Console.WriteLine( node.Name );

    for ( var i = node.Children.Length - 1; i >= 0; i-- )
        stack.Push( node.Children[i] );
}

// Output:
// root
// a
// a1
// b

record Node( string Name, params Node[] Children );
```

## Use it again

`Clear` removes the items and keeps the storage, so you can use the same stack for the next piece of work:

```csharp
using Hyperbee.Collections.ArrayPool;

using var stack = new PooledStack<int>( 64 );
stack.Push( 1 );
stack.Clear();

Console.WriteLine( stack.Count ); // 0
```

The stack grows when it is full. Pass a capacity to the constructor to avoid copying. You can't enumerate the stack. If you need that, use a
[`PooledArray<T>`](Pooled-Array.html).
