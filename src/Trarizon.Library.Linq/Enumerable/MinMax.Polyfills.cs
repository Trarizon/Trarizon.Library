namespace Trarizon.Library.Linq;

partial class TraEnumerable
{
#if NETSTANDARD

    public static T Min<T>(this IEnumerable<T> source, IComparer<T> comparer)
    {
        var runner = new MinRunner<T, T, SelfTf<T>, CmpOrder<T>>(default, new(comparer));
        var success = TryMinMaxImpl(source, ref runner);
        if (!success)
            Throws.CollectionIsEmpty();
        return runner.Value;
    }

    public static T Max<T>(this IEnumerable<T> source, IComparer<T> comparer)
    {
        var runner = new MinRunner<T, T, SelfTf<T>, RCmpOrder<T>>(default, new(comparer));
        var success = TryMinMaxImpl(source, ref runner);
        if (!success)
            Throws.CollectionIsEmpty();
        return runner.Value;
    }

#endif
}
