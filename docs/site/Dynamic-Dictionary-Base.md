---
layout: default
title: Dynamic Dictionary Base
description: "Read and write dictionary values as properties with DynamicDictionary, or derive from DynamicDictionaryBase for one value type."
nav_order: 7
---

# Dynamic Dictionary Base

`DynamicDictionary` is a dictionary whose values you can read and write as properties. `DynamicDictionaryBase<TValue>` is its abstract base
class. Derive from it when all values have the same type.

Neither is thread-safe. For signatures, see the [DynamicDictionary reference](reference/Dynamic-Dictionary.html).

## Read and write properties

Declare the variable as `dynamic`:

```csharp
using Hyperbee.Collections;

dynamic person = new DynamicDictionary();
person.Name = "Ada";
person["Age"] = 36;

Console.WriteLine( person.Name );    // Ada
Console.WriteLine( person["Name"] ); // Ada
Console.WriteLine( person.Age );     // 36
```

Names are case-sensitive.

## Read a value that may not exist

A missing property throws. A missing name in brackets returns `null`:

```csharp
using Hyperbee.Collections;
using Microsoft.CSharp.RuntimeBinder;

dynamic person = new DynamicDictionary();

Console.WriteLine( person["Name"] == null ); // True

try
{
    Console.WriteLine( person.Name );
}
catch ( RuntimeBinderException )
{
    Console.WriteLine( "no such property" ); // no such property
}
```

## Use the dictionary behind it

`Source` is a normal `IDictionary<string, TValue>`. Use it to count, remove, or check names:

```csharp
using Hyperbee.Collections;

var person = new DynamicDictionary();
person.Source["Name"] = "Ada";

Console.WriteLine( person.Source.ContainsKey( "Name" ) ); // True

foreach ( var (name, value) in person )
    Console.WriteLine( $"{name}: {value}" );

// Output:
// Name: Ada
```

## Copy an object

`FromObject` copies the properties that have both a getter and a setter:

```csharp
using Hyperbee.Collections;

dynamic copy = DynamicDictionary.FromObject( new Person { Name = "Ada" } );
copy.Name = "Grace";

Console.WriteLine( copy.Name ); // Grace

class Person
{
    public string Name { get; set; }
}
```

The properties of an anonymous type have no setter, so `FromObject( new { Name = "Ada" } )` returns an empty dictionary.

## Use one value type

```csharp
using Hyperbee.Collections;

dynamic scores = new Scores();
scores.Ada = 10;
scores.Grace = 12;

int total = scores.Total();
Console.WriteLine( total ); // 22

class Scores : DynamicDictionaryBase<int>
{
    public int Total() => Source.Values.Sum();
}
```

Setting a value of another type throws a `RuntimeBinderException`.

Two dictionaries are equal only when they are the same object. To compare the contents, compare the `Source` items.
