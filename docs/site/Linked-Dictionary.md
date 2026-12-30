---
layout: default
title: LinkedDictionary
description: "A dictionary with nested scopes. Push a layer to mask earlier values, and pop it to restore them. Useful for settings and variables."
parent: Reference
nav_order: 6
---

# LinkedDictionary

`LinkedDictionary<TKey, TValue>` is a stack of dictionaries. Each dictionary is a layer. A value in a higher layer masks the value with the
same key in the layers below it, until you remove the higher layer. Use it for settings with overrides, template variables, and scopes in an
interpreter.

**Namespace:** `Hyperbee.Collections`

## Usage examples

### Push and pop layers

```csharp
using Hyperbee.Collections;

var settings = new LinkedDictionary<string, string>();

settings.Push( "base", new Dictionary<string, string>
{
    ["host"] = "localhost",
    ["port"] = "5432"
} );

settings.Push( "production", new Dictionary<string, string>
{
    ["host"] = "prod-db"
} );

Console.WriteLine( settings["host"] ); // prod-db
Console.WriteLine( settings["port"] ); // 5432
Console.WriteLine( settings.Name );    // production

settings.Pop();

Console.WriteLine( settings["host"] ); // localhost
```

`Push` copies the items you pass, so later changes to your dictionary have no effect. A layer without a name gets a random one.

Push at least one layer before you set a value. A new `LinkedDictionary` has none, and setting a value throws an `InvalidOperationException`.
You can also pass the first layer to the constructor.

### Use a layer for one block of code

`Enter` pushes a layer and pops it at the end of the `using` block, even if the code throws:

```csharp
using Hyperbee.Collections;
using Hyperbee.Collections.Extensions;

var variables = new LinkedDictionary<string, int>( new Dictionary<string, int> { ["x"] = 1 } );

using ( variables.Enter() )
{
    variables["x"] = 2;
    Console.WriteLine( variables["x"] ); // 2
}

Console.WriteLine( variables["x"] ); // 1
```

### Choose which layer to change

`variables[key] = value` always writes to the top layer. To change another one, pass a `LinkedNode`:

| Value | Where it writes |
|-------|-----------------|
| `LinkedNode.Current` | The top layer. This is what `variables[key] = value` does. |
| `LinkedNode.Single` | The nearest layer that has the key. If there is none, the top layer. |
| `LinkedNode.All` | Every layer that has the key, and the top layer. |

In a scripting language, `Current` is how `let` works, and `Single` is how plain assignment works:

```csharp
using Hyperbee.Collections;
using Hyperbee.Collections.Extensions;

var variables = new LinkedDictionary<string, int>( new Dictionary<string, int> { ["x"] = 1, ["y"] = 1 } );

using ( variables.Enter() )
{
    variables[LinkedNode.Current, "x"] = 2; // a new x that masks the outer one
    variables[LinkedNode.Single, "y"] = 2;  // changes the outer y
}

Console.WriteLine( variables["x"] ); // 1
Console.WriteLine( variables["y"] ); // 2
```

### Add without overwriting

`Add` throws an `ArgumentException` if the top layer already has the key. It can mask a key in a lower layer. `TryAdd` with
`LinkedNode.Single` only adds a key that no layer has:

```csharp
using Hyperbee.Collections;
using Hyperbee.Collections.Extensions;

var settings = new LinkedDictionary<string, string>( new Dictionary<string, string> { ["host"] = "localhost" } );
settings.Push();

Console.WriteLine( settings.TryAdd( LinkedNode.Single, "host", "prod-db" ) );  // False
Console.WriteLine( settings.TryAdd( LinkedNode.Current, "host", "prod-db" ) ); // True
```

### List the values

`EnumerateItems` returns each key once, with the value that is visible. Pass `LinkedNode.All` to include masked values:

```csharp
using Hyperbee.Collections;

var settings = new LinkedDictionary<string, string>( new Dictionary<string, string> { ["host"] = "localhost" } );
settings.Push( new Dictionary<string, string> { ["host"] = "prod-db" } );

foreach ( var (key, value) in settings.EnumerateItems() )
    Console.WriteLine( $"{key}: {value}" );

foreach ( var (key, value) in settings.EnumerateItems( LinkedNode.All ) )
    Console.WriteLine( $"all: {key}: {value}" );

// Output:
// host: prod-db
// all: host: prod-db
// all: host: localhost
```

A `foreach` over the dictionary itself includes masked values, so a key can come up twice. Most LINQ methods see
the masked values too. Start from `EnumerateItems()`:

```csharp
using Hyperbee.Collections;

var settings = new LinkedDictionary<string, string>( new Dictionary<string, string> { ["host"] = "localhost" } );
settings.Push( new Dictionary<string, string> { ["host"] = "prod-db" } );

var flat = settings.EnumerateItems().ToDictionary( x => x.Key, x => x.Value );

Console.WriteLine( flat["host"] ); // prod-db
```

The order of the keys in a layer is not guaranteed.

### Look at each layer

`Nodes` returns the layers, starting with the top one:

```csharp
using Hyperbee.Collections;

var settings = new LinkedDictionary<string, string>();
settings.Push( "base", new Dictionary<string, string> { ["host"] = "localhost" } );
settings.Push( "production", new Dictionary<string, string> { ["host"] = "prod-db" } );

foreach ( var layer in settings.Nodes() )
    Console.WriteLine( $"{layer.Name}: {layer.Dictionary["host"]}" );

// Output:
// production: prod-db
// base: localhost
```

### Count keys

`Count` is the number of different keys. `CountKeys` can count one layer or all of them:

```csharp
using Hyperbee.Collections;

var settings = new LinkedDictionary<string, string>( new Dictionary<string, string> { ["host"] = "a", ["port"] = "1" } );
settings.Push( new Dictionary<string, string> { ["host"] = "b" } );

Console.WriteLine( settings.Count );                           // 2
Console.WriteLine( settings.CountKeys( LinkedNode.Current ) ); // 1
Console.WriteLine( settings.CountKeys( LinkedNode.All ) );     // 3
```

### Remove keys and layers

| You want to | Call |
|-------------|------|
| Remove a key from the top layer, which makes a masked value visible again | `Remove( key )` |
| Remove the visible value of a key, whichever layer has it | `Remove( LinkedNode.Single, key )` |
| Remove a key from every layer | `Remove( LinkedNode.All, key )` |
| Empty the top layer and keep it | `Clear( LinkedNode.Current )` |
| Empty every layer and keep them | `Clear( LinkedNode.All )` |
| Remove every layer | `Clear()` |

### Copy a linked dictionary

Pass a linked dictionary to the constructor. The copy has the same layers in the same order, and the same comparer:

```csharp
using Hyperbee.Collections;

var settings = new LinkedDictionary<string, string>();
settings.Push( "base", new Dictionary<string, string> { ["host"] = "localhost" } );
settings.Push( "production", new Dictionary<string, string> { ["host"] = "prod-db" } );

var copy = new LinkedDictionary<string, string>( settings );
Console.WriteLine( copy["host"] ); // prod-db

copy.Pop();
Console.WriteLine( copy["host"] );     // localhost
Console.WriteLine( settings["host"] ); // prod-db
```

Pushing and popping layers of the copy doesn't change the original. The layers themselves are shared, so a value that you set in one of them
changes in both. To keep changes apart, give the copy a layer of its own:

```csharp
using Hyperbee.Collections;

var settings = new LinkedDictionary<string, string>( new Dictionary<string, string> { ["host"] = "localhost" } );

var copy = new LinkedDictionary<string, string>( settings, new Dictionary<string, string>() );
copy["host"] = "test-db";

Console.WriteLine( copy["host"] );     // test-db
Console.WriteLine( settings["host"] ); // localhost
```

In versions up to 2.8.5, the copy has its layers in the opposite order, so the lowest layer wins. Use a later version if you copy a dictionary
that has more than one layer.

### Choose how keys are compared

```csharp
using Hyperbee.Collections;

var settings = new LinkedDictionary<string, string>( StringComparer.OrdinalIgnoreCase );
settings.Push();
settings["Host"] = "localhost";

Console.WriteLine( settings["HOST"] ); // localhost
```

The comparer applies to every layer. Keys can't be `null`.

### Use it from several threads

Threads can call its methods at the same time. A write to more than one layer isn't one step, so another thread can see it half done. All
threads also share the same layers. To give a thread scopes of its own, give it a [copy](#copy-a-linked-dictionary).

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
`ArgumentException` if the key is already there. See also the [`TryAdd`](Extension-Methods.html#tryadd) extension method.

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
