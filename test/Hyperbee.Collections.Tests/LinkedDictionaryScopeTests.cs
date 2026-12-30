using System.Collections;
using Hyperbee.Collections.Extensions;

namespace Hyperbee.Collections.Tests;

// Lookup, masking, counting, and scope lifetime across layers.

[TestClass]
public class LinkedDictionaryScopeTests
{
    // base: a=1, b=2    top: a=10, c=30
    private static LinkedDictionary<string, int> CreateLayers()
    {
        var linked = new LinkedDictionary<string, int>();
        linked.Push( "base", new Dictionary<string, int> { ["a"] = 1, ["b"] = 2 } );
        linked.Push( "top", new Dictionary<string, int> { ["a"] = 10, ["c"] = 30 } );
        return linked;
    }

    private static string[] Layers( LinkedDictionary<string, int> linked ) =>
        linked.Nodes()
            .Select( node => string.Join( ",", node.Dictionary.OrderBy( x => x.Key ).Select( x => $"{x.Key}={x.Value}" ) ) )
            .ToArray();

    [TestMethod]
    public void Get_ShouldReturnNearestValue()
    {
        var linked = CreateLayers();

        Assert.AreEqual( 10, linked["a"] );
        Assert.AreEqual( 2, linked["b"] );
        Assert.IsTrue( linked.TryGetValue( "c", out var value ) );
        Assert.AreEqual( 30, value );
        Assert.IsTrue( linked.ContainsKey( "b" ) );
    }

    [TestMethod]
    public void Get_ShouldFail_WhenKeyIsMissing()
    {
        var linked = CreateLayers();

        Assert.IsFalse( linked.TryGetValue( "z", out _ ) );
        Assert.IsFalse( linked.ContainsKey( "z" ) );
        Assert.ThrowsExactly<KeyNotFoundException>( () => linked["z"] );
    }

    [TestMethod]
    public void Pop_ShouldRestoreMaskedValues()
    {
        var linked = CreateLayers();

        Assert.AreEqual( "top", linked.Name );
        Assert.AreEqual( "top", linked.Pop().Name );
        Assert.AreEqual( "base", linked.Name );
        Assert.AreEqual( 1, linked["a"] );
        Assert.IsFalse( linked.ContainsKey( "c" ) );
    }

    [TestMethod]
    public void TryPop_ShouldReturnFalse_WhenThereAreNoLayers()
    {
        var linked = CreateLayers();

        Assert.IsTrue( linked.TryPop( out _ ) );
        Assert.IsTrue( linked.TryPop( out _ ) );
        Assert.IsFalse( linked.TryPop( out _ ) );
        Assert.ThrowsExactly<InvalidOperationException>( () => linked.Name );
    }

    [TestMethod]
    [DataRow( LinkedNode.Current, "a=10,b=99,c=30", "a=1,b=2" )]
    [DataRow( LinkedNode.Single, "a=10,c=30", "a=1,b=99" )]
    [DataRow( LinkedNode.All, "a=10,b=99,c=30", "a=1,b=99" )]
    public void Set_ShouldWriteToSelectedLayers( LinkedNode linkedNode, string top, string bottom )
    {
        var linked = CreateLayers();
        linked[linkedNode, "b"] = 99;

        CollectionAssert.AreEqual( new[] { top, bottom }, Layers( linked ) );
    }

    [TestMethod]
    public void Set_ShouldWriteNewKeyToCurrentLayer()
    {
        var linked = CreateLayers();
        linked["x"] = 1;
        linked[LinkedNode.Single, "y"] = 2;

        CollectionAssert.AreEqual( new[] { "a=10,c=30,x=1,y=2", "a=1,b=2" }, Layers( linked ) );
    }

    [TestMethod]
    public void Set_ShouldThrow_WhenThereAreNoLayers()
    {
        var linked = new LinkedDictionary<string, int>();

        Assert.ThrowsExactly<InvalidOperationException>( () => linked["a"] = 1 );
    }

    [TestMethod]
    public void Add_ShouldMaskOuterKey_ButRejectCurrentKey()
    {
        var linked = CreateLayers();
        linked.Add( "b", 20 );

        Assert.AreEqual( 20, linked["b"] );
        Assert.ThrowsExactly<ArgumentException>( () => linked.Add( "a", 0 ) );
    }

    [TestMethod]
    public void TryAdd_ShouldReturnFalse_WhenSelectedLayerHasKey()
    {
        var linked = CreateLayers();

        Assert.IsFalse( linked.TryAdd( LinkedNode.Single, "b", 20 ) );
        Assert.IsTrue( linked.TryAdd( LinkedNode.Current, "b", 20 ) );
        CollectionAssert.AreEqual( new[] { "a=10,b=20,c=30", "a=1,b=2" }, Layers( linked ) );
    }

    [TestMethod]
    [DataRow( LinkedNode.Current, "c=30", "a=1,b=2" )]
    [DataRow( LinkedNode.Single, "c=30", "a=1,b=2" )]
    [DataRow( LinkedNode.All, "c=30", "b=2" )]
    public void Remove_ShouldRemoveFromSelectedLayers( LinkedNode linkedNode, string top, string bottom )
    {
        var linked = CreateLayers();

        Assert.IsTrue( linked.Remove( linkedNode, "a" ) );
        CollectionAssert.AreEqual( new[] { top, bottom }, Layers( linked ) );
    }

    [TestMethod]
    public void Remove_ShouldReachOuterLayer_OnlyWhenSelected()
    {
        var linked = CreateLayers();

        Assert.IsFalse( linked.Remove( "b" ) );
        Assert.IsTrue( linked.Remove( LinkedNode.Single, "b" ) );
        Assert.IsFalse( linked.Remove( LinkedNode.All, "b" ) );
    }

    [TestMethod]
    [DataRow( LinkedNode.Current, 2, 1 )]
    [DataRow( LinkedNode.Single, 3, 2 )]
    [DataRow( LinkedNode.All, 4, 2 )]
    public void CountKeys_ShouldCountSelectedLayers( LinkedNode linkedNode, int expected, int expectedOverFive )
    {
        var linked = CreateLayers();
        linked[LinkedNode.Current, "a"] = 5;
        linked[LinkedNode.Single, "b"] = 6;

        Assert.AreEqual( expected, linked.CountKeys( linkedNode ) );
        Assert.AreEqual( expectedOverFive, linked.CountKeys( linkedNode, pair => pair.Value > 5 ) );
    }

    [TestMethod]
    public void CountKeys_ShouldValidateArguments()
    {
        var linked = CreateLayers();

        Assert.AreEqual( 3, linked.Count );
        Assert.ThrowsExactly<ArgumentNullException>( () => linked.CountKeys( LinkedNode.All, null ) );
        Assert.ThrowsExactly<ArgumentOutOfRangeException>( () => linked.CountKeys( (LinkedNode) 99 ) );
        Assert.ThrowsExactly<ArgumentOutOfRangeException>( () => linked.CountKeys( (LinkedNode) 99, _ => true ) );
    }

    [TestMethod]
    [DataRow( LinkedNode.Current, "a,c", "10,30" )]
    [DataRow( LinkedNode.Single, "a,b,c", "10,2,30" )]
    [DataRow( LinkedNode.All, "a,a,b,c", "10,1,2,30" )]
    public void Enumerate_ShouldReturnSelectedLayers( LinkedNode linkedNode, string keys, string values )
    {
        var linked = CreateLayers();

        CollectionAssert.AreEquivalent( keys.Split( ',' ), linked.EnumerateKeys( linkedNode ).ToArray() );
        CollectionAssert.AreEquivalent( values.Split( ',' ).Select( int.Parse ).ToArray(), linked.EnumerateValues( linkedNode ).ToArray() );
    }

    [TestMethod]
    public void EnumerateItems_ShouldApplyFilter()
    {
        var linked = CreateLayers();
        var result = linked.EnumerateItems( LinkedNode.All, pair => pair.Value < 10 );

        CollectionAssert.AreEquivalent( new[] { 1, 2 }, result.Select( pair => pair.Value ).ToArray() );
    }

    [TestMethod]
    public void Clear_ShouldRejectSingle_AndRemoveLayersWithoutArgument()
    {
        var linked = CreateLayers();

        Assert.ThrowsExactly<NotSupportedException>( () => linked.Clear( LinkedNode.Single ) );

        linked.Clear( LinkedNode.All );
        Assert.HasCount( 2, linked.Nodes().ToArray() );

        linked.Clear();
        Assert.IsEmpty( linked.Nodes() );
    }

    [TestMethod]
    public void Comparer_ShouldApplyToEveryLayer()
    {
        var linked = new LinkedDictionary<string, int>( StringComparer.OrdinalIgnoreCase );
        linked.Push( new Dictionary<string, int> { ["a"] = 1 } );
        linked.Push( new Dictionary<string, int> { ["A"] = 2 } );

        Assert.AreEqual( 2, linked["a"] );
        Assert.HasCount( 1, linked.EnumerateKeys().ToArray() );
        Assert.AreEqual( 1, linked.CountKeys( LinkedNode.Single ) );
    }

    [TestMethod]
    public void Constructor_ShouldCreateLayerFromCollection()
    {
        var source = new Dictionary<string, int> { ["a"] = 1 };

        Assert.AreEqual( 1, new LinkedDictionary<string, int>( source )["a"] );
        Assert.AreEqual( 1, new LinkedDictionary<string, int>( source, StringComparer.OrdinalIgnoreCase )["A"] );
    }

    [TestMethod]
    public void Enter_ShouldPopScopeOnce_WhenDisposed()
    {
        var linked = CreateLayers();

        var scope = linked.Enter( new Dictionary<string, int> { ["a"] = 100 } );
        Assert.AreEqual( 100, linked["a"] );

        scope.Dispose();
        scope.Dispose(); // a second dispose must not pop another layer

        Assert.AreEqual( 10, linked["a"] );

        using ( linked.Enter() )
        {
            linked["a"] = 200;
            Assert.AreEqual( 200, linked["a"] );
        }

        Assert.AreEqual( 10, linked["a"] );
        Assert.HasCount( 2, linked.Nodes().ToArray() );
    }

    [TestMethod]
    public void DictionaryInterface_ShouldExposeVisibleItems()
    {
        IDictionary<string, int> dictionary = CreateLayers();

        Assert.IsFalse( dictionary.IsReadOnly );
        CollectionAssert.AreEquivalent( new[] { "a", "b", "c" }, dictionary.Keys.ToArray() );
        CollectionAssert.AreEquivalent( new[] { 10, 2, 30 }, dictionary.Values.ToArray() );
    }

    [TestMethod]
    public void CollectionInterface_ShouldAddFindAndRemovePairs()
    {
        var linked = CreateLayers();
        ICollection<KeyValuePair<string, int>> collection = linked;

        collection.Add( new KeyValuePair<string, int>( "x", 1 ) );
        Assert.AreEqual( 1, linked["x"] );

        Assert.IsTrue( collection.Contains( new KeyValuePair<string, int>( "b", 2 ) ) );
        Assert.IsFalse( collection.Contains( new KeyValuePair<string, int>( "b", 3 ) ) );
        Assert.IsFalse( collection.Remove( new KeyValuePair<string, int>( "b", 3 ) ) );
        Assert.IsTrue( collection.Remove( new KeyValuePair<string, int>( "b", 2 ) ) );
        Assert.IsFalse( linked.ContainsKey( "b" ) );
    }

    [TestMethod]
    public void CopyTo_ShouldStartAtArrayIndex_AndValidateArguments()
    {
        ICollection<KeyValuePair<string, int>> collection = new LinkedDictionary<string, int>( new Dictionary<string, int> { ["a"] = 1 } );
        var result = new KeyValuePair<string, int>[2];

        collection.CopyTo( result, 1 );

        Assert.IsNull( result[0].Key );
        Assert.AreEqual( "a", result[1].Key );

        Assert.ThrowsExactly<ArgumentNullException>( () => collection.CopyTo( null, 0 ) );
        Assert.ThrowsExactly<ArgumentOutOfRangeException>( () => collection.CopyTo( result, -1 ) );
        Assert.ThrowsExactly<ArgumentException>( () => collection.CopyTo( result, 2 ) );
    }

    [TestMethod]
    public void Enumerator_ShouldReturnEveryLayer()
    {
        var count = 0;

        foreach ( var _ in (IEnumerable) CreateLayers() )
            count++;

        Assert.AreEqual( 4, count );
    }
}
