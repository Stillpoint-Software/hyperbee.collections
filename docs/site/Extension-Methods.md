---
layout: default
title: Extension Methods
description: "Helpers for .NET collections: run async work in parallel, turn a dictionary into an ExpandoObject, convert query strings, and more."
parent: Reference
nav_order: 11
---

# Extension Methods

The `Hyperbee.Collections.Extensions` namespace adds methods to common .NET types.

`Enter`, `TryAdd`, and `Select` for a `LinkedDictionary` have examples on the [LinkedDictionary](Linked-Dictionary.html) page.

**Namespace:** `Hyperbee.Collections.Extensions`

## Usage examples

### Run async work in parallel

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

### Turn a dictionary into an ExpandoObject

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

### Turn a query string into a dictionary

`ToDictionary` converts a `NameValueCollection`. Names ignore case unless you pass another comparer:

```csharp
using System.Web;
using Hyperbee.Collections.Extensions;

var values = HttpUtility.ParseQueryString( "page=2&tag=a&tag=b" ).ToDictionary();

Console.WriteLine( values["PAGE"] ); // 2
Console.WriteLine( values["tag"] );  // a,b
```

A name with several values becomes one string with commas, as `NameValueCollection` returns it. A value without a name, such as `?draft`,
is stored under the empty string.

### Replace an item in a set

`HashSet<T>.Add` keeps the old item when an equal one exists. `AddOrUpdate` replaces it:

```csharp
using Hyperbee.Collections.Extensions;

var names = new HashSet<string>( StringComparer.OrdinalIgnoreCase ) { "ada" };
names.AddOrUpdate( "Ada" );

Console.WriteLine( names.Single() ); // Ada
```

### Check for null or empty

```csharp
using Hyperbee.Collections.Extensions;

List<int> list = null;

Console.WriteLine( list.IsNullOrEmpty() ); // True
```

### Get the size of an array

`GetDimensions` returns the length of each dimension, and can also return the total number of items:

```csharp
using Hyperbee.Collections.Extensions;

var grid = new int[2, 3];
var dimensions = grid.GetDimensions( out var length );

Console.WriteLine( string.Join( " x ", dimensions ) ); // 2 x 3
Console.WriteLine( length );                           // 6
```

## ILinkedDictionary

The class is `ILinkedDictionaryExtensions`. The [LinkedDictionary](Linked-Dictionary.html) page has examples.

### Enter

```csharp
public static IDisposable Enter<TKey, TValue>( this ILinkedDictionary<TKey, TValue> linked );
public static IDisposable Enter<TKey, TValue>(
    this ILinkedDictionary<TKey, TValue> linked,
    IEnumerable<KeyValuePair<TKey, TValue>> collection );
```

Pushes a layer, and pops the top layer when you dispose the result. Dispose nested scopes in reverse order, as `using` does.

### TryAdd

```csharp
public static bool TryAdd<TKey, TValue>(
    this ILinkedDictionary<TKey, TValue> linked,
    LinkedNode linkedNode,
    TKey key,
    TValue value );
```

Adds a value unless the [selected layers](Linked-Dictionary.html#linkednode) contain the key. Returns `false` if they do. The check and the
write are two steps, so another thread can add the key in between.

### Select

```csharp
public static IEnumerable<TOutput> Select<TKey, TValue, TOutput>(
    this ILinkedDictionary<TKey, TValue> linked,
    Func<int, KeyValuePair<TKey, TValue>, TOutput> selector,
    LinkedNode options = LinkedNode.All );
```

Converts each item, together with the number of its layer. The top layer is `0`. By default, it includes masked values.

## IEnumerable

### ParallelEachAsync

```csharp
public static Task ParallelEachAsync<T>(
    this IEnumerable<T> source,
    Func<T, Task> asyncAction,
    CancellationToken cancellationToken = default );

public static Task ParallelEachAsync<T>(
    this IEnumerable<T> source,
    Func<T, Task> asyncAction,
    int maxDegreeOfParallelism,
    CancellationToken cancellationToken = default );

public static Task ParallelEachAsync<T>(
    this IEnumerable<T> source,
    Func<T, Task> asyncAction,
    ParallelOptions options );

public static Task ParallelEachAsync<T>(
    this IEnumerable<T> source,
    Func<T, Task> asyncAction,
    TaskScheduler scheduler,
    int maxDegreeOfParallelism,
    CancellationToken cancellationToken = default );
```

Runs an async action for each item. At most `maxDegreeOfParallelism` actions run at the same time. If the limit is not given, or is `0` or less,
it is `Environment.ProcessorCount`.

- The task completes when all running work has ended. If actions failed, it throws the first exception.
- Cancellation is checked before each item. A canceled call throws an `OperationCanceledException`. The token isn't passed to your action.
- A `null` source, action, or scheduler throws an `ArgumentNullException`. `null` options mean the defaults.

The class is `IEnumerableExtensions`.

## IDictionary

### ToExpando

```csharp
public static ExpandoObject ToExpando( this IDictionary<string, object> dictionary );
```

Copies a dictionary to an `ExpandoObject`. Values that are an `IDictionary<string, object>` are converted too. Values that are another
`ICollection`, such as an array, become a `List<object>`, and dictionaries in them are converted.

The class is `DictionaryExtensions`.

## NameValueCollection

### ToDictionary

```csharp
public static IDictionary<string, object> ToDictionary( this NameValueCollection collection, StringComparer comparer = default );
```

Copies the names and values to a dictionary. The default comparer is `StringComparer.OrdinalIgnoreCase`.

- A name with several values gets one string, with commas between the values.
- If two names in the collection are equal under `comparer`, the value is a `List<string>` with the value of each.
- A `null` name becomes the empty string.

The class is `NameValueCollectionExtensions`.

## ISet

### AddOrUpdate

```csharp
public static bool AddOrUpdate<T>( this ISet<T> set, T item );
```

Removes the item that equals `item`, if there is one, and adds `item`. Returns `true`. A `null` set throws an `ArgumentNullException`.

The class is `SetExtensions`.

## ICollection

### IsNullOrEmpty

```csharp
public static bool IsNullOrEmpty( this ICollection collection );
```

Returns `true` if the collection is `null` or has no items. It extends the non-generic `System.Collections.ICollection`, which arrays, `List<T>`,
and `Dictionary<TKey, TValue>` implement. `HashSet<T>` doesn't.

The class is `CollectionExtensions`.

## Array

### GetDimensions

```csharp
public static long[] GetDimensions( this Array array );
public static long[] GetDimensions( this Array array, out long arrayLength );
```

Returns the length of each dimension. `arrayLength` is the total number of items.

The class is `ArrayExtensions`.

## Disposable

```csharp
public sealed class Disposable : IDisposable
{
    public Disposable( Action dispose );
    public void Dispose();
}
```

Runs an action when it is disposed. The action runs once, even if you call `Dispose` again or from several threads. `Enter` returns one.

## KeyValidator

```csharp
public delegate bool KeyValidator( ReadOnlySpan<char> key );
```

A delegate that checks a key. It is in the `Hyperbee.Collections` namespace. No type in this package uses it. Libraries that build on this one do,
such as [Hyperbee.Templating](https://stillpoint-software.github.io/hyperbee.templating/).
