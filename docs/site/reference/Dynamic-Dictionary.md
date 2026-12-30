---
layout: default
title: DynamicDictionary Reference
description: "Signatures and rules for DynamicDictionary and DynamicDictionaryBase: Source, the indexer, FromObject, and dynamic members."
parent: Reference
nav_order: 5
---

# DynamicDictionary Reference

**Namespace:** `Hyperbee.Collections`

Guide: [Dynamic Dictionary Base](../Dynamic-Dictionary-Base.html)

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
