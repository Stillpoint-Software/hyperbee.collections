---
layout: default
title: Linked Dictionary
description: "A dictionary with nested scopes. Push a layer to mask earlier values, and pop it to restore them. Useful for settings and variables."
nav_order: 6
---

# Linked Dictionary

The `LinkedDictionary<TKey, TValue>` class is a stack of dictionaries with layered key-value lookup. This allows for the creation of nested scopes where each scope can mask values from previous scopes. This is particularly useful in scenarios where you need to manage multiple layers of configuration or state.

## Properties

| Property | Description |
|----------|-------------|
| `Name` | The name of the current dictionary layer. |
| `Count` | The number of unique keys in all layers. |
| `Comparer` | The equality comparer used for keys. |

## Methods

| Method | Description |
|--------|-------------|
| `void Push(IEnumerable<KeyValuePair<TKey, TValue>> collection)` | Pushes a new dictionary layer. |
| `void Push(string name, IEnumerable<KeyValuePair<TKey, TValue>> collection)` | Pushes a named dictionary layer. |
| `LinkedDictionaryNode<TKey, TValue> Pop()` | Pops and returns the top dictionary layer. |
| `bool TryPop(out LinkedDictionaryNode<TKey, TValue> node)` | Pops the top dictionary layer. Returns `false` if there are no layers. |
| `bool TryGetValue(TKey key, out TValue value)` | Attempts to get a value by key. |
| `TValue this[TKey key]` | Gets the value from the nearest layer that has the key. Sets the value in the current layer. |
| `TValue this[LinkedNode linkedNode, TKey key]` | Sets a value in the layers that `linkedNode` selects. |
| `void Clear()` | Removes all layers. |
| `void Clear(LinkedNode linkedNode)` | Removes the values from the current layer or all layers, and keeps the layers. `LinkedNode.Single` is not supported. |
| `bool Remove(LinkedNode linkedNode, TKey key)` | Removes a key from the layers that `linkedNode` selects. |
| `IEnumerable<LinkedDictionaryNode<TKey, TValue>> Nodes()` | Returns the layers, starting with the current one. |
| `IEnumerable<KeyValuePair<TKey, TValue>> EnumerateItems(LinkedNode linkedNode)` | Returns the items in the layers that `linkedNode` selects. |
| `IEnumerable<TKey> EnumerateKeys(LinkedNode linkedNode)` | Returns the keys in the layers that `linkedNode` selects. |
| `IEnumerable<TValue> EnumerateValues(LinkedNode linkedNode)` | Returns the values in the layers that `linkedNode` selects. |

`LinkedNode` selects the layers an operation applies to:

| Value | Reading | Writing or removing |
|-------|---------|---------------------|
| `LinkedNode.Current` | The top layer only. | The top layer only. |
| `LinkedNode.Single` | Each key once, from the nearest layer that has it. This is the default. | The nearest layer that has the key. A new key is written to the top layer. |
| `LinkedNode.All` | Every layer, including masked values. | Every layer that has the key. Writing also sets it in the top layer. |

## Examples

### Example 1: Basic Usage
```csharp
using Hyperbee.Collections;

var linked = new LinkedDictionary<string, string>();

// Push an initial set of keys
linked.Push(new Dictionary<string, string>
{
    ["first"] = "default_first",
    ["last"] = "default_last",
    ["suffix"] = "",
});

// Push a new scope that masks original values
linked.Push(new Dictionary<string, string>
{
    ["first"] = "Tim",            // New scope masks original values
    ["last"] = "Jones",           // New scope masks original values
    ["address"] = "123 Main St."  // New key
});

Console.WriteLine(linked["first"]); // Tim
Console.WriteLine(linked["last"]);  // Jones
Console.WriteLine(linked["suffix"]); // (empty string)
Console.WriteLine(linked["address"]); // 123 Main St.
```

### Example 2: Pushing and Popping Scopes
```csharp
var linked = new LinkedDictionary<string, string>();

// Push an initial set of keys
linked.Push(new Dictionary<string, string>
{
    ["first"] = "default_first",
    ["last"] = "default_last",
    ["suffix"] = "",
});

// Push a new scope that masks original values
linked.Push(new Dictionary<string, string>
{
    ["first"] = "Tim",            // New scope masks original values
    ["last"] = "Jones",           // New scope masks original values
    ["address"] = "123 Main St."  // New key
});

// Pop the top scope
linked.Pop();

Console.WriteLine(linked["first"]); // default_first
Console.WriteLine(linked["last"]);  // default_last
Console.WriteLine(linked["suffix"]); // (empty string)
```

### Example 3: Using LinkedNode
```csharp
var linked = new LinkedDictionary<string, string>();

// Push an initial set of keys
linked.Push(new Dictionary<string, string>
{
    ["first"] = "default_first",
    ["last"] = "default_last",
    ["suffix"] = "",
});

// Push a new scope that masks original values
linked.Push(new Dictionary<string, string>
{
    ["first"] = "Tim",            // New scope masks original values
    ["last"] = "Jones",           // New scope masks original values
    ["address"] = "123 Main St."  // New key
});

// Set a value in the current scope
linked[LinkedNode.Current, "first"] = "Tom";

// Set a value in the nearest scope that has the key
linked[LinkedNode.Single, "suffix"] = "Jr.";

linked.Pop();

Console.WriteLine(linked["first"]);  // default_first
Console.WriteLine(linked["suffix"]); // Jr.
```

### Example 4: Disposable Scopes
```csharp
using Hyperbee.Collections;
using Hyperbee.Collections.Extensions; // Enter

var linked = new LinkedDictionary<string, string>();

// Push an initial set of keys
linked.Push(new Dictionary<string, string>
{
    ["first"] = "default_first",
    ["last"] = "default_last",
    ["suffix"] = "",
});

// Use the Enter extension method to create a new disposable scope
using (linked.Enter(new Dictionary<string, string>
{
    ["first"] = "Tim",            // New scope masks original values
    ["last"] = "Jones",           // New scope masks original values
    ["address"] = "123 Main St."  // New scope has address value
}))
{
    Console.WriteLine(linked["first"]); // Tim
    Console.WriteLine(linked["last"]);  // Jones
    Console.WriteLine(linked["address"]); // 123 Main St.
}

// After the using block, the scope is popped
Console.WriteLine(linked["first"]); // default_first
Console.WriteLine(linked["last"]);  // default_last
Console.WriteLine(linked["suffix"]); // (empty string)
```

### Example 5: Iterating Items
```csharp
var linked = new LinkedDictionary<string, string>();

// Push an initial set of keys
linked.Push(new Dictionary<string, string>
{
    ["first"] = "default_first",
    ["last"] = "default_last",
    ["suffix"] = "",
});

// Push a new scope that masks original values
linked.Push(new Dictionary<string, string>
{
    ["first"] = "Tim",            // New scope masks original values
    ["last"] = "Jones",           // New scope masks original values
    ["address"] = "123 Main St."  // New scope has address value
});

// Iterate through the visible items
foreach (var pair in linked.EnumerateItems())
{
    Console.WriteLine($"{pair.Key}: {pair.Value}");
}

// Outputs (the order within a layer is not guaranteed)
//
// first: Tim
// last: Jones
// address: 123 Main St.
// suffix: (empty string)
```

### Example 6: Iterating Each Layer
```csharp
var linked = new LinkedDictionary<string, string>();

// Push an initial set of keys
linked.Push(new Dictionary<string, string>
{
    ["first"] = "default_first",
    ["last"] = "default_last",
    ["suffix"] = "",
});

// Push a new scope that masks original values
linked.Push(new Dictionary<string, string>
{
    ["first"] = "Tim",            // New scope masks original values
    ["last"] = "Jones",           // New scope masks original values
    ["address"] = "123 Main St."  // New scope has address value
});

// Iterate through all layers
foreach (var node in linked.Nodes())
{
    Console.WriteLine($"Layer:");
    foreach (var pair in node.Dictionary)
    {
        Console.WriteLine($" {pair.Key}: {pair.Value}");
    }
}
// Outputs:
// Layer:
//  first: Tim
//  last: Jones
//  address: 123 Main St.
// Layer: 
//  first: default_first
//  last: default_last
//  suffix: (empty string)
```
