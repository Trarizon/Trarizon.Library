using System.Reflection;
using Trarizon.Library.Roslyn.CSharp;

namespace Trarizon.Library.CodeAnalysis.Generators;

internal static class Codes
{
    private static readonly string GeneratedCodeAttributeTool = Assembly.GetExecutingAssembly().GetName().Name;
    private static readonly string GeneratedCodeAttributeVersion = Assembly.GetExecutingAssembly().GetName().Version.ToString();
    public static readonly string GeneratedCodeAttributeList = CodeFactory.GeneratedCodeAttributeList(GeneratedCodeAttributeTool, GeneratedCodeAttributeVersion);
}

internal static class DiagnosticIds
{
    public const string AccessControl = "TRACA00";
    public const string Robustness = "TRACA01";
    public const string Singleton = "TRACA02";
}

internal static class Categories
{
    public const string Default = "Trarizon.Library.CodeAnalysis";
    public const string AccessControl = Default + ".AccessControl";
    public const string Robustness = Default + ".Robustness";
}