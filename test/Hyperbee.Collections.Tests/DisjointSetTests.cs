using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Hyperbee.Collections.Tests;

[TestClass]
public class DisjointSetTests
{
    [TestMethod]
    public void TryAdd_SingleItem_ShouldAddSuccessfully()
    {
        // Arrange
        var disjointSet = new DisjointSet<int>();

        // Act
        var result = disjointSet.TryAdd( 1 );

        // Assert
        Assert.IsTrue( result );
        Assert.AreEqual( 1, disjointSet.Count );
        Assert.AreEqual( 1, disjointSet.Find( 1 ) );
    }

    [TestMethod]
    public void TryAdd_DuplicateItem_ShouldNotAdd()
    {
        // Arrange
        var disjointSet = new DisjointSet<int>();
        disjointSet.TryAdd( 1 );

        // Act
        var result = disjointSet.TryAdd( 1 );

        // Assert
        Assert.IsFalse( result );
        Assert.AreEqual( 1, disjointSet.Count );
    }

    [TestMethod]
    public void TryAdd_MultipleItems_ShouldAddAndGroupCorrectly()
    {
        // Arrange
        var disjointSet = new DisjointSet<int>();

        // Act
        var result = disjointSet.TryAdd( [1, 2, 3] );

        // Assert
        Assert.IsTrue( result );
        Assert.AreEqual( 3, disjointSet.Count );
        Assert.AreEqual( 1, disjointSet.Find( 1 ) );
        Assert.AreEqual( 1, disjointSet.Find( 2 ) );
        Assert.AreEqual( 1, disjointSet.Find( 3 ) );
    }

    [TestMethod]
    public void Union_TwoItems_ShouldMergeGroups()
    {
        // Arrange
        var disjointSet = new DisjointSet<int>();
        disjointSet.TryAdd( 1 );
        disjointSet.TryAdd( 2 );

        // Act
        var result = disjointSet.Union( 1, 2 );

        // Assert
        Assert.IsTrue( result );
        Assert.AreEqual( 1, disjointSet.Find( 1 ) );
        Assert.AreEqual( 1, disjointSet.Find( 2 ) );
    }

    [TestMethod]
    public void Union_AlreadyInSameGroup_ShouldReturnFalse()
    {
        // Arrange
        var disjointSet = new DisjointSet<int>();
        disjointSet.TryAdd( [1, 2] );
        disjointSet.Union( 1, 2 );

        // Act
        var result = disjointSet.Union( 1, 2 );

        // Assert
        Assert.IsFalse( result );
    }

    [TestMethod]
    public void FindGroup_ShouldReturnAllItemsInSameGroup()
    {
        // Arrange
        var disjointSet = new DisjointSet<int>();
        disjointSet.TryAdd( [1, 3, 5] );
        disjointSet.TryAdd( [2, 4] );
        disjointSet.Union( 1, 2 );

        // Act
        var group = disjointSet.FindGroup( 1 ).ToList();

        // Assert
        CollectionAssert.AreEquivalent( (int[]) [1, 2, 3, 4, 5], group );
    }

    [TestMethod]
    public void Find_NonExistentItem_ShouldThrowException()
    {
        // Arrange
        var disjointSet = new DisjointSet<int>();

        // Act & Assert
        var exception = false;
        try
        {
            disjointSet.Find( 1 );
        }
        catch ( InvalidOperationException )
        {
            exception = true;
        }

        Assert.IsTrue( exception, "Expected InvalidOperationException was not thrown" );
    }

    [TestMethod]
    public void OnDisjointUnion_Callback_ShouldBeInvoked()
    {
        // Arrange
        var callbackInvoked = false;
        var disjointSet = new DisjointSet<int>( ( rep, retired ) =>
        {
            callbackInvoked = true;
            Assert.AreEqual( 1, rep );
            Assert.AreEqual( 2, retired );
        } );

        disjointSet.TryAdd( 1 );
        disjointSet.TryAdd( 2 );

        // Act
        disjointSet.Union( 1, 2 );

        // Assert
        Assert.IsTrue( callbackInvoked );
    }

    [TestMethod]
    public void TryAdd_Group_ShouldMergeWithExistingGroups()
    {
        var set = new DisjointSet<int>();
        set.TryAdd( [1, 2] );
        set.TryAdd( [3, 4] );

        // 2 and 3 already belong to different groups, so this joins them
        Assert.IsTrue( set.TryAdd( [2, 3, 5] ) );
        Assert.IsTrue( set.AreConnected( 1, 4 ) );
        Assert.IsTrue( set.AreConnected( 1, 5 ) );
        Assert.IsFalse( set.TryAdd( [1, 4] ) );
        Assert.AreEqual( 5, set.Count );
    }

    [TestMethod]
    public void TryAdd_Group_ShouldReturnFalse_WhenNullOrEmpty()
    {
        var set = new DisjointSet<int>();

        Assert.IsFalse( set.TryAdd( (IEnumerable<int>) null ) );
        Assert.IsFalse( set.TryAdd( Array.Empty<int>() ) );
        Assert.AreEqual( 0, set.Count );
    }

    [TestMethod]
    public void Find_ShouldReturnOneRepresentative_ForLongChain()
    {
        var set = new DisjointSet<int>();

        for ( var i = 0; i < 100; i++ )
            set.TryAdd( i );

        // each union puts the current root under a new one
        for ( var i = 1; i < 100; i++ )
            Assert.IsTrue( set.Union( i, i - 1 ) );

        for ( var i = 0; i < 100; i++ )
            Assert.AreEqual( 99, set.Find( i ) );
    }

    [TestMethod]
    public void Comparer_ShouldApplyToConnections()
    {
        var set = new DisjointSet<string>( StringComparer.OrdinalIgnoreCase );
        set.TryAdd( ["a", "b"] );

        Assert.IsFalse( set.TryAdd( "A" ) );
        Assert.IsTrue( set.AreConnected( "A", "B" ) );
    }

    [TestMethod]
    public void Clear_ShouldRemoveAllItems()
    {
        var set = new DisjointSet<int>();
        set.TryAdd( [1, 2] );

        CollectionAssert.AreEquivalent( new[] { 1, 2 }, set.Keys.ToArray() );
        CollectionAssert.AreEquivalent( new[] { 1, 2 }, set.ToArray() );

        set.Clear();
        Assert.IsEmpty( set );
    }
}
