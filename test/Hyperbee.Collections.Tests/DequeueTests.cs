using System.Numerics;

namespace Hyperbee.Collections.Tests;

[TestClass]
public class DequeueTests
{
    private const char Separator = ',';

    [TestMethod]
    public void Constructor_should_create_empty_queue()
    {
        var deque = new Deque<int>();
        Assert.IsTrue( deque.IsEmpty );
    }

    [TestMethod]
    [DataRow( "aa,bb,cc,dd", "aa,bb,cc,dd" )]
    public void Constructor_should_initialize_with_collection( string input, string output )
    {
        var expected = output.Split( Separator );
        var collection = input.Split( Separator );

        var deque = new Deque<string>( collection );
        var result = deque.ToArray();

        CollectionAssert.AreEqual( expected, result );
    }

    [TestMethod]
    public void Constructor_should_set_capacity()
    {
        var deque = new Deque<int>();
        Assert.AreEqual( 16, deque.Capacity );

        deque = new Deque<int>( 8 );
        Assert.AreEqual( 8, deque.Capacity );

        var collection = new[] { 0, 1, 2, 3, 4, 5 };
        deque = new Deque<int>( collection );
        Assert.AreEqual( (int) BitOperations.RoundUpToPowerOf2( (uint) collection.Length ), deque.Capacity );
    }

    [TestMethod]
    [DataRow( "aa,bb,cc,dd", "xx", 1, "aa,xx,bb,cc,dd" )] // test InsertRange first half insert
    [DataRow( "aa,bb,cc,dd", "xx,yy", 1, "aa,xx,yy,bb,cc,dd" )]

    [DataRow( "aa,bb,cc,dd", "xx", 2, "aa,bb,xx,cc,dd" )] // test InsertRange second half insert
    [DataRow( "aa,bb,cc,dd", "xx,yy", 2, "aa,bb,xx,yy,cc,dd" )]
    public void Should_insert_range( string input, string insert, int index, string output )
    {
        var expected = output.Split( Separator );
        var values = insert.Split( Separator );
        var collection = input.Split( Separator );

        var deque = new Deque<string>( collection );
        deque.InsertRange( index, values );
        var result = deque.ToArray();

        CollectionAssert.AreEqual( expected, result );
    }

    [TestMethod]
    [DataRow( "aa,bb,cc,dd", "xx,yy,zz", 1, 0, -1, "aa,xx,yy,zz,bb,cc,dd" )]
    [DataRow( "aa,bb,cc,dd", "xx,yy,zz", 1, 0, 0, "aa,bb,cc,dd" )]
    [DataRow( "aa,bb,cc,dd", "xx,yy,zz", 1, 1, -1, "aa,yy,zz,bb,cc,dd" )]
    [DataRow( "aa,bb,cc,dd", "xx,yy,zz", 1, 1, 1, "aa,yy,bb,cc,dd" )]
    [DataRow( "aa,bb,cc,dd", "xx,yy,zz", 1, 1, 99, "aa,yy,zz,bb,cc,dd" )]
    public void Should_insert_range_scoped( string input, string insert, int index, int fromIndex, int count, string output )
    {
        var expected = output.Split( Separator );
        var values = insert.Split( Separator );
        var collection = input.Split( Separator );

        if ( count < 0 )
            count = values.Length;

        var deque = new Deque<string>( collection );
        deque.InsertRange( index, values, fromIndex, count );
        var result = deque.ToArray();

        CollectionAssert.AreEqual( expected, result );
    }

    [TestMethod]
    [DataRow( "aa,bb,cc,dd,ee", "xx", false )]
    [DataRow( "aa,bb,cc,dd,ee", "ee", true )]
    public void Contains_should_return_correct_result( string input, string value, bool expected )
    {
        var collection = input.Split( Separator );
        var deque = new Deque<string>( collection );
        var result = deque.Contains( value );

        Assert.AreEqual( expected, result );
    }

    [TestMethod]
    public void Should_add_single_value()
    {
        const int expected = 1;

        // ReSharper disable once UseObjectOrCollectionInitializer
        var deque = new Deque<int>
        {
            expected
        };

        var result = deque[0];

        Assert.IsTrue( deque.Contains( expected ) );
        Assert.AreEqual( expected, result );
    }

    [TestMethod]
    public void Should_add_last()
    {
        const int first = 1;
        const int expected = 2;

        var deque = new Deque<int>
        {
            first
        };

        deque.AddLast( expected );

        Assert.AreEqual( 2, deque.Count );
        Assert.IsTrue( deque.Contains( expected ) );

        var result = deque[1];
        Assert.AreEqual( expected, result );
    }

    [TestMethod]
    public void Should_add_front()
    {
        const int first = 1;
        const int expected = -1;

        var deque = new Deque<int>
        {
            first
        };

        deque.AddFirst( expected );

        Assert.AreEqual( 2, deque.Count );
        Assert.IsTrue( deque.Contains( expected ) );

        var result = deque[0];
        Assert.AreEqual( expected, result );
    }

    [TestMethod]
    public void Should_add_range_last()
    {
        // arrange
        var deque = new Deque<int>();

        var initRange = new[] { 3, 4, 5, 6 };
        deque.AddRange( initRange );

        CollectionAssert.AreEqual( initRange, deque.ToArray() );

        // act
        var offset = deque.Count;
        var range = new[] { 7, 8, 9, 10 };
        deque.AddRangeLast( range );

        foreach ( var item in range )
        {
            Assert.AreEqual( item, deque[offset] );
            offset++;
        }
    }

    [TestMethod]
    public void Should_add_range_first()
    {
        var deque = new Deque<int>();
        var range = new[] { 3, 4, 5, 6 };
        deque.AddRangeFirst( range );

        CollectionAssert.AreEqual( range, deque.ToArray() );
    }

    [TestMethod]
    public void Should_remove_items()
    {
        var collection = new[] { 0, 1, 2, 3 };
        var deque = new Deque<int>( collection );

        Assert.IsTrue( deque.Contains( 0 ) );
        Assert.IsTrue( deque.Remove( 0 ) );
        Assert.IsFalse( deque.Contains( 0 ) );
        Assert.AreEqual( 1, deque.RemoveFirst() );
        Assert.AreEqual( 3, deque.RemoveLast() );

        deque.Clear();
        deque.AddRange( collection );
        Assert.IsTrue( deque.Contains( 2 ) );

        deque.RemoveAt( 2 );
        Assert.IsFalse( deque.Contains( 2 ) );
    }

    [TestMethod]
    public void Should_remove_range()
    {
        var collection = new[] { 0, 1, 2, 3 };
        var deque = new Deque<int>( collection );

        foreach ( var item in collection )
        {
            Assert.IsTrue( deque.Contains( item ) );
        }

        deque.RemoveRange( 1, 2 );

        Assert.IsTrue( deque.Contains( 0 ) );
        Assert.IsFalse( deque.Contains( 1 ) );
        Assert.IsFalse( deque.Contains( 2 ) );
        Assert.IsTrue( deque.Contains( 3 ) );
    }

    [TestMethod]
    public void Should_get_and_set()
    {
        var items = new[] { 0, 1, 2, 3 };
        var deque = new Deque<int>( items );

        for ( var i = 0; i < deque.Count - 1; i++ )
        {
            var item = deque[i];
            item++;
            Assert.AreEqual( item, deque[i + 1] );

            deque[i] = item;
            Assert.AreEqual( item, deque[i] );
        }
    }

    [TestMethod]
    public void Should_clear()
    {
        var bulkAddCount = 100;
        var deque = new Deque<int>();
        for ( var i = bulkAddCount - 1; i >= 0; i-- )
        {
            deque.AddFirst( i );
        }

        deque.Clear();
        Assert.AreEqual( 0, deque.Count );
    }

    [TestMethod]
    public void Should_match_list_when_buffer_wraps()
    {
        // Compare against List<T> through random operations. A small starting
        // capacity makes the contents wrap around the buffer and grow often.

        for ( var seed = 0; seed < 50; seed++ )
        {
            var random = new Random( seed );
            var expected = new List<int>();
            var deque = new Deque<int>( 2 );

            for ( var step = 0; step < 200; step++ )
            {
                switch ( random.Next( 6 ) )
                {
                    case 0:
                        expected.Insert( 0, step );
                        deque.AddFirst( step );
                        break;
                    case 1:
                        expected.Add( step );
                        deque.AddLast( step );
                        break;
                    case 2 when expected.Count > 0:
                        Assert.AreEqual( expected[0], deque.RemoveFirst() );
                        expected.RemoveAt( 0 );
                        break;
                    case 3 when expected.Count > 0:
                        Assert.AreEqual( expected[^1], deque.RemoveLast() );
                        expected.RemoveAt( expected.Count - 1 );
                        break;
                    case 4:
                        var items = Enumerable.Range( step * 1000, random.Next( 1, 5 ) ).ToArray();
                        var index = random.Next( expected.Count + 1 );
                        expected.InsertRange( index, items );
                        deque.InsertRange( index, items );
                        break;
                    case 5:
                        var at = random.Next( expected.Count + 1 );
                        expected.Insert( at, step );
                        deque.Insert( at, step );
                        break;
                }

                Assert.HasCount( expected.Count, deque );
                CollectionAssert.AreEqual( expected, deque.Select( x => x ).ToList(), $"seed {seed}, step {step}" );

                for ( var i = 0; i < expected.Count; i++ )
                    Assert.AreEqual( expected[i], deque[i] );
            }
        }
    }

    [TestMethod]
    [DataRow( 0, 3, "3,4,5,6,7" )] // from the start
    [DataRow( 5, 3, "0,1,2,3,4" )] // from the end
    [DataRow( 4, 2, "0,1,2,3,6,7" )] // from the second half
    [DataRow( 0, 8, "" )]
    public void Should_remove_range_when_buffer_wraps( int index, int count, string output )
    {
        var deque = new Deque<int>( 8 );
        deque.AddRangeLast( [3, 4, 5, 6, 7] );
        deque.AddRangeFirst( [0, 1, 2] );

        deque.RemoveRange( index, count );

        Assert.AreEqual( output, string.Join( ",", deque.Select( x => x ) ) );
    }

    [TestMethod]
    public void Should_change_capacity()
    {
        var deque = new Deque<int>( 4 );
        deque.AddRangeLast( [1, 2] );
        deque.AddFirst( 0 );

        deque.Capacity = 20;

        Assert.AreEqual( 32, deque.Capacity );
        CollectionAssert.AreEqual( new[] { 0, 1, 2 }, deque.ToArray() );

        Assert.ThrowsExactly<InvalidOperationException>( () => deque.Capacity = 2 );
        Assert.ThrowsExactly<ArgumentOutOfRangeException>( () => deque.Capacity = -1 );
        Assert.ThrowsExactly<ArgumentOutOfRangeException>( () => new Deque<int>( -1 ) );
    }

    [TestMethod]
    public void Should_clear_when_buffer_wraps()
    {
        var deque = new Deque<int>( 4 );
        deque.AddLast( 1 );
        deque.AddFirst( 0 );

        deque.Clear();
        deque.AddLast( 5 );

        Assert.AreEqual( 5, deque[0] );
        Assert.HasCount( 1, deque );
    }

    [TestMethod]
    public void Should_throw_when_empty()
    {
        var deque = new Deque<int>();

        Assert.ThrowsExactly<InvalidOperationException>( () => deque.RemoveFirst() );
        Assert.ThrowsExactly<InvalidOperationException>( () => deque.RemoveLast() );
        Assert.ThrowsExactly<InvalidOperationException>( () => deque.RemoveRange( 0, 1 ) );
    }

    [TestMethod]
    public void Should_validate_indexes_and_arguments()
    {
        var deque = new Deque<int>( [1, 2, 3] );

        Assert.ThrowsExactly<IndexOutOfRangeException>( () => deque[3] );
        Assert.ThrowsExactly<IndexOutOfRangeException>( () => deque[3] = 0 );
        Assert.ThrowsExactly<IndexOutOfRangeException>( () => deque.RemoveRange( 2, 2 ) );
        Assert.ThrowsExactly<IndexOutOfRangeException>( () => deque.InsertRange( 4, [1] ) );
        Assert.ThrowsExactly<ArgumentOutOfRangeException>( () => deque.InsertRange( 0, [1], 1, 1 ) );
        Assert.ThrowsExactly<ArgumentNullException>( () => deque.CopyTo( null, 0 ) );
        Assert.ThrowsExactly<ArgumentOutOfRangeException>( () => deque.CopyTo( new int[3], -1 ) );
        Assert.ThrowsExactly<ArgumentException>( () => deque.CopyTo( new int[3], 1 ) );
    }

    [TestMethod]
    public void Should_return_index_and_removal_result()
    {
        var deque = new Deque<string>( ["a", "b", "a"] );

        Assert.AreEqual( 0, deque.IndexOf( "a" ) );
        Assert.AreEqual( -1, deque.IndexOf( "z" ) );
        Assert.IsFalse( deque.Remove( "z" ) );
        Assert.IsFalse( deque.IsReadOnly );
    }
}
