using System.Collections.Concurrent;
using Hyperbee.Collections.Extensions;

namespace Hyperbee.Collections.Tests.Extensions;

[TestClass]
public class IEnumerableExtensionsTests
{
    private List<int> _testData;

    [TestInitialize]
    public void TestInitialize()
    {
        _testData = Enumerable.Range( 1, 100 ).ToList();
    }

    [TestMethod]
    public async Task ParallelEachAsync_ShouldExecuteDelegateForAllItems()
    {
        // Arrange
        var processedItems = new ConcurrentBag<int>();

        // Act
        await _testData.ParallelEachAsync( async item =>
        {
            processedItems.Add( item );
            await Task.Yield();
        } );

        // Assert
        CollectionAssert.AreEquivalent( _testData, processedItems.ToList() );
    }

    [TestMethod]
    public async Task ParallelEachAsync_ShouldHandleEmptyCollection()
    {
        // Arrange
        var emptyData = new List<int>();
        var processedItems = new ConcurrentBag<int>();

        // Act
        await emptyData.ParallelEachAsync( async item =>
        {
            processedItems.Add( item ); // Should never be called
            await Task.Yield();
        } );

        // Assert
        Assert.IsEmpty( processedItems, "No items should be processed for an empty collection." );
    }

    [TestMethod]
    public async Task ParallelEachAsync_ShouldThrowArgumentNullException_ForNullSource()
    {
        // Act & Assert
        var exception = false;
        try
        {
            await ((IEnumerable<int>) null).ParallelEachAsync( async item => await Task.Yield() );
        }
        catch ( ArgumentNullException )
        {
            exception = true;
        }

        Assert.IsTrue( exception, "Expected ArgumentNullException was not thrown" );
    }

    [TestMethod]
    public async Task ParallelEachAsyncc_ShouldThrowArgumentNullException_ForNullDelegate()
    {
        // Act & Assert
        var exception = false;
        try
        {
            await _testData.ParallelEachAsync( null );
        }
        catch ( ArgumentNullException )
        {
            exception = true;
        }

        Assert.IsTrue( exception, "Expected ArgumentNullException was not thrown" );
    }

    [TestMethod]
    public async Task ParallelEachAsync_ShouldRespectCancellation()
    {
        // Arrange
        var processedItems = new ConcurrentBag<int>();
        var cts = new CancellationTokenSource();
        cts.CancelAfter( 50 ); // Cancel after 50ms

        // Act
        try
        {
            await _testData.ParallelEachAsync( async item =>
            {
                await Task.Delay( 10, cts.Token );
                processedItems.Add( item );
            }, cancellationToken: cts.Token );
        }
        catch ( OperationCanceledException )
        {
            // Expected
        }

        // Assert
        Assert.IsLessThan( _testData.Count, processedItems.Count, "Not all items should be processed after cancellation." );
    }

    [TestMethod]
    public async Task ParallelEachAsync_ShouldPropagateExceptions()
    {
        // Arrange
        var exceptionThrown = false;

        // Act
        try
        {
            await _testData.ParallelEachAsync( async item =>
            {
                if ( item == 50 )
                {
                    throw new InvalidOperationException( "Test exception" );
                }

                await Task.Yield();
            } );
        }
        catch ( InvalidOperationException ex )
        {
            exceptionThrown = true;
            Assert.AreEqual( "Test exception", ex.Message );
        }

        // Assert
        Assert.IsTrue( exceptionThrown, "The exception should be propagated." );
    }

    [TestMethod]
    [DataRow( 1 )]
    [DataRow( 3 )]
    public async Task ParallelEachAsync_ShouldLimitConcurrency( int maxDegreeOfParallelism )
    {
        var active = 0;
        var peak = 0;
        var gate = new object();
        var processedItems = new ConcurrentBag<int>();

        await _testData.ParallelEachAsync( async item =>
        {
            lock ( gate )
                peak = Math.Max( peak, ++active );

            await Task.Delay( 1 );
            processedItems.Add( item );

            lock ( gate )
                active--;
        }, maxDegreeOfParallelism );

        Assert.IsLessThanOrEqualTo( maxDegreeOfParallelism, peak );
        CollectionAssert.AreEquivalent( _testData, processedItems.ToList() );
    }

    [TestMethod]
    [DataRow( 0 )]
    [DataRow( 2 )]
    public async Task ParallelEachAsync_ShouldRunOnScheduler( int maxDegreeOfParallelism )
    {
        var scheduler = new ConcurrentExclusiveSchedulerPair().ConcurrentScheduler;
        var schedulers = new ConcurrentBag<TaskScheduler>();

        await _testData.ParallelEachAsync( item =>
        {
            schedulers.Add( TaskScheduler.Current );
            return Task.CompletedTask;
        }, scheduler, maxDegreeOfParallelism );

        Assert.HasCount( _testData.Count, schedulers );
        Assert.IsTrue( schedulers.All( x => x == scheduler ) );
    }

    [TestMethod]
    public async Task ParallelEachAsync_ShouldUseParallelOptions()
    {
        var scheduler = new ConcurrentExclusiveSchedulerPair().ConcurrentScheduler;

        ParallelOptions[] allOptions =
        [
            null,
            new ParallelOptions(),
            new ParallelOptions { MaxDegreeOfParallelism = 2 },
            new ParallelOptions { TaskScheduler = scheduler }
        ];

        foreach ( var options in allOptions )
        {
            var processedItems = new ConcurrentBag<int>();

            await _testData.ParallelEachAsync( item =>
            {
                processedItems.Add( item );
                return Task.CompletedTask;
            }, options );

            CollectionAssert.AreEquivalent( _testData, processedItems.ToList() );
        }
    }

    [TestMethod]
    public async Task ParallelEachAsync_ShouldThrow_WhenAlreadyCanceled()
    {
        var token = new CancellationToken( canceled: true );
        var scheduler = new ConcurrentExclusiveSchedulerPair().ConcurrentScheduler;
        var called = false;

        Task Run( int item )
        {
            called = true;
            return Task.CompletedTask;
        }

        await Assert.ThrowsExactlyAsync<OperationCanceledException>( () => _testData.ParallelEachAsync( Run, 2, token ) );
        await Assert.ThrowsExactlyAsync<OperationCanceledException>( () => _testData.ParallelEachAsync( Run, scheduler, 2, token ) );
        Assert.IsFalse( called );
    }

    [TestMethod]
    public async Task ParallelEachAsync_ShouldPropagateExceptions_FromScheduler()
    {
        var scheduler = new ConcurrentExclusiveSchedulerPair().ConcurrentScheduler;

        var exception = await Assert.ThrowsExactlyAsync<InvalidOperationException>( () =>
            _testData.ParallelEachAsync( _ => throw new InvalidOperationException( "Test exception" ), scheduler, 2 ) );

        Assert.AreEqual( "Test exception", exception.Message );
    }
}
