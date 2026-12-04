using System.Diagnostics;
using System.Runtime.CompilerServices;
using Trarizon.Library.Collections.Buffers;
using Trarizon.Library.Collections.Core;

namespace Trarizon.Library.Collections.Helpers;

internal static partial class ArrayGrowHelper
{
    #region FreeIfReferenceOrContainsReferences

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void FreeIfReferenceOrContainsReferences<T>(T[] array, int index)
    {
        if (RuntimeHelpers.IsReferenceOrContainsReferences<T>())
            array[index] = default!;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void FreeIfReferenceOrContainsReferences<T>(T[] array, int index, int length)
    {
        if (RuntimeHelpers.IsReferenceOrContainsReferences<T>())
            Array.Clear(array, index, length);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void FreeIfReferenceOrContainsReferences<T>(Span<T> span)
    {
        if (RuntimeHelpers.IsReferenceOrContainsReferences<T>())
            span.Clear();
    }

    #endregion

    #region ShiftLeft/Right

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void ShiftLeftForRemoveAndFree<T>(T[] array, int originalTruncationLength, int removeStart, int removeCount)
    {
        var copyStart = removeStart + removeCount;
        var length = originalTruncationLength - copyStart;
        array.AsSpan(copyStart, length).CopyTo(array.AsSpan(removeStart, length));
        FreeIfReferenceOrContainsReferences(array.AsSpan(removeStart + length, removeCount));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void ShiftLeftForRemoveNonFree<T>(T[] array, int originalTruncationLength, int removeStart, int removeCount)
    {
        var copyStart = removeStart + removeCount;
        var length = originalTruncationLength - copyStart;
        array.AsSpan(copyStart, length).CopyTo(array.AsSpan(removeStart, length));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void ShiftRightForInsert<T>(T[] array, int originalTruncationLength, int insertStartIndex, int insertLength)
    {
        Debug.Assert(array.Length >= originalTruncationLength + insertLength);
        Debug.Assert(insertStartIndex <= originalTruncationLength);

        var length = originalTruncationLength - insertStartIndex;
        array.AsSpan(insertStartIndex, length).CopyTo(array.AsSpan(insertStartIndex + insertLength, length));
    }

    /// <summary>
    /// Move span[nonMoveLength + shiftLength..] to span[nonMoveLength..]
    /// </summary>
    public static void ShiftLeft<T>(Span<T> span, int nonMoveLength, int shiftLength)
    {
        Debug.Assert(nonMoveLength + shiftLength <= span.Length);
        var copy = span[(nonMoveLength + shiftLength)..];
        copy.CopyTo(span.Slice(nonMoveLength, copy.Length));

        FreeIfReferenceOrContainsReferences(span[^shiftLength..]);
    }

    #endregion

    public static void Grow<T, TAllocator, TGrowStrategy>(TAllocator allocator, ref T[] array, int expectedLength, int copyLength)
        where TAllocator : IArrayAllocator<T>
        where TGrowStrategy : struct, IGrowStrategy
    {
        Debug.Assert(expectedLength > array.Length);
        Debug.Assert(copyLength <= array.Length);

        var original = array;
        array = allocator.Allocate(GrowStrategy<TGrowStrategy>.Expand(array.Length, expectedLength, Array.MaxLength));
        original.AsSpan(..copyLength).CopyTo(array);
        allocator.Release(original);
    }

    public static void GrowForInsertion<T, TAllocator, TGrowStrategy>(TAllocator allocator, ref T[] array, int expectedLength, int copyCount, int insertIndex, int insertCount)
        where TAllocator : IArrayAllocator<T>
        where TGrowStrategy : struct, IGrowStrategy
    {
        Debug.Assert(expectedLength > array.Length);
        Debug.Assert(insertIndex <= array.Length);
        Debug.Assert(insertIndex >= 0);
        Debug.Assert(insertCount >= 0);

        var original = array;
        array = allocator.Allocate(GrowStrategy<TGrowStrategy>.Expand(array.Length, expectedLength, Array.MaxLength));
        if (insertIndex > 0)
        {
            original.AsSpan(..insertIndex).CopyTo(array.AsSpan(0, insertIndex));
        }
        if (insertIndex < copyCount)
        {
            var count = copyCount - insertIndex;
            original.AsSpan(insertIndex, count).CopyTo(array.AsSpan(insertIndex + insertCount, count));
        }
        allocator.Release(original);
    }

    public static ArrayDeallocateScope<T, TAllocator> GrowNonMove<T, TAllocator, TGrowStrategy>(TAllocator allocator, ref T[] array, int expectedLength, int maxLength)
        where TAllocator : IArrayAllocator<T>
        where TGrowStrategy : struct, IGrowStrategy
    {
        Debug.Assert(expectedLength > array.Length);
        array = allocator.Allocate(GrowStrategy<TGrowStrategy>.Expand(array.Length, expectedLength, maxLength));
        return new ArrayDeallocateScope<T, TAllocator>(allocator, array);
    }

    public static void Grow<T>(ref T[] array, int expectedLength, int copyLength)
        => Grow<T, DefaultArrayAllocator<T>, DoubleLength>(default, ref array, expectedLength, copyLength);

    public static ArrayDeallocateScope<T, DefaultArrayAllocator<T>> GrowNonMove<T>(ref T[] array, int expectedLength)
        => GrowNonMove<T, DefaultArrayAllocator<T>, DoubleLength>(default, ref array, expectedLength, Array.MaxLength);

    public static ArrayDeallocateScope<T, DefaultArrayAllocator<T>> GrowNonMove<T>(ref T[] array, int expectedLength, int maxLength)
        => GrowNonMove<T, DefaultArrayAllocator<T>, DoubleLength>(default, ref array, expectedLength, maxLength);

    public static void GrowForInsertion<T>(ref T[] array, int expectedLength, int copyCount, int insertIndex, int insertCount)
        => GrowForInsertion<T, DefaultArrayAllocator<T>, DoubleLength>(default, ref array, expectedLength, copyCount, insertIndex, insertCount);
}
