using System.Diagnostics;
using Trarizon.Library.Collections.Buffers;
using Trarizon.Library.Collections.Helpers;

namespace Trarizon.Library.Collections.Core;

internal struct ListCore<T, TAllocator, TGrowStrategy>
    where TGrowStrategy : struct, IGrowStrategy
    where TAllocator : IArrayAllocator<T>
{
    private readonly TAllocator _allocator;
    private T[] _array;
    private int _count;

    public ListCore(TAllocator allocator)
    {
        _allocator = allocator;
        _array = _allocator.Allocate(0);
    }

    public ListCore(TAllocator allocator, int minInitialCapacity)
    {
        _allocator = allocator;
        _array = _allocator.Allocate(minInitialCapacity);
    }

    public readonly int Count => _count;

    public readonly int Capacity => _array.Length;

    public readonly T this[int index]
    {
        get
        {
            Throws.ThrowIfAsIndexGreaterThanOrEqual(index, _count);
            return _array[index];
        }
        set
        {
            Throws.ThrowIfAsIndexGreaterThanOrEqual(index, _count);
            _array[index] = value;
        }
    }

    public readonly Span<T> AsSpan() => _array.AsSpan(0, _count);

    public readonly ReadOnlySpan<T> AsSpan(int start, int length)
    {
        Throws.ThrowIfGreaterThan(start + length, _count);
        return _array.AsSpan(start, length);
    }

    public void Add(T item)
    {
        Debug.Assert(_count <= _array.Length);
        if (_count == _array.Length)
        {
            ArrayGrowHelper.Grow<T, TAllocator, TGrowStrategy>(_allocator, ref _array, _count + 1, _count);
        }
        _array[_count++] = item;
    }

    public void AddRange(IEnumerable<T> items)
    {
        if (items is ICollection<T> collection)
        {
            int count = collection.Count;
            if (count <= 0)
                return;

            var newCount = _count + count;
            if (newCount > _array.Length)
            {
                ArrayGrowHelper.Grow<T, TAllocator, TGrowStrategy>(_allocator, ref _array, newCount, _count);
            }
            collection.CopyTo(_array, _count);
            _count = newCount;
            return;
        }

        foreach (var item in items)
        {
            Add(item);
        }
    }

    public void AddRange(ReadOnlySpan<T> items)
    {
        if (items.IsEmpty)
            return;

        var newCount = _count + items.Length;
        if (newCount > _array.Length)
        {
            ArrayGrowHelper.Grow<T, TAllocator, TGrowStrategy>(_allocator, ref _array, newCount, _count);
        }
        items.CopyTo(_array.AsSpan(_count, items.Length));
        _count = newCount;
        return;
    }

    public void Insert(int index, T item)
    {
        Throws.ThrowIfAsIndexGreaterThanOrEqual(index, _count);

        EnsureArrayForInsertion(index, 1);
        _array[index] = item;
        _count++;
    }

    public void InsertRange(int index, IEnumerable<T> items)
    {
        Throws.ThrowIfAsIndexGreaterThanOrEqual(index, _count);

        if (items.TryGetNonEnumeratedCount(out var count))
        {
            if (count <= 0)
                return;
            EnsureArrayForInsertion(index, count);
            if (items is ICollection<T> collection)
            {
                collection.CopyTo(_array, index);
            }
            else
            {
                foreach (var item in items)
                {
                    _array[index++] = item;
                }
            }
            _count += count;
            return;
        }

        foreach (var item in items)
        {
            Insert(index++, item);
        }
    }

    public void InsertRange(int index, ReadOnlySpan<T> items)
    {
        Throws.ThrowIfAsIndexGreaterThanOrEqual(index, _count);

        if (items.IsEmpty)
            return;
        EnsureArrayForInsertion(index, items.Length);
        items.CopyTo(_array.AsSpan(index, items.Length));
        _count += items.Length;
        return;
    }

    private void EnsureArrayForInsertion(int index, int insertCount)
    {
        var newCount = _count + insertCount;
        if (newCount > _array.Length)
        {
            ArrayGrowHelper.GrowForInsertion<T, TAllocator, TGrowStrategy>(_allocator, ref _array, newCount, _count, index, insertCount);
        }
        else
        {
            ArrayGrowHelper.ShiftRightForInsert(_array, _count, index, insertCount);
        }
    }

    public void RemoveAt(int index)
    {
        Throws.ThrowIfAsIndexGreaterThanOrEqual(index, _count);

        ArrayGrowHelper.ShiftLeft(_array.AsSpan(0, _count), index, 1);
        _count--;
    }

    public void RemoveRange(int index, int count)
    {
        ArrayGrowHelper.ShiftLeft(_array.AsSpan(0, _count), index, count);
        _count -= count;
    }

    public int RemoveAll(Func<T, bool> predicate)
    {
        int newSize = 0;
        while (newSize < _count && !predicate(_array[newSize]))
            newSize++;
        if (newSize >= _count) // No matched item
            return 0;

        int ptr = newSize + 1;
        while (true)
        {
            while (ptr < _count && !predicate(_array[ptr]))
                ptr++;

            if (ptr < _count)
                _array[newSize++] = _array[ptr++];
            else
                break;
        }

        var freed = _count - newSize;
        ArrayGrowHelper.FreeIfReferenceOrContainsReferences(_array, newSize, freed);
        _count = newSize;
        return freed;
    }

    public void Clear()
    {
        ArrayGrowHelper.FreeIfReferenceOrContainsReferences(_array, 0, _count);
        _count = 0;
    }

    public void EnsureCapacity(int capacity)
    {
        if (capacity > _array.Length)
        {
            ArrayGrowHelper.Grow<T, TAllocator, TGrowStrategy>(_allocator, ref _array, capacity, _count);
        }
    }

    public void Dispose()
    {
        if (_array.Length > 0)
        {
            _allocator.Release(_array);
        }
        _array = [];
    }

    public readonly Enumerator GetEnumerator() => new(this);

    public struct Enumerator
    {
        private readonly ListCore<T, TAllocator, TGrowStrategy> _list;
        private int _index;
        private T _current;

        internal Enumerator(ListCore<T, TAllocator, TGrowStrategy> list)
        {
            _list = list;
            _index = 0;
            _current = default!;
        }

        public readonly T Current => _current;

        public bool MoveNext()
        {
            if (_index < 0)
                return false;

            if (_index < _list._count)
            {
                _current = _list._array[_index];
                _index++;
                return true;
            }
            else
            {
                _index = -1;
                _current = default!;
                return false;
            }
        }

        public void Reset()
        {
            _index = 0;
        }
    }
}
