using System.Text;

namespace Trarizon.Library;

#if NETSTANDARD

internal static partial class Polyfills
{
    public static int GetByteCount(this Encoding encoding, ReadOnlySpan<char> chars)
    {
        if (chars.IsEmpty)
            return 0;
        fixed (char* ch = chars) unsafe
        {
            return encoding.GetByteCount(ch, chars.Length);
        }
    }

    public static int GetBytes(this Encoding encoding, ReadOnlySpan<char> chars, Span<byte> bytes)
    {
        if (chars.IsEmpty)
            return 0;
        fixed (char* ch = chars) fixed (byte* by = bytes) unsafe
        {
            return encoding.GetBytes(ch, chars.Length, by, bytes.Length);
        }
    }

    public static int GetCharCount(this Encoding encoding, ReadOnlySpan<byte> bytes)
    {
        if (bytes.IsEmpty)
            return 0;
        fixed (byte* by = bytes) unsafe
        {
            return encoding.GetCharCount(by, bytes.Length);
        }
    }

    public static int GetChars(this Encoding encoding, ReadOnlySpan<byte> bytes, Span<char> chars)
    {
        if (bytes.IsEmpty)
            return 0;
        fixed (byte* by = bytes) fixed (char* ch = chars) unsafe
        {
            return encoding.GetChars(by, bytes.Length, ch, chars.Length);
        }
    }

    public static string GetString(this Encoding encoding, ReadOnlySpan<byte> bytes)
    {
        if (bytes.IsEmpty)
            return string.Empty;
        fixed (byte* by = bytes) unsafe
        {
            return encoding.GetString(by, bytes.Length);
        }
    }
}

#endif
