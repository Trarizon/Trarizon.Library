using System.Diagnostics;
using Trarizon.Library.Collections.Buffers;
using Trarizon.Library.Collections.Helpers;

namespace Trarizon.Library.Collections.Core;

internal struct DequeCore<T, TAllocator, TGrowStrategy>
    where TGrowStrategy : struct, IGrowStrategy
    where TAllocator : IArrayAllocator<T>
{
    private readonly TAllocator _allocator;
    private T[] _array;
    private int _count;
    private int _head;
    private int _tail;

    public DequeCore(TAllocator allocator)
    {
        _allocator = allocator;
        _array = _allocator.Allocate(0);
    }

    public DequeCore(TAllocator allocator, int minInitialCapacity)
    {
        _allocator = allocator;
        _array = _allocator.Allocate(minInitialCapacity);
    }

    public void EnqueueFirst(T item)
    {
        if (_count == _array.Length)
        {
            GrowAndCopy(_count + 1, 1);
            _head = 0;
            _tail = Inc(_count);
        }
        else
        {
            _head = Dec(_head);
        }
        _array[_head] = item;
        _count++;
    }

    public void EnqueueLast(T item)
    {
        if (_count == _array.Length)
        {
            GrowAndCopy(_count + 1, 0);
            _head = 0;
            _tail = _count;
        }
        _array[_tail] = item;
        _tail = Inc(_tail);
        _count++;
    }

    public void EnqueueRangeFirst(ReadOnlySpan<T> span)
    {
        if (span.IsEmpty)
            return;

        var count = span.Length;
        var newCount = _count + count;
        if (newCount > _array.Length)
        {
            GrowAndCopy(newCount, count);
            _head = 0;
            _tail = Wrap(newCount);
            span.CopyTo(_array);
        }
        // |-  <==--|
        else if (_head >= count)
        {
            _head -= count;
            span.CopyTo(_array.AsSpan(_head, count));
        }
        // |=--  <=|
        else
        {
            var oldHead = _head;
            _head = _head - count + _array.Length;
            var separator = _array.Length - _head;
            span[..separator].CopyTo(_array.AsSpan(_head, separator));
            span.Slice(separator, oldHead).CopyTo(_array.AsSpan(0, oldHead));
        }
        _count = newCount;
    }

    public void EnqueueRangeFirst(IEnumerable<T> collection)
    {
        if (collection is ICollection<T> col)
        {
            EnqueueCollectionRangeFirst(col);
        }

        var buffer = new ListCore<T, DefaultPoolArrayAllocator<T>, DoubleLength>(default);
        foreach (var item in collection)
        {
            buffer.Add(item);
        }
        for (int i = buffer.Count - 1; i >= 0; i--)
        {
            EnqueueFirst(buffer[i]);
        }
        buffer.Dispose();
    }

    private void EnqueueCollectionRangeFirst(ICollection<T> collection)
    {
        var count = collection.Count;
        if (count <= 0)
            return;

        var newCount = _count + count;
        if (newCount > _array.Length)
        {
            GrowAndCopy(newCount, count);
            _head = 0;
            _tail = Wrap(newCount);
            collection.CopyTo(_array, 0);
        }
        else if (_head >= count)
        {
            _head -= count;
            collection.CopyTo(_array, _head);
        }
        else
        {
            var oldHead = _head;
            _head = _head - count + _array.Length;
            var separator = _array.Length - _head;
            if (collection.TryGetSpan(out var span))
            {
                span[..separator].CopyTo(_array.AsSpan(_head, separator));
                span.Slice(separator, oldHead).CopyTo(_array.AsSpan(0, oldHead));
            }
            else
            {
                using var enumerator = collection.GetEnumerator();
                for (int i = _head; i < _array.Length; i++)
                {
                    var hasNext = enumerator.MoveNext();
                    Debug.Assert(hasNext);
                    _array[i] = enumerator.Current;
                }
                for (int i = 0; i < oldHead; i++)
                {
                    var hasNext = enumerator.MoveNext();
                    Debug.Assert(hasNext);
                    _array[i] = enumerator.Current;
                }
            }
        }
        _count = newCount;
    }

    private void GrowAndCopy(int expectedCapacity, int copyToIndex)
    {
        Debug.Assert(expectedCapacity > _array.Length);
        var scope = ArrayGrowHelper.GrowNonMove(ref _array, expectedCapacity);
        var span = ArrayLoopHelper.GetSpans(_array, _head, _count, out var second);
        span.CopyTo(_array.AsSpan(copyToIndex, span.Length));
        second.CopyTo(_array.AsSpan(copyToIndex + span.Length, second.Length));
        scope.Dispose();
    }

    [DebuggerStepThrough]
    private readonly int Inc(int index)
    {
        var res = index + 1;
        if (res >= _array.Length)
            return res - _array.Length;
        else
            return res;
    }

    [DebuggerStepThrough]
    private readonly int Dec(int index)
    {
        return index == 0 ? _array.Length - 1 : index - 1;
    }

    [DebuggerStepThrough]
    private readonly int Wrap(int index)
    {
        return index >= _array.Length ? index - _array.Length : index;
    }
}
