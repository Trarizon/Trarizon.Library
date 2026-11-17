using System.Diagnostics;

namespace Trarizon.Library.Collections.Core;

internal interface IGrowStrategy
{
    int Expand(int length, int expectedLength, int maxLength);
}

internal readonly struct DefaultListGrowStrategy : IGrowStrategy
{
    public int Expand(int length, int expectedLength, int maxLength)
    {
        Debug.Assert(length < expectedLength);

        int newLen;
        if (length == 0)
            newLen = Math.Min(4, maxLength);
        else
            newLen = Math.Min(length * 2, maxLength);

        if (newLen < expectedLength)
            newLen = expectedLength;
        return newLen;
    }
}
