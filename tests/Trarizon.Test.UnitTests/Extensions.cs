using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Trarizon.Test.UnitTests;

internal static class Extensions
{
    public static T Var<T>(this T source, out T result) => result = source;

    public static T Do<T>(this T source, Action<T> action)
    {
        action(source);
        return source;
    }

    public static IEnumerable<T> Enumerate<T>(this IEnumerable<T> source)
    {
        foreach (var item in source)
            yield return item;
    }

    extension(Assert)
    {
        public static void RefEqual<T>(in T expected, in T actual)
        {
            if (Unsafe.AreSame(in expected, in actual))
                return;
            unsafe
            {
                Assert.Fail($"Expected and actual are not the same reference. expected: {(nint)Unsafe.AsPointer(in expected)}, actual: {(nint)Unsafe.AsPointer(in actual)}");
            }
        }
    }
}
