using System.Buffers;
using System.Runtime.CompilerServices;

namespace Trarizon.Library.Collections.Buffers;

public interface IArrayAllocator<T>
{
    T[] Allocate(int minLength);
    void Release(T[] array);
}

public readonly struct ArrayDeallocateScope<T, TAllocator> : IDisposable where TAllocator : IArrayAllocator<T>
{
    private readonly TAllocator _allocator;
    private readonly T[]? _array;

    public T[] Array => _array!;

    internal ArrayDeallocateScope(TAllocator allocator, T[] array)
    {
        _allocator = allocator;
        _array = array;
    }

    public void Dispose()
    {
        _allocator?.Release(Array);
    }
}


internal readonly struct DefaultArrayAllocator<T> : IArrayAllocator<T>
{
    public T[] Allocate(int minLength) => minLength == 0 ? [] : new T[minLength];
    public void Release(T[] array) { }
}

internal readonly struct DefaultPoolArrayAllocator<T> : IArrayAllocator<T>
{
    public T[] Allocate(int minLength) => ArrayPool<T>.Shared.Rent(minLength);
    public void Release(T[] array) => ArrayPool<T>.Shared.Return(array, RuntimeHelpers.IsReferenceOrContainsReferences<T>());
}

public readonly struct PooledArrayAllocator<T>(ArrayPool<T> pool, bool clearArrayWhenRelease) : IArrayAllocator<T>
{
    public T[] Allocate(int minLength) => pool.Rent(minLength);
    public void Release(T[] array) => pool.Return(array, clearArrayWhenRelease);
}

public static class IArrayAllocatorExt
{
    public static ArrayDeallocateScope<T, IArrayAllocator<T>> Allocate<T>(this IArrayAllocator<T> allocator, int minLength, out T[] array)
    {
        array = allocator.Allocate(minLength);
        return new ArrayDeallocateScope<T, IArrayAllocator<T>>(allocator, array);
    }

    public static ArrayDeallocateScope<T, PooledArrayAllocator<T>> Rent<T>(this ArrayPool<T> pool, int minLength, out T[] array, bool clearArrayWhenRelease = false)
    {
        array = pool.Rent(minLength);
        return new ArrayDeallocateScope<T, PooledArrayAllocator<T>>(new PooledArrayAllocator<T>(pool, clearArrayWhenRelease), array);
    }

    public static ArrayDeallocateScope<T, PooledArrayAllocator<T>> RentAsSpan<T>(this ArrayPool<T> pool, int length, out Span<T> span, bool clearArrayWhenRelease = false)
    {
        var array = pool.Rent(length);
        span = array.AsSpan(0, length);
        return new ArrayDeallocateScope<T, PooledArrayAllocator<T>>(new PooledArrayAllocator<T>(pool, clearArrayWhenRelease), array);
    }
}
