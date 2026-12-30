using System.Runtime.Versioning;

namespace Hyperbee.Collections.Tests;

// OrderedDictionary exists only in the netstandard2.1 build. Newer frameworks
// provide System.Collections.Generic.OrderedDictionary.

[TestClass]
public class OrderedDictionaryTests
{
    private static OrderedDictionary<string, int> Create() => new() { { "c", 3 }, { "a", 1 }, { "b", 2 } };

    private static string Items( IEnumerable<KeyValuePair<string, int>> dictionary ) =>
        string.Join( ",", dictionary.Select( pair => $"{pair.Key}={pair.Value}" ) );

    [TestMethod]
    public void Library_ShouldBeNetStandardBuild()
    {
        // guards the project reference: without it these tests would cover the wrong build
        var attribute = (TargetFrameworkAttribute) Attribute.GetCustomAttribute(
            typeof( Deque<> ).Assembly, typeof( TargetFrameworkAttribute ) );

        Assert.AreEqual( ".NETStandard,Version=v2.1", attribute!.FrameworkName );
    }

    [TestMethod]
    public void Enumeration_ShouldKeepInsertionOrder()
    {
        Assert.AreEqual( "c=3,a=1,b=2", Items( Create() ) );
    }

    [TestMethod]
    public void Set_ShouldKeepPosition_ForExistingKey()
    {
        var dictionary = Create();
        dictionary["a"] = 10;
        dictionary[2] = 20;
        dictionary["d"] = 4;

        Assert.AreEqual( "c=3,a=10,b=20,d=4", Items( dictionary ) );
        Assert.AreEqual( 20, dictionary["b"] );
        Assert.AreEqual( 10, dictionary[1] );
    }

    [TestMethod]
    public void InsertAndRemove_ShouldKeepIndexAndKeyInStep()
    {
        var dictionary = Create();
        dictionary.Insert( 1, "x", 9 );
        Assert.AreEqual( "c=3,x=9,a=1,b=2", Items( dictionary ) );

        dictionary.RemoveAt( 0 );
        Assert.IsFalse( dictionary.ContainsKey( "c" ) );

        Assert.IsTrue( dictionary.Remove( "a" ) );
        Assert.IsFalse( dictionary.Remove( "a" ) );
        Assert.AreEqual( "x=9,b=2", Items( dictionary ) );
        Assert.AreEqual( 1, dictionary.IndexOfKey( "b" ) );
        Assert.AreEqual( -1, dictionary.IndexOfKey( "a" ) );
        Assert.AreEqual( 2, dictionary.Count );
    }

    [TestMethod]
    public void Comparer_ShouldApplyToKeysAndIndexes()
    {
        var dictionary = new OrderedDictionary<string, int>( StringComparer.OrdinalIgnoreCase ) { { "a", 1 } };
        dictionary["A"] = 2;

        Assert.AreEqual( 1, dictionary.Count );
        Assert.AreEqual( 0, dictionary.IndexOfKey( "A" ) );
        Assert.IsTrue( dictionary.TryGetValue( "a", out var value ) );
        Assert.AreEqual( 2, value );
        Assert.IsTrue( dictionary.Remove( "A" ) );
    }

    [TestMethod]
    public void Arguments_ShouldBeValidated()
    {
        var dictionary = Create();

        Assert.ThrowsExactly<ArgumentOutOfRangeException>( () => new OrderedDictionary<string, int>( -1 ) );
        Assert.ThrowsExactly<ArgumentException>( () => dictionary.Add( "a", 0 ) );
        Assert.ThrowsExactly<ArgumentException>( () => dictionary.Insert( 0, "a", 0 ) );
        Assert.ThrowsExactly<ArgumentOutOfRangeException>( () => dictionary.Insert( 4, "x", 0 ) );
        Assert.ThrowsExactly<ArgumentOutOfRangeException>( () => dictionary.RemoveAt( 3 ) );
        Assert.ThrowsExactly<ArgumentOutOfRangeException>( () => dictionary[3] = 0 );
        Assert.ThrowsExactly<ArgumentNullException>( () => dictionary.Remove( null ) );
        Assert.ThrowsExactly<ArgumentNullException>( () => dictionary.IndexOfKey( null ) );
        Assert.ThrowsExactly<KeyNotFoundException>( () => dictionary["z"] );

        // a rejected key must not leave a partial entry behind
        Assert.AreEqual( "c=3,a=1,b=2", Items( dictionary ) );
    }

    [TestMethod]
    public void Clear_ShouldRemoveAllItems()
    {
        var dictionary = Create();
        dictionary.Clear();

        Assert.AreEqual( 0, dictionary.Count );
        Assert.IsFalse( dictionary.ContainsKey( "a" ) );
    }

    [TestMethod]
    public void CollectionInterface_ShouldAddFindAndRemovePairs()
    {
        ICollection<KeyValuePair<string, int>> collection = new OrderedDictionary<string, int>( 4 );
        var pair = new KeyValuePair<string, int>( "a", 1 );

        collection.Add( pair );
        Assert.IsTrue( collection.Contains( pair ) );
        Assert.IsFalse( collection.IsReadOnly );
        Assert.IsTrue( collection.Remove( pair ) );
        Assert.IsEmpty( collection );
    }
}
