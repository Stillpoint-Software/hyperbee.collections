using Hyperbee.Collections.ArrayPool;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Hyperbee.Collections.Tests.ArrayPool;

[TestClass]
public class PooledStackTests
{
    [TestMethod]
    public void Push_ShouldIncreaseCount()
    {
        // Arrange
        using var stack = new PooledStack<int>();

        // Act
        stack.Push( 10 );

        // Assert
        Assert.AreEqual( 1, stack.Count );
    }

    [TestMethod]
    public void Pop_ShouldReturnLastItem()
    {
        // Arrange
        using var stack = new PooledStack<int>();
        stack.Push( 10 );
        stack.Push( 20 );

        // Act
        var result = stack.Pop();

        // Assert
        Assert.AreEqual( 20, result );
        Assert.AreEqual( 1, stack.Count );
    }

    [TestMethod]
    public void Pop_ShouldThrow_WhenStackIsEmpty()
    {
        // Arrange
        using var stack = new PooledStack<int>();

        // Act & Assert
        var exception = false;
        try
        {
            stack.Pop();
        }
        catch ( InvalidOperationException )
        {
            exception = true;
        }

        Assert.IsTrue( exception, "Expected InvalidOperationException was not thrown" );
    }

    [TestMethod]
    public void Peek_ShouldReturnLastItemWithoutRemoval()
    {
        // Arrange
        using var stack = new PooledStack<int>();
        stack.Push( 10 );
        stack.Push( 20 );

        // Act
        var result = stack.Peek();

        // Assert
        Assert.AreEqual( 20, result );
        Assert.AreEqual( 2, stack.Count );
    }

    [TestMethod]
    public void Clear_ShouldEmptyTheStack()
    {
        // Arrange
        using var stack = new PooledStack<int>();
        stack.Push( 10 );
        stack.Push( 20 );

        // Act
        stack.Clear();

        // Assert
        Assert.AreEqual( 0, stack.Count );
    }

    [TestMethod]
    public void Dispose_ShouldReleaseMemory()
    {
        // Arrange
        var stack = new PooledStack<int>();

        // Act
        stack.Dispose();

        // Assert
        var exception = false;
        try
        {
            stack.Push( 1 );
        }
        catch ( ObjectDisposedException )
        {
            exception = true;
        }

        Assert.IsTrue( exception, "Expected ObjectDisposedException was not thrown" );
    }

    [TestMethod]
    public void PushAndPop_ShouldKeepOrder_WhenStackGrowsAndIsReused()
    {
        using var stack = new PooledStack<int>( 1 );

        for ( var i = 0; i < 100; i++ )
            stack.Push( i );

        for ( var i = 99; i >= 0; i-- )
            Assert.AreEqual( i, stack.Pop() );

        stack.Push( 7 );
        stack.Clear();
        stack.Push( 8 );

        Assert.AreEqual( 1, stack.Count );
        Assert.AreEqual( 8, stack.Peek() );
    }

    [TestMethod]
    public void Peek_ShouldThrow_WhenStackIsEmpty()
    {
        using var stack = new PooledStack<int>();

        Assert.ThrowsExactly<InvalidOperationException>( () => stack.Peek() );
    }

    [TestMethod]
    public void Dispose_ShouldBeSafeToCallTwice()
    {
        var stack = new PooledStack<int>();
        stack.Dispose();
        stack.Dispose();

        Assert.ThrowsExactly<ObjectDisposedException>( () => stack.Count );
    }
}
