---
layout: default
title: Dynamic Dictionary Base
description: "Read and write dictionary values as properties with DynamicDictionary, or derive from DynamicDictionaryBase for one value type."
nav_order: 5
---

# Dynamic Dictionary Base

`DynamicDictionary` is a dictionary whose values can be read and written as dynamic properties. `DynamicDictionaryBase<TValue>` is
its abstract base class. Derive from it when all values have the same type.

## Properties
- `IDictionary<string, TValue> Source`: The underlying dictionary.

## Methods
- `dynamic this[string name]`: Gets or sets a value by name. Returns `null` if the name does not exist.
- `static DynamicDictionary FromObject(object instance, bool includeNonPublic = false)`: Copies the properties of an object that have both a getter and a setter.
- `bool TryGetMember(GetMemberBinder binder, out object result)`: Called by the runtime when you read a property.
- `bool TrySetMember(SetMemberBinder binder, object value)`: Called by the runtime when you set a property.

Reading a property that does not exist, such as `dict.Missing`, throws `RuntimeBinderException`. Use `dict["Missing"]` to get `null` instead.

## Example
```csharp
using Hyperbee.Collections;

dynamic dict = new DynamicDictionary();
dict.Name = "Hyperbee";
Console.WriteLine(dict.Name); // Hyperbee
Console.WriteLine(dict["Name"]); // Hyperbee
```
