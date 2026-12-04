using System.Collections;
using System.Collections.Immutable;
using System.Runtime.CompilerServices;

namespace Trarizon.Library.Roslyn.Pipeline;

public static partial class CollectionBuilders
{
    public static EquatableImmutableArray<T> CreateEquatableImmutableArray<T>(ReadOnlySpan<T> items)
        => new(items.ToImmutableArray());
}

[CollectionBuilder(typeof(CollectionBuilders), nameof(CollectionBuilders.CreateEquatableImmutableArray))]
public readonly struct EquatableImmutableArray<T>(ImmutableArray<T> array)
    : IEquatable<EquatableImmutableArray<T>>
    , IReadOnlyList<T>
    , IList<T>
{
    private readonly ImmutableArray<T> _array = array;

    public ImmutableArray<T> Array => _array.IsDefault ? ImmutableArray<T>.Empty : _array;

    public int Length => Array.Length;

    public T this[int index] => Array[index];

    public bool Equals(EquatableImmutableArray<T> other)
    {
        if (Array == other.Array)
            return true;

        if (Array.Length != other.Array.Length)
            return false;

        for (int i = 0; i < Array.Length; i++)
        {
            if (!EqualityComparer<T>.Default.Equals(Array[i], other.Array[i]))
                return false;
        }
        return true;
    }

    public override bool Equals(object obj) => obj is EquatableImmutableArray<T> other && Equals(other);

    public override int GetHashCode()
    {
        HashCode hc = new();
        for (int i = 0; i < Array.Length; i++)
        {
            hc.Add(Array[i]);
        }
        return hc.ToHashCode();
    }

    public static bool operator ==(EquatableImmutableArray<T> left, EquatableImmutableArray<T> right) => left.Equals(right);
    public static bool operator !=(EquatableImmutableArray<T> left, EquatableImmutableArray<T> right) => !(left == right);

    public static implicit operator EquatableImmutableArray<T>(ImmutableArray<T> array) => new(array);
    public static implicit operator ImmutableArray<T>(EquatableImmutableArray<T> array) => array.Array;

    public static ImmutableArray<T> AsImmutableArray(EquatableImmutableArray<T> array) => array.Array;

    public int IndexOf(T item) => _array.IndexOf(item);
    public bool Contains(T item) => _array.Contains(item);
    public void CopyTo(T[] array, int arrayIndex) => _array.CopyTo(array, arrayIndex);
    public ImmutableArray<T>.Enumerator GetEnumerator() => Array.GetEnumerator();
    
    int IReadOnlyCollection<T>.Count => Length;
    int ICollection<T>.Count => ((ICollection<T>)_array).Count;
    bool ICollection<T>.IsReadOnly => ((ICollection<T>)_array).IsReadOnly;
    T IList<T>.this[int index] { get => ((IList<T>)_array)[index]; set => ((IList<T>)_array)[index] = value; }
    
    IEnumerator<T> IEnumerable<T>.GetEnumerator() => ((IEnumerable<T>)Array).GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => ((IEnumerable)Array).GetEnumerator();
    void IList<T>.Insert(int index, T item) => ((IList<T>)_array).Insert(index, item);
    void IList<T>.RemoveAt(int index) => ((IList<T>)_array).RemoveAt(index);
    void ICollection<T>.Add(T item) => ((ICollection<T>)_array).Add(item);
    void ICollection<T>.Clear() => ((ICollection<T>)_array).Clear();
    bool ICollection<T>.Remove(T item) => ((ICollection<T>)_array).Remove(item);
}
