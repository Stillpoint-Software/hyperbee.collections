namespace Hyperbee.Collections.Tests;

[TestClass]
public class OrderedSetTests
{
    [TestMethod]
    public void Enumeration_ShouldKeepInsertionOrder()
    {
        var set = new OrderedSet<string> { "c", "a", "b" };
        set.Insert( 1, "x" );
        set.Remove( "a" );

        CollectionAssert.AreEqual( new[] { "c", "x", "b" }, set.ToArray() );
    }

    [TestMethod]
    public void Add_ShouldThrow_WhenItemExists()
    {
        var set = new OrderedSet<string> { "a" };

        Assert.ThrowsExactly<ArgumentException>( () => set.Add( "a" ) );
        Assert.HasCount( 1, set );
    }

    [TestMethod]
    public void Lookup_ShouldWorkByItemAndByIndex()
    {
        IOrderedSet<string> set = new OrderedSet<string> { "a", "b" };

        Assert.AreEqual( "b", set[1] );
        Assert.AreEqual( "b", set["b"] );
        Assert.IsTrue( set.TryGetValue( "a", out var item ) );
        Assert.AreEqual( "a", item );
        Assert.IsFalse( set.TryGetValue( "z", out _ ) );
        Assert.ThrowsExactly<KeyNotFoundException>( () => set["z"] );
    }

    [TestMethod]
    public void IntIndexer_ShouldFindByItem_AndByIndexThroughIList()
    {
        var set = new OrderedSet<int> { 30, 10, 20 };

        Assert.AreEqual( 10, set[10] );
        Assert.AreEqual( 30, ((IList<int>) set)[0] );
    }
}
