---
layout: default
title: Linked Dictionary
description: "A dictionary with nested scopes. Push a layer to mask earlier values, and pop it to restore them. Useful for settings and variables."
nav_order: 8
---

# Linked Dictionary

`LinkedDictionary<TKey, TValue>` is a stack of dictionaries. Each dictionary is a layer. A value in a higher layer masks the value with the
same key in the layers below it, until you remove the higher layer. Use it for settings with overrides, template variables, and scopes in an
interpreter.

For signatures, see the [LinkedDictionary reference](reference/Linked-Dictionary.html).

## Push and pop layers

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

## Use a layer for one block of code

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

## Choose which layer to change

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

## Add without overwriting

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

## List the values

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

A `foreach` over the dictionary itself includes masked values, so a key can come up twice. Don't call LINQ methods such as `ToList` on it
directly. Start from `EnumerateItems()`:

```csharp
using Hyperbee.Collections;

var settings = new LinkedDictionary<string, string>( new Dictionary<string, string> { ["host"] = "localhost" } );
settings.Push( new Dictionary<string, string> { ["host"] = "prod-db" } );

var flat = settings.EnumerateItems().ToDictionary( x => x.Key, x => x.Value );

Console.WriteLine( flat["host"] ); // prod-db
```

The order of the keys in a layer is not guaranteed.

## Look at each layer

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

## Count keys

`Count` is the number of different keys. `CountKeys` can count one layer or all of them:

```csharp
using Hyperbee.Collections;

var settings = new LinkedDictionary<string, string>( new Dictionary<string, string> { ["host"] = "a", ["port"] = "1" } );
settings.Push( new Dictionary<string, string> { ["host"] = "b" } );

Console.WriteLine( settings.Count );                           // 2
Console.WriteLine( settings.CountKeys( LinkedNode.Current ) ); // 1
Console.WriteLine( settings.CountKeys( LinkedNode.All ) );     // 3
```

## Remove keys and layers

| You want to | Call |
|-------------|------|
| Remove a key from the top layer, which makes a masked value visible again | `Remove( key )` |
| Remove the visible value of a key, whichever layer has it | `Remove( LinkedNode.Single, key )` |
| Remove a key from every layer | `Remove( LinkedNode.All, key )` |
| Empty the top layer and keep it | `Clear( LinkedNode.Current )` |
| Empty every layer and keep them | `Clear( LinkedNode.All )` |
| Remove every layer | `Clear()` |

## Copy a linked dictionary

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

## Choose how keys are compared

```csharp
using Hyperbee.Collections;

var settings = new LinkedDictionary<string, string>( StringComparer.OrdinalIgnoreCase );
settings.Push();
settings["Host"] = "localhost";

Console.WriteLine( settings["HOST"] ); // localhost
```

The comparer applies to every layer. Keys can't be `null`.

## Use it from several threads

Threads can call its methods at the same time. A write to more than one layer isn't one step, so another thread can see it half done. All
threads also share the same layers. To give a thread scopes of its own, give it a [copy](#copy-a-linked-dictionary).
