---
layout: default
title: Extension Methods
description: "Helpers for .NET collections: run async work in parallel, turn a dictionary into an ExpandoObject, convert query strings, and more."
nav_order: 13
---

# Extension Methods

The `Hyperbee.Collections.Extensions` namespace adds methods to common .NET types. For signatures, see the
[extensions reference](reference/Extensions.html).

`Enter`, `TryAdd`, and `Select` for a `LinkedDictionary` are in the [Linked Dictionary](Linked-Dictionary.html) guide.

## Run async work in parallel

`ParallelEachAsync` runs an async action for each item, and limits how many run at once:

```csharp
using Hyperbee.Collections.Extensions;

var total = 0;

await Enumerable.Range( 1, 10 ).ParallelEachAsync( async item =>
{
    await Task.Delay( 1 );
    Interlocked.Add( ref total, item );
}, maxDegreeOfParallelism: 4 );

Console.WriteLine( total ); // 55
```

Without a limit, it uses the number of processors. If actions fail, the first exception is thrown after all the running work has ended. The
other work isn't stopped.

On .NET 6 and later, the built-in
[`Parallel.ForEachAsync`](https://learn.microsoft.com/dotnet/api/system.threading.tasks.parallel.foreachasync) does the same job. It also
passes a cancellation token to each action, and stops starting new work after a failure.

## Turn a dictionary into an ExpandoObject

`ToExpando` also converts the dictionaries inside it, including those in lists:

```csharp
using Hyperbee.Collections.Extensions;

var data = new Dictionary<string, object>
{
    ["name"] = "Ada",
    ["address"] = new Dictionary<string, object> { ["city"] = "London" }
};

dynamic person = data.ToExpando();

Console.WriteLine( person.name );         // Ada
Console.WriteLine( person.address.city ); // London
```

Every collection in it becomes a `List<object>`.

## Turn a query string into a dictionary

`ToDictionary` converts a `NameValueCollection`. Names ignore case unless you pass another comparer:

```csharp
using System.Web;
using Hyperbee.Collections.Extensions;

var values = HttpUtility.ParseQueryString( "page=2&tag=a&tag=b" ).ToDictionary();

Console.WriteLine( values["PAGE"] ); // 2
Console.WriteLine( values["tag"] );  // a,b
```

A name with several values becomes one string with commas, as `NameValueCollection` returns it. A value without a name, such as `?draft`,
throws an `ArgumentNullException`.

## Replace an item in a set

`HashSet<T>.Add` keeps the old item when an equal one exists. `AddOrUpdate` replaces it:

```csharp
using Hyperbee.Collections.Extensions;

var names = new HashSet<string>( StringComparer.OrdinalIgnoreCase ) { "ada" };
names.AddOrUpdate( "Ada" );

Console.WriteLine( names.Single() ); // Ada
```

## Check for null or empty

```csharp
using Hyperbee.Collections.Extensions;

List<int> list = null;

Console.WriteLine( list.IsNullOrEmpty() ); // True
```

## Get the size of an array

`GetDimensions` returns the length of each dimension, and can also return the total number of items:

```csharp
using Hyperbee.Collections.Extensions;

var grid = new int[2, 3];
var dimensions = grid.GetDimensions( out var length );

Console.WriteLine( string.Join( " x ", dimensions ) ); // 2 x 3
Console.WriteLine( length );                           // 6
```
