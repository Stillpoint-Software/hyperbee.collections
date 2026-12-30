using System.Collections;
using System.Collections.Concurrent;

namespace Hyperbee.Collections;

public interface IConcurrentSet<T> : ICollection<T>
{
    bool IsEmpty { get; }
    bool TryAdd( T item );
    bool TryRemove( T item );
}

public class ConcurrentSet<T> : IConcurrentSet<T>
{
    private readonly ConcurrentDictionary<T, int> _dictionary;

    public ConcurrentSet()
    {
        _dictionary = new ConcurrentDictionary<T, int>();
    }

    public ConcurrentSet( IEnumerable<T> collection )
    {
        if ( collection == null )
            throw new ArgumentNullException( nameof( collection ) );

        _dictionary = new ConcurrentDictionary<T, int>( ToKeyValuePairs( collection ) );
    }

    public ConcurrentSet( IEqualityComparer<T> comparer )
    {
        if ( comparer == null )
            throw new ArgumentNullException( nameof( comparer ) );

        _dictionary = new ConcurrentDictionary<T, int>( comparer );
    }

    public ConcurrentSet( IEnumerable<T> collection, IEqualityComparer<T> comparer )
    {
        if ( collection == null )
            throw new ArgumentNullException( nameof( collection ) );

        if ( comparer == null )
            throw new ArgumentNullException( nameof( comparer ) );

        _dictionary = new ConcurrentDictionary<T, int>( ToKeyValuePairs( collection, comparer ), comparer );
    }

    private static IEnumerable<KeyValuePair<T, int>> ToKeyValuePairs( IEnumerable<T> collection, IEqualityComparer<T> comparer = null )
        => collection.Distinct( comparer ).Select( key => new KeyValuePair<T, int>( key, KeyHash( key ) ) );

    private static int KeyHash( T item ) => item?.GetHashCode() ?? 0;

    public void Add( T item ) => _dictionary.AddOrUpdate( item, KeyHash( item ), ( k, _ ) => KeyHash( k ) );

    public void Clear() => _dictionary.Clear();

    public bool Contains( T item ) => item != null && _dictionary.ContainsKey( item );

    public void CopyTo( T[] array, int arrayIndex )
    {
        if ( array == null )
            throw new ArgumentNullException( nameof( array ) );

        if ( arrayIndex < 0 || arrayIndex > array.Length )
            throw new ArgumentOutOfRangeException( nameof( arrayIndex ) );

        var keys = _dictionary.Keys; // a snapshot, so the size check holds

        if ( array.Length - arrayIndex < keys.Count )
            throw new ArgumentException( "Insufficient space in the target array." );

        keys.CopyTo( array, arrayIndex );
    }

    public int Count => _dictionary.Count;

    public bool IsEmpty => _dictionary.IsEmpty;
    public bool IsReadOnly => false;

    public bool Remove( T item ) => _dictionary.Remove( item, out var _ );

    public bool TryAdd( T item ) => _dictionary.TryAdd( item, KeyHash( item ) );
    public bool TryRemove( T item ) => _dictionary.TryRemove( item, out _ );

    public IEnumerator<T> GetEnumerator() => _dictionary.Keys.GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
