using Hyperbee.Collections.ArrayPool;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Hyperbee.Collections.Tests.ArrayPool;

[TestClass]
public class PooledArrayTests
{
    [TestMethod]
    public void Add_ShouldIncreaseCount()
    {
        // Arrange
        using var array = new PooledArray<int>();

        // Act
        array.Add( 10 );

        // Assert
        Assert.AreEqual( 1, array.Count );
        Assert.AreEqual( 10, array[0] );
    }

    [TestMethod]
    public void Indexer_ShouldThrow_WhenOutOfRange()
    {
        // Arrange
        using var array = new PooledArray<int>();

        // Act & Assert
        var exception = false;
        try
        {
            _ = array[0];
        }
        catch ( ArgumentOutOfRangeException )
        {
            exception = true;
        }

        Assert.IsTrue( exception, "Expected ArgumentOutOfRangeException was not thrown" );
    }

    [TestMethod]
    public void CopyTo_ShouldCopyFilteredItems()
    {
        // Arrange
        using var source = new PooledArray<int>();
        source.Add( 1 );
        source.Add( 2 );
        source.Add( 3 );

        // Act
        using var result = source.CopyTo( x => x > 1 );

        // Assert
        Assert.AreEqual( 2, result.Count );
        Assert.AreEqual( 2, result[0] );
        Assert.AreEqual( 3, result[1] );
    }

    [TestMethod]
    public void Dispose_ShouldReleaseMemory()
    {
        // Arrange
        var array = new PooledArray<int>();

        // Act
        array.Dispose();

        // Assert
        var exception = false;
        try
        {
            array.Add( 1 );
        }
        catch ( ObjectDisposedException )
        {
            exception = true;
        }

        Assert.IsTrue( exception, "Expected ObjectDisposedException was not thrown" );
    }

    [TestMethod]
    public void Insert_ShouldShiftElements()
    {
        // Arrange
        using var array = new PooledArray<int>();
        array.Add( 1 );
        array.Add( 2 );

        // Act
        array.Insert( 1, 99 );

        // Assert
        Assert.AreEqual( 3, array.Count );
        Assert.AreEqual( 1, array[0] );
        Assert.AreEqual( 99, array[1] );
        Assert.AreEqual( 2, array[2] );
    }

    [TestMethod]
    public void Remove_ShouldRemoveElement()
    {
        // Arrange
        using var array = new PooledArray<int>();
        array.Add( 1 );
        array.Add( 2 );
        array.Add( 3 );

        // Act
        array.Remove( 1 );

        // Assert
        Assert.AreEqual( 2, array.Count );
        Assert.AreEqual( 1, array[0] );
        Assert.AreEqual( 3, array[1] );
    }

    private static PooledArray<int> Create( params int[] items )
    {
        var array = new PooledArray<int>();

        foreach ( var item in items )
            array.Add( item );

        return array;
    }

    [TestMethod]
    public void Add_ShouldKeepItems_WhenArrayGrows()
    {
        using var array = new PooledArray<int>( 1 );

        for ( var i = 0; i < 1000; i++ )
            array.Add( i );

        CollectionAssert.AreEqual( Enumerable.Range( 0, 1000 ).ToArray(), array.ToArray() );
    }

    [TestMethod]
    public void Indexer_ShouldReplaceOrExtend()
    {
        using var array = Create( 1, 2 );

        array[0] = 9;
        array[2] = 3; // one past the end appends

        CollectionAssert.AreEqual( new[] { 9, 2, 3 }, array.ToArray() );
    }

    [TestMethod]
    public void Span_ShouldCoverOnlyUsedItems()
    {
        using var array = Create( 1, 2, 3 );

        CollectionAssert.AreEqual( new[] { 1, 2, 3 }, array.AsReadOnlySpan().ToArray() );
        CollectionAssert.AreEqual( new[] { 2, 3 }, array.AsReadOnlySpan( 1, 2 ).ToArray() );
        CollectionAssert.AreEqual( new[] { 1, 2, 3 }, array.AsSpan( 0, 100 ).ToArray() );

        array.AsSpan()[1] = 20; // the span writes through to the array
        Assert.AreEqual( 20, array[1] );
    }

    [TestMethod]
    public void CopyTo_ShouldCopyRangeToPooledArray()
    {
        using var source = Create( 1, 2, 3, 4 );
        using var destination = Create( 0, 0, 0, 0 );

        source.CopyTo( destination, 1, 2, 2 );

        CollectionAssert.AreEqual( new[] { 0, 0, 2, 3 }, destination.ToArray() );
    }

    [TestMethod]
    public void CopyTo_ShouldValidatePooledArrayArguments()
    {
        using var source = Create( 1, 2, 3 );
        using var destination = Create( 0, 0 );

        Assert.ThrowsExactly<ArgumentNullException>( () => source.CopyTo( (PooledArray<int>) null, 0, 0, 1 ) );
        Assert.ThrowsExactly<ArgumentOutOfRangeException>( () => source.CopyTo( destination, 3, 0, 1 ) );
        Assert.ThrowsExactly<ArgumentOutOfRangeException>( () => source.CopyTo( destination, 0, 0, -1 ) );
        Assert.ThrowsExactly<ArgumentException>( () => source.CopyTo( destination, 2, 0, 2 ) );
        Assert.ThrowsExactly<ArgumentException>( () => source.CopyTo( destination, 0, 0, 3 ) );

        source.CopyTo( destination, 0, 0, 0 );
        CollectionAssert.AreEqual( new[] { 0, 0 }, destination.ToArray() );
    }

    [TestMethod]
    public void CopyTo_ShouldCopyRangeToArray()
    {
        using var source = Create( 1, 2, 3 );
        var destination = new int[3];

        source.CopyTo( destination, 1, 0, -1 ); // a negative count copies the rest

        CollectionAssert.AreEqual( new[] { 2, 3, 0 }, destination );
    }

    [TestMethod]
    public void CopyTo_ShouldValidateArrayArguments()
    {
        using var source = Create( 1, 2, 3 );

        Assert.ThrowsExactly<ArgumentNullException>( () => source.CopyTo( (int[]) null, 0, 0, 1 ) );
        Assert.ThrowsExactly<ArgumentOutOfRangeException>( () => source.CopyTo( new int[3], 3, 0, 1 ) );
        Assert.ThrowsExactly<ArgumentOutOfRangeException>( () => source.CopyTo( new int[3], 2, 0, 2 ) );
        Assert.ThrowsExactly<ArgumentException>( () => source.CopyTo( new int[2], 0, 0, 3 ) );
    }

    [TestMethod]
    public void InsertAndRemove_ShouldThrow_WhenIndexIsOutOfRange()
    {
        using var array = Create( 1 );

        Assert.ThrowsExactly<ArgumentOutOfRangeException>( () => array.Insert( 2, 0 ) );
        Assert.ThrowsExactly<ArgumentOutOfRangeException>( () => array.Insert( -1, 0 ) );
        Assert.ThrowsExactly<ArgumentOutOfRangeException>( () => array.Remove( 1 ) );
        Assert.ThrowsExactly<ArgumentOutOfRangeException>( () => array.Remove( -1 ) );
    }

    [TestMethod]
    public void Remove_ShouldRemoveMatchingItems()
    {
        using var array = Create( 1, 2, 3, 4, 5 );

        array.Remove( x => x % 2 == 0 );

        CollectionAssert.AreEqual( new[] { 1, 3, 5 }, array.ToArray() );
    }

    [TestMethod]
    public void Remove_ShouldPassProjectedIndexToPredicate()
    {
        using var array = Create( 10, 20, 30, 40 );
        var indexes = new List<int>();

        array.Remove( ( item, index ) =>
        {
            indexes.Add( index );
            return item == 20;
        } );

        // 30 is seen at index 1, where it lands after 20 is removed
        CollectionAssert.AreEqual( new[] { 0, 1, 1, 2 }, indexes );
        CollectionAssert.AreEqual( new[] { 10, 30, 40 }, array.ToArray() );
        Assert.ThrowsExactly<ArgumentNullException>( () => array.Remove( (Func<int, int, bool>) null ) );
    }

    [TestMethod]
    public void Resize_ShouldShrinkAndGrow()
    {
        using var array = Create( 1, 2, 3 );

        array.Resize( 1 );
        CollectionAssert.AreEqual( new[] { 1 }, array.ToArray() );

        array.Resize( 500 );
        Assert.AreEqual( 500, array.Count );
        Assert.AreEqual( 1, array[0] );
        Assert.ThrowsExactly<ArgumentOutOfRangeException>( () => array.Resize( -1 ) );
    }

    [TestMethod]
    public void Sort_ShouldOrderOnlyUsedItems()
    {
        using var array = Create( 2, 3, 1 );

        array.Sort( ( x, y ) => y.CompareTo( x ) );

        CollectionAssert.AreEqual( new[] { 3, 2, 1 }, array.ToArray() );
    }

    [TestMethod]
    public void Dispose_ShouldBeSafeToCallTwice()
    {
        var array = Create( 1 );
        array.Dispose();
        array.Dispose();

        Assert.ThrowsExactly<ObjectDisposedException>( () => array.Count );
        Assert.ThrowsExactly<ObjectDisposedException>( () => array[0] );
        Assert.ThrowsExactly<ObjectDisposedException>( () => array.AsSpan() );
    }
}
