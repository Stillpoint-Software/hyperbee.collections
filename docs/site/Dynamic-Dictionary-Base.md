---
layout: default
title: DynamicDictionary
description: "Read and write dictionary values as properties with DynamicDictionary, or derive from DynamicDictionaryBase for one value type."
parent: Reference
nav_order: 5
---

# DynamicDictionary

`DynamicDictionary` is a dictionary whose values you can read and write as properties. `DynamicDictionaryBase<TValue>` is its abstract base
class. Derive from it when all values have the same type.

Neither is thread-safe.

**Namespace:** `Hyperbee.Collections`

## Usage examples

### Read and write properties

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

### Read a value that may not exist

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

### Use the dictionary behind it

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

### Copy an object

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

### Use one value type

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

## DynamicDictionary

```csharp
public class DynamicDictionary : DynamicDictionaryBase<object>
```

### FromObject

```csharp
public static DynamicDictionary FromObject( object instance, bool includeNonPublic = false );
```

Creates a dictionary from the instance properties of an object. Only properties with both a getter and a setter are copied. An `init` accessor
counts as a setter. Values are copied as they are, so an object inside the object is not converted.

With `includeNonPublic`, private, protected, and internal properties are copied too. A `null` instance throws an `ArgumentNullException`.

## DynamicDictionaryBase&lt;TValue&gt;

```csharp
public abstract class DynamicDictionaryBase<TValue>
    : DynamicObject, IEquatable<DynamicDictionaryBase<TValue>>, IEnumerable<KeyValuePair<string, TValue>>
```

### Source

```csharp
public IDictionary<string, TValue> Source { get; }

protected readonly IDictionary<string, TValue> _values;
```

The dictionary that holds the values. Changes to it are visible as properties. `_values` is the same dictionary, for derived classes.

### Indexer

```csharp
public virtual dynamic this[string name] { get; set; }
```

Gets or sets a value by name. Getting a name that doesn't exist returns the default value of `TValue`: `null` for `DynamicDictionary`, or `0` for
a dictionary of `int`. Override it to check or change values. Setting a property also goes through it, but getting a property doesn't.

### Dynamic members

```csharp
public override bool TryGetMember( GetMemberBinder binder, out object result );
public override bool TrySetMember( SetMemberBinder binder, object value );
public override IEnumerable<string> GetDynamicMemberNames();
```

.NET calls these when you use the object as `dynamic`. Getting a property that doesn't exist throws a `RuntimeBinderException`.
`GetDynamicMemberNames` returns all names.

### Equality

```csharp
public bool Equals( DynamicDictionaryBase<TValue> other );
public override bool Equals( object obj );
public override int GetHashCode();
```

Two dictionaries are equal only when they are the same object. The contents are not compared.

### GetEnumerator

```csharp
public IEnumerator<KeyValuePair<string, TValue>> GetEnumerator();
```

Returns the names and values.
