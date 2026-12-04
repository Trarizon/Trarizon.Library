namespace Trarizon.Library.Roslyn.CSharp;

public static partial class CodeFactory
{
    /// <summary>
    /// <c>#pragma warning disable/restore {err-codes}</c>
    /// </summary>
    public static string PragmaWarningTrivia(bool restore, params ReadOnlySpan<string> errorCodes)
    {
        return Fmt($"#pragma warning {(restore ? "restore" : "disable")} {string.Join(", ", errorCodes)}");
    }
}
