using System.Runtime.CompilerServices;

namespace Trarizon.Library.Collections;

public static partial class TraCollection
{
    internal static class UnsafeAccess<T>
    {
        #region List

#if NET9_0_OR_GREATER
        [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_version")]
        public static safe extern ref int GetVersion(List<T> list);

        [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_items")]
        public static safe extern ref T[] GetItems(List<T> list);
#else
        public static ref T[] GetItems(List<T> list)
            => ref Unsafe.As<List<T>, StrongBox<T[]>>(ref list).Value!;
#endif

        #endregion

        #region Stack

#if NET9_0_OR_GREATER
        [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_array")]
        public static safe extern ref T[] GetUnderlyingArray(Stack<T> stack);
#else
        public static ref T[] GetUnderlyingArray(Stack<T> stack)
            => ref Unsafe.As<StackMarshalHelper>(stack)._array!;

        private class StackMarshalHelper
        {
#nullable disable
#pragma warning disable CS0649
            public T[] _array;
            public int _size;
            public int _version;
#pragma warning restore CS0649
#nullable restore
        }
#endif

        #endregion

        #region Queue
#if NET9_0_OR_GREATER
        [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_array")]
        public static safe extern ref T[] GetArray(Queue<T> queue);

        [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_head")]
        public static safe extern ref int GetHead(Queue<T> queue);
#else
        public static ref T[] GetArray(Queue<T> queue)
            => ref Unsafe.As<QueueMarshalHelper>(queue)._array;

        public static ref int GetHead(Queue<T> queue)
            => ref Unsafe.As<QueueMarshalHelper>(queue)._head;
#endif

        private class QueueMarshalHelper
        {
#nullable disable
#pragma warning disable CS0649
            public T[] _array;
            public int _head;
            public int _tail;
            public int _size;
            public int _version;
#pragma warning restore CS0649
#nullable enable
        }

        #endregion
    }
}
