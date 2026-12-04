using Trarizon.Library.Collections.AllocOpt;
using Trarizon.Library.Collections.Generic;

namespace Trarizon.Library.Collections;

public static class CollectionBuilders
{
    public static RentedList<T> CreateRentedList<T>(ReadOnlySpan<T> values)
    {
        var list = new RentedList<T>(values.Length);
        list.AddRange(values);
        return list;
    }

    public static RentedList<T> CreateRentedList<T>(int capacity, ReadOnlySpan<T> values)
    {
        var list = new RentedList<T>(capacity);
        list.AddRange(values);
        return list;
    }

    public static Deque<T> CreateDeque<T>(ReadOnlySpan<T> values)
    {
        var queue = new Deque<T>();
        queue.EnsureCapacity(values.Length);
        queue.EnqueueRangeLast(values);
        return queue;
    }

    public static Deque<T> CreateDeque<T>(int capacity, ReadOnlySpan<T> values)
    {
        var queue = new Deque<T>(capacity);
        queue.EnsureCapacity(values.Length);
        queue.EnqueueRangeLast(values);
        return queue;
    }
}
