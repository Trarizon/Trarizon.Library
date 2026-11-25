using System.Runtime.InteropServices;

namespace Trarizon.Library;

#if NETSTANDARD

internal static partial class Polyfills
{
    extension(MemoryMarshal)
    {
#pragma warning disable CS8500

#if NETSTANDARD2_0

        public static Span<T> CreateSpan<T>(scoped ref T reference, int length)
        {
            fixed (T* ptr = &reference) unsafe
            {
                return new Span<T>(ptr, length);
            }
        }

        public static ReadOnlySpan<T> CreateReadOnlySpan<T>(scoped ref readonly T reference, int length)
        {
            fixed (T* ptr = &reference) unsafe
            {
                return new ReadOnlySpan<T>(ptr, length);
            }
        }

#endif

#pragma warning restore CS8500
    }
}

#endif
