---
layout: default
title: LinkedDictionary Reference
description: "Signatures and rules for LinkedDictionary: Push, Pop, LinkedNode, indexers, enumeration, counting, copying, and exceptions."
parent: Reference
nav_order: 6
---

# LinkedDictionary Reference

**Namespace:** `Hyperbee.Collections`

Guide: [Linked Dictionary](../Linked-Dictionary.html)

## LinkedDictionary&lt;TKey, TValue&gt;

```csharp
public class LinkedDictionary<TKey, TValue> : ILinkedDictionary<TKey, TValue>
```

`ILinkedDictionary<TKey, TValue>` extends `IDictionary<TKey, TValue>`. Keys can't be `null`.

### Constructors

```csharp
public LinkedDictionary();
public LinkedDictionary( IEqualityComparer<TKey> comparer );
public LinkedDictionary( IEnumerable<KeyValuePair<TKey, TValue>> collection );
public LinkedDictionary( IEnumerable<KeyValuePair<TKey, TValue>> collection, IEqualityComparer<TKey> comparer );
```

The first two create a dictionary without layers. The others push the collection as the first layer. A `null` comparer means
`EqualityComparer<TKey>.Default`.

```csharp
public LinkedDictionary( ILinkedDictionary<TKey, TValue> inner );
public LinkedDictionary( ILinkedDictionary<TKey, TValue> inner, IEnumerable<KeyValuePair<TKey, TValue>> collection );
```

These copy a linked dictionary. The copy has the same layers, in the same order, and the same comparer. The second one also pushes `collection`
on top.

- The copy has a stack of its own, so `Push` and `Pop` don't affect `inner`.
- The dictionaries of the layers are shared, so a value that you set in a copied layer also changes in `inner`.
- A `null` value for `inner` throws an `ArgumentNullException`.

### Properties

```csharp
public string Name { get; }
public IEqualityComparer<TKey> Comparer { get; }
public int Count { get; }
public bool IsReadOnly { get; }
```

| Property | Description |
|----------|-------------|
| `Name` | The name of the top layer. Throws an `InvalidOperationException` if there are no layers. |
| `Comparer` | Compares the keys in every layer. |
| `Count` | The number of different keys in all layers. |
| `IsReadOnly` | Always `false`. |

### Push

```csharp
public void Push( IEnumerable<KeyValuePair<TKey, TValue>> collection = default );
public void Push( string name, IEnumerable<KeyValuePair<TKey, TValue>> collection = default );
```

Adds a layer on top, with a copy of the items. Without a collection, the layer is empty. Without a name, the name is a new GUID.

### Pop and TryPop

```csharp
public LinkedDictionaryNode<TKey, TValue> Pop();
public bool TryPop( out LinkedDictionaryNode<TKey, TValue> node );
```

Remove the top layer and return it. If there are no layers, `TryPop` returns `false`. `Pop` doesn't throw. It returns a node whose `Name` and
`Dictionary` are `null`.

### Indexers

```csharp
public TValue this[TKey key] { get; set; }
public TValue this[LinkedNode linkedNode, TKey key] { set; }
```

Getting a value returns the one in the highest layer that has the key. If no layer has it, a `KeyNotFoundException` is thrown.

Setting a value without a `LinkedNode` writes to the top layer. The second indexer can only be set. It writes to the
[layers you select](#linkednode). Setting a value when there are no layers throws an `InvalidOperationException`.

### TryGetValue

```csharp
public bool TryGetValue( TKey key, out TValue value );
```

Gets the value in the highest layer that has the key. Returns `false` if there is none.

### Add

```csharp
public void Add( TKey key, TValue value );
public void Add( LinkedNode linkedNode, TKey key, TValue value );
```

The first overload adds to the top layer. The second one checks and writes the [layers you select](#linkednode). Both throw an
`ArgumentException` if the key is already there. See also the [`TryAdd`](Extensions.html#tryadd) extension method.

### Contains and ContainsKey

```csharp
public bool ContainsKey( TKey key );
public bool Contains( LinkedNode linkedNode, TKey key );
```

`ContainsKey` checks for the key in any layer.

| `linkedNode` | Returns `true` when |
|--------------|---------------------|
| `Current` | The top layer has the key |
| `Single` | At least one layer has the key |
| `All` | Every layer has the key. Without layers, it is `false` |

### Remove

```csharp
public bool Remove( TKey key );
public bool Remove( LinkedNode linkedNode, TKey key );
```

The first overload only removes from the top layer. The second one removes from the [layers you select](#linkednode). Both return `false` if
nothing was removed.

### Clear

```csharp
public void Clear();
public void Clear( LinkedNode linkedNode );
```

`Clear()` removes the layers. `Clear( linkedNode )` keeps them, and removes the items of the top layer (`Current`) or of every layer (`All`).
`Single` throws a `NotSupportedException`.

### Enumerate

```csharp
public IEnumerable<LinkedDictionaryNode<TKey, TValue>> Nodes();

public IEnumerable<KeyValuePair<TKey, TValue>> EnumerateItems( LinkedNode linkedNode = LinkedNode.Single );
public IEnumerable<KeyValuePair<TKey, TValue>> EnumerateItems( LinkedNode linkedNode, Predicate<KeyValuePair<TKey, TValue>> filter );
public IEnumerable<TKey> EnumerateKeys( LinkedNode linkedNode = LinkedNode.Single );
public IEnumerable<TValue> EnumerateValues( LinkedNode linkedNode = LinkedNode.Single );

public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator();
```

All of these start with the top layer. The order inside a layer is not guaranteed.

- `EnumerateItems`, `EnumerateKeys`, and `EnumerateValues` return each key once by default, with its visible value.
- `GetEnumerator`, which `foreach` uses, returns the items of every layer, including masked ones.
- `filter` is applied before masking. If it rejects the visible value of a key, a masked value of that key can be returned instead.

### CountKeys

```csharp
public int CountKeys( LinkedNode linkedNode );
public int CountKeys( LinkedNode linkedNode, Func<KeyValuePair<TKey, TValue>, bool> predicate );
```

Counts the keys in the top layer (`Current`), the different keys in all layers (`Single`), or the items of every layer (`All`). The predicate
limits what is counted. It is applied before masking, like `filter` above.

These methods aren't in the interface.

### Members of IDictionary

`Keys` and `Values` are only available through `IDictionary<TKey, TValue>`. They return each visible key and value once. `CopyTo`, which
`ToList` and `ToArray` use, also copies only the visible items.

## LinkedNode

```csharp
public enum LinkedNode
{
    Current,
    Single,
    All
}
```

Selects the layers that an operation applies to.

| Value | Reading | Setting | Removing |
|-------|---------|---------|----------|
| `Current` | The top layer. | The top layer. | The top layer. |
| `Single` | Each key once, from the highest layer that has it. | The highest layer that has the key, or the top layer if none has it. | The highest layer that has the key. |
| `All` | Every layer, including masked values. | Every layer that has the key, and the top layer. | Every layer that has the key. |

## LinkedDictionaryNode&lt;TKey, TValue&gt;

```csharp
public readonly record struct LinkedDictionaryNode<TKey, TValue>
{
    public string Name { get; init; }
    public IDictionary<TKey, TValue> Dictionary { get; init; }
}
```

One layer. `Dictionary` is the dictionary of the layer itself, not a copy, so changes to it change the linked dictionary.

## ILinkedDictionary&lt;TKey, TValue&gt;

```csharp
public interface ILinkedDictionary<TKey, TValue> : IDictionary<TKey, TValue>
{
    IEqualityComparer<TKey> Comparer { get; }
    string Name { get; }

    IEnumerable<LinkedDictionaryNode<TKey, TValue>> Nodes();
    IEnumerable<KeyValuePair<TKey, TValue>> EnumerateItems( LinkedNode linkedNode = LinkedNode.Single );
    IEnumerable<KeyValuePair<TKey, TValue>> EnumerateItems( LinkedNode linkedNode, Predicate<KeyValuePair<TKey, TValue>> filter );
    IEnumerable<TKey> EnumerateKeys( LinkedNode linkedNode = LinkedNode.Single );
    IEnumerable<TValue> EnumerateValues( LinkedNode linkedNode = LinkedNode.Single );

    TValue this[LinkedNode linkedNode, TKey key] { set; }
    bool Contains( LinkedNode linkedNode, TKey key );
    void Add( LinkedNode linkedNode, TKey key, TValue value );
    void Clear( LinkedNode linkedNode );
    bool Remove( LinkedNode linkedNode, TKey key );

    void Push( IEnumerable<KeyValuePair<TKey, TValue>> collection = default );
    void Push( string name, IEnumerable<KeyValuePair<TKey, TValue>> collection = default );
    LinkedDictionaryNode<TKey, TValue> Pop();
    bool TryPop( out LinkedDictionaryNode<TKey, TValue> node );
}
```
