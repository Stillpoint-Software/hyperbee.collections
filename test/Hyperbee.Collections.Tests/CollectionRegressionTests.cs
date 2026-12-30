using System.Buffers;
using System.Collections.Specialized;
using Hyperbee.Collections.ArrayPool;
using Hyperbee.Collections.Extensions;

namespace Hyperbee.Collections.Tests;

// One or more tests for each bug found while raising coverage.

[TestClass]
public class CollectionRegressionTests
{
    // Deque

    [TestMethod]
    [DataRow( 0 )]
    [DataRow( 5 )] // the contents wrap around the end of the buffer
    public void Deque_RemoveRange_ShouldKeepOtherItems( int rotate )
    {
        for ( var size = 1; size <= 16; size++ )
        {
            for ( var index = 0; index < size; index++ )
            {
                for ( var count = 0; count <= size - index; count++ )
                {
                    var expected = Enumerable.Range( 0, size ).ToList();
                    var deque = new Deque<int>( 16 );

                    for ( var i = rotate; i > 0; i-- )
                        deque.AddFirst( -1 );

                    for ( var i = 0; i < rotate; i++ )
                        deque.RemoveLast();

                    deque.AddRangeLast( expected );

                    expected.RemoveRange( index, count );
                    deque.RemoveRange( index, count );

                    CollectionAssert.AreEqual( expected, deque.Select( x => x ).ToList(), $"size {size}, index {index}, count {count}" );
                }
            }
        }
    }

    [TestMethod]
    [DataRow( 2 )] // first half
    [DataRow( 7 )] // second half
    public void Deque_RemoveAt_ShouldReleaseRemovedItem( int index )
    {
        var deque = new Deque<object>( 16 );
        deque.AddRangeLast( Enumerable.Range( 0, 10 ).Select( _ => new object() ) );

        var expected = deque.Select( x => x ).ToList();
        expected.RemoveAt( index );
        deque.RemoveAt( index );

        CollectionAssert.AreEqual( expected, deque.Select( x => x ).ToList() );

        // a leftover reference in the buffer would keep the item alive
        var buffer = (object[]) typeof( Deque<object> )
            .GetField( "_buffer", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance )!
            .GetValue( deque );

        Assert.AreEqual( 9, buffer!.Count( x => x != null ) );
    }

    [TestMethod]
    [DataRow( 0 )]
    [DataRow( 3 )]
    public void Deque_CopyTo_ShouldStartAtArrayIndex( int rotate )
    {
        var deque = new Deque<int>( 4 );
        deque.AddRangeLast( Enumerable.Repeat( 0, rotate ) );

        for ( var i = 0; i < rotate; i++ )
            deque.RemoveFirst();

        deque.AddRangeLast( [1, 2, 3] );

        var result = new int[5];
        deque.CopyTo( result, 2 );

        CollectionAssert.AreEqual( new[] { 0, 0, 1, 2, 3 }, result );
    }

    [TestMethod]
    public void Deque_ShouldThrow_WhenIndexIsNegative()
    {
        var deque = new Deque<int>( [1, 2, 3] );

        Assert.ThrowsExactly<IndexOutOfRangeException>( () => deque[-1] );
        Assert.ThrowsExactly<IndexOutOfRangeException>( () => deque[-1] = 0 );
        Assert.ThrowsExactly<IndexOutOfRangeException>( () => deque.Insert( -1, 0 ) );
        Assert.ThrowsExactly<IndexOutOfRangeException>( () => deque.InsertRange( -1, [0] ) );
        Assert.ThrowsExactly<IndexOutOfRangeException>( () => deque.RemoveAt( -1 ) );
        Assert.ThrowsExactly<ArgumentOutOfRangeException>( () => deque.RemoveRange( 0, -1 ) );
        CollectionAssert.AreEqual( new[] { 1, 2, 3 }, deque.Select( x => x ).ToArray() );
    }

    [TestMethod]
    public void Deque_IndexOf_ShouldHandleNull()
    {
        var deque = new Deque<string>( [null, "a"] );

        Assert.AreEqual( 1, deque.IndexOf( "a" ) );
        Assert.AreEqual( 0, deque.IndexOf( null ) );
        Assert.IsTrue( deque.Remove( null ) );
        Assert.IsFalse( deque.Contains( null ) );
    }

    // DynamicDictionary

    [TestMethod]
    public void DynamicDictionary_Equals_ShouldCompareWithAnotherInstance()
    {
        object first = new DynamicDictionary();
        object second = new DynamicDictionary();
        object other = new IntDictionary();

        Assert.IsFalse( first.Equals( second ) );
        Assert.IsFalse( first.Equals( other ) );
        Assert.IsFalse( other.Equals( first ) );
        Assert.IsTrue( first.Equals( first ) );
    }

    private class IntDictionary : DynamicDictionaryBase<int>;

    // LinkedDictionary

    [TestMethod]
    public void LinkedDictionary_ToArray_ShouldReturnVisibleItems_WhenKeyIsMasked()
    {
        var linked = new LinkedDictionary<string, int>();
        linked.Push( new Dictionary<string, int> { ["a"] = 1, ["b"] = 2 } );
        linked.Push( new Dictionary<string, int> { ["a"] = 10 } );

        var expected = new KeyValuePair<string, int>[] { new( "a", 10 ), new( "b", 2 ) };

        CollectionAssert.AreEquivalent( expected, linked.ToArray() );
        CollectionAssert.AreEquivalent( expected, linked.ToList() );
    }

    [TestMethod]
    public void LinkedDictionary_AddToAll_ShouldReportMissingLayers()
    {
        var linked = new LinkedDictionary<string, int>();

        Assert.IsFalse( linked.Contains( LinkedNode.All, "a" ) );
        Assert.ThrowsExactly<InvalidOperationException>( () => linked.Add( LinkedNode.All, "a", 1 ) );
    }

    // PooledArray

    [TestMethod]
    public void PooledArray_CopyTo_ShouldStartAtDestinationIndex()
    {
        using var array = new PooledArray<int> { 1, 2, 3 };
        var result = new int[5];

        array.CopyTo( result, 1, 2, 2 );

        CollectionAssert.AreEqual( new[] { 0, 0, 2, 3, 0 }, result );
    }

    [TestMethod]
    public void PooledArray_Span_ShouldStopAtCount()
    {
        using var array = new PooledArray<int> { 1, 2, 3 };

        CollectionAssert.AreEqual( new[] { 3 }, array.AsSpan( 2, 3 ).ToArray() );
        CollectionAssert.AreEqual( new[] { 3 }, array.AsReadOnlySpan( 2, 3 ).ToArray() );
        Assert.AreEqual( 0, array.AsSpan( 3, 1 ).Length );
        Assert.ThrowsExactly<ArgumentOutOfRangeException>( () => array.AsSpan( 4, 1 ) );
        Assert.ThrowsExactly<ArgumentOutOfRangeException>( () => array.AsReadOnlySpan( 4, 1 ) );
    }

    [TestMethod]
    public void PooledArray_Growth_ShouldNotExposePoolData()
    {
        // the pool usually hands an array back to the thread that returned it
        static PooledArray<long> CreateFromUsedStorage()
        {
            var used = ArrayPool<long>.Shared.Rent( 64 );
            Array.Fill( used, 7 );
            ArrayPool<long>.Shared.Return( used );
            return new PooledArray<long>( 64 );
        }

        using var resized = CreateFromUsedStorage();
        resized.Resize( 10 );
        CollectionAssert.AreEqual( new long[10], resized.ToArray() );

        using var extended = CreateFromUsedStorage();
        extended[3] = 1;
        CollectionAssert.AreEqual( new long[] { 0, 0, 0, 1 }, extended.ToArray() );
    }

    // ConcurrentSet

    [TestMethod]
    public void ConcurrentSet_Constructor_ShouldRemoveDuplicatesWithComparer()
    {
        var set = new ConcurrentSet<string>( ["a", "A", "b"], StringComparer.OrdinalIgnoreCase );

        Assert.HasCount( 2, set );
    }

    [TestMethod]
    public void ConcurrentSet_CopyTo_ShouldFollowCollectionContract()
    {
        var set = new ConcurrentSet<int>( [1, 2, 3] );

        Assert.ThrowsExactly<ArgumentException>( () => set.CopyTo( new int[2], 0 ) );
        Assert.ThrowsExactly<ArgumentException>( () => set.CopyTo( new int[3], 1 ) );
        Assert.ThrowsExactly<ArgumentOutOfRangeException>( () => set.CopyTo( new int[3], -1 ) );
        Assert.ThrowsExactly<ArgumentNullException>( () => set.CopyTo( null, 0 ) );

        new ConcurrentSet<int>().CopyTo( [], 0 );
    }

    [TestMethod]
    public void ConcurrentSet_TryAdd_ShouldRejectNull()
    {
        Assert.ThrowsExactly<ArgumentNullException>( () => new ConcurrentSet<string>().TryAdd( null ) );
    }

    // DisjointSet

    [TestMethod]
    public void DisjointSet_FindGroup_ShouldUseComparer()
    {
        var set = new DisjointSet<string>( StringComparer.OrdinalIgnoreCase );
        set.TryAdd( ["a", "b"] );
        set.TryAdd( "c" );

        CollectionAssert.AreEquivalent( new[] { "a", "b" }, set.FindGroup( "A" ).ToArray() );
    }

    // Extensions

    [TestMethod]
    public void GetDimensions_ShouldReturnZeroLength_WhenAnyDimensionIsEmpty()
    {
        new int[0, 5].GetDimensions( out var first );
        new int[5, 0].GetDimensions( out var last );
        new int[2, 0, 5].GetDimensions( out var middle );

        Assert.AreEqual( 0, first );
        Assert.AreEqual( 0, last );
        Assert.AreEqual( 0, middle );
    }

    [TestMethod]
    public void ToDictionary_ShouldStoreNullNameAsEmptyString()
    {
        // HttpUtility.ParseQueryString( "?debug" ) produces a null name
        var collection = new NameValueCollection { { null, "debug" }, { "a", "1" } };

        var result = collection.ToDictionary();

        Assert.HasCount( 2, result );
        Assert.AreEqual( "debug", result[string.Empty] );
    }
}
