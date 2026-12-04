using System.Diagnostics;

namespace Trarizon.Library.Collections.Helpers;

internal static class ArrayLoopHelper
{
    public static Span<T> GetSpans<T>(T[] array, int start, int count, out Span<T> second)
    {
        Debug.Assert(start < array.Length);
        Debug.Assert(count >= 0 && count <= array.Length);

        var end = start + count;
        if (end <= array.Length)
        {
            second = [];
            return array.AsSpan(start, count);
        }

        var first = array.AsSpan(start, array.Length - start);
        second = array.AsSpan(0, end - array.Length);
        return first;

    }
}