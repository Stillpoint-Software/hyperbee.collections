namespace Hyperbee.Collections.Tests;

[TestClass]
public class ConcurrentSetTests
{
    [TestMethod]
    public void Constructor_ShouldCreateEmptySet()
    {
        var set = new ConcurrentSet<int>();

        Assert.IsTrue( set.IsEmpty );
        Assert.IsFalse( set.IsReadOnly );
        Assert.AreEqual( 0, set.Count );
    }

    [TestMethod]
    public void Constructor_ShouldRemoveDuplicatesFromCollection()
    {
        var set = new ConcurrentSet<int>( [1, 2, 2, 3, 3, 3] );

        CollectionAssert.AreEquivalent( new[] { 1, 2, 3 }, set.ToArray() );
    }

    [TestMethod]
    public void Constructor_ShouldUseComparer()
    {
        var set = new ConcurrentSet<string>( StringComparer.OrdinalIgnoreCase );

        Assert.IsTrue( set.TryAdd( "a" ) );
        Assert.IsFalse( set.TryAdd( "A" ) );
        Assert.IsTrue( set.Contains( "A" ) );
    }

    [TestMethod]
    public void Constructor_ShouldUseCollectionAndComparer()
    {
        var set = new ConcurrentSet<string>( ["a", "b"], StringComparer.OrdinalIgnoreCase );

        Assert.AreEqual( 2, set.Count );
        Assert.IsTrue( set.Contains( "A" ) );
        Assert.IsTrue( set.TryRemove( "B" ) );
    }

    [TestMethod]
    public void Constructor_ShouldThrow_WhenArgumentIsNull()
    {
        Assert.ThrowsExactly<ArgumentNullException>( () => new ConcurrentSet<string>( (IEnumerable<string>) null ) );
        Assert.ThrowsExactly<ArgumentNullException>( () => new ConcurrentSet<string>( (IEqualityComparer<string>) null ) );
        Assert.ThrowsExactly<ArgumentNullException>( () => new ConcurrentSet<string>( null, StringComparer.Ordinal ) );
        Assert.ThrowsExactly<ArgumentNullException>( () => new ConcurrentSet<string>( ["a"], null ) );
    }

    [TestMethod]
    public void Add_ShouldIgnoreExistingItem()
    {
        var set = new ConcurrentSet<int>();
        set.Add( 1 );
        set.Add( 1 );

        Assert.AreEqual( 1, set.Count );
    }

    [TestMethod]
    public void Remove_ShouldReportWhetherItemExisted()
    {
        var set = new ConcurrentSet<int>( [1, 2] );

        Assert.IsTrue( set.Remove( 1 ) );
        Assert.IsFalse( set.Remove( 1 ) );
        Assert.IsTrue( set.TryRemove( 2 ) );
        Assert.IsFalse( set.TryRemove( 2 ) );
        Assert.IsTrue( set.IsEmpty );
    }

    [TestMethod]
    public void Contains_ShouldReturnFalse_ForNullOrMissingItem()
    {
        var set = new ConcurrentSet<string>( ["a"] );

        Assert.IsFalse( set.Contains( null ) );
        Assert.IsFalse( set.Contains( "b" ) );
    }

    [TestMethod]
    public void Clear_ShouldRemoveAllItems()
    {
        var set = new ConcurrentSet<int>( [1, 2] );
        set.Clear();

        Assert.IsTrue( set.IsEmpty );
    }

    [TestMethod]
    public void CopyTo_ShouldStartAtArrayIndex()
    {
        var set = new ConcurrentSet<int>( [1, 2, 3] );
        var result = new int[5];

        set.CopyTo( result, 2 );

        CollectionAssert.AreEqual( new[] { 0, 0 }, result[..2] );
        CollectionAssert.AreEquivalent( new[] { 1, 2, 3 }, result[2..] );
    }

    [TestMethod]
    public void TryAdd_ShouldSucceedOncePerItem_WhenCalledConcurrently()
    {
        var set = new ConcurrentSet<int>();
        var added = 0;

        // every value is offered 8 times from competing threads
        Parallel.For( 0, 8000, i =>
        {
            if ( set.TryAdd( i % 1000 ) )
                Interlocked.Increment( ref added );
        } );

        Assert.AreEqual( 1000, added );
        Assert.AreEqual( 1000, set.Count );
    }
}
