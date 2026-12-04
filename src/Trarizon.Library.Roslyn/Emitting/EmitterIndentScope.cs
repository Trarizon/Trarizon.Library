using System.CodeDom.Compiler;

namespace Trarizon.Library.Roslyn.Emitting;

public readonly struct EmitterIndentScope : IDisposable
{
    // [] : no unindent
    // null : unindent
    // string : unindent and write line
    // string?[] : unindent each element, write not null elements as line
    
    private readonly IndentedTextWriter _writer;

    private readonly object? _suffixes;

    internal EmitterIndentScope(IndentedTextWriter writer, string?[] suffixes)
    {
        _writer = writer;
        _suffixes = suffixes;
    }

    internal EmitterIndentScope(IndentedTextWriter writer, string? suffix)
    {
        _writer = writer;
        _suffixes = suffix;
    }

    public void Dispose()
    {
        if (_writer is null)
            return;

        switch (_suffixes)
        {
            case null:
                _writer.Indent--;
                return;
            case string str:
                _writer.Indent--;
                _writer.WriteLine(str);
                return;
            case string?[] suffixes:
                foreach (var suf in suffixes)
                {
                    _writer.Indent--;
                    if (suf is not null)
                        _writer.WriteLine(suf);
                }
                return;
        }
    }
}
