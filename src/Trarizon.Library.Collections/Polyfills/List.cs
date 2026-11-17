using Trarizon.Library.Collections.Core;
using Trarizon.Library.Collections.Helpers;

namespace Trarizon.Library.Collections;

#if NETSTANDARD

internal static partial class Polyfills
{
    public static void EnsureCapacity<T>(this List<T> list, int expectedCapacity)
    {
        if (expectedCapacity <= list.Capacity)
            return;
        list.Capacity = default(DefaultListGrowStrategy).Expand(list.Capacity, expectedCapacity, Array.MaxLength);
    }
}

#endif
