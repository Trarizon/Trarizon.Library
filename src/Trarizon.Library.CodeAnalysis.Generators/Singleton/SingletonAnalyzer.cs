using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;
using System.Collections.Immutable;
using Trarizon.Library.Roslyn;

namespace Trarizon.Library.CodeAnalysis.Generators;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
internal sealed class SingletonAnalyzer : DiagnosticAnalyzer
{
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } = [
        OnlyClassCanBeSingleton,
        SingletonShouldBeSealed,
        InvalidIdentifier,
        SingletonShouldHaveCorrectCtor,
        InstancePropertyNameAndSingletonProviderNameShouldBeDifferent,
        CallSingletonConstructorManuallyIsNotAllowed,
    ];

    public static readonly DiagnosticDescriptor InvalidIdentifier = new(
        DiagnosticIds.Singleton + "00",
        "Invalid identifier",
        "Invalid singleton member identifier: {0}",
        Categories.Default,
        DiagnosticSeverity.Error, true);

    public static readonly DiagnosticDescriptor OnlyClassCanBeSingleton = new(
        DiagnosticIds.Singleton + "01",
        "Only class can be a singleton",
        "Only class can be a singleton",
        Categories.Default,
        DiagnosticSeverity.Error, true);

    public static readonly DiagnosticDescriptor SingletonShouldBeSealed = new(
        DiagnosticIds.Singleton + "02",
        "Singleton should be sealed",
        "Singleton should be sealed, and cannot be abstract or static",
        Categories.Default,
        DiagnosticSeverity.Error, true);

    public static readonly DiagnosticDescriptor SingletonShouldHaveCorrectCtor = new(
        DiagnosticIds.Singleton + "03",
        "Singleton should have correct constructor",
        "Can only declare private constructor with no parameter in singleton type, or do not declare instance constructor",
        Categories.Default,
        DiagnosticSeverity.Error, true);

    internal static readonly DiagnosticDescriptor InstancePropertyNameAndSingletonProviderNameShouldBeDifferent = new(
        DiagnosticIds.Singleton + "04",
        "Singleton member name repeat",
        "Singleton provider cannot have same name with instance property",
        Categories.Default,
        DiagnosticSeverity.Error, true);

    public static readonly DiagnosticDescriptor CallSingletonConstructorManuallyIsNotAllowed = new(
        DiagnosticIds.Singleton + "05",
        "Do not call singleton constructor",
        "Do not call singleton constructor manually, use instance property instead",
        Categories.Default,
        DiagnosticSeverity.Error, true);

    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);

        context.RegisterCompilationStartAction(context =>
        {
            var compilation = context.Compilation;
            if (!compilation.TryGetTypeByMetadataName(SingletonGenerator.SingletonAttributeMetadataName, out var singletonAttributeSymbol))
                return;

            context.RegisterSymbolAction(context =>
            {
                var symbol = (INamedTypeSymbol)context.Symbol;
                if (!symbol.TryGetAttributeData(singletonAttributeSymbol, out var attrData))
                    return;

                // Singleton type must be a class
                if (!symbol.IsReferenceType || symbol.IsRecord)
                {
                    context.ReportDiagnostic(
                        OnlyClassCanBeSingleton,
                        symbol.Locations[0]);
                }

                // Singleton type must be sealed,
                // sealed keyword will be auto generated, 
                // so we just avoid abstract and static
                if (symbol.IsAbstract || symbol.IsStatic)
                {
                    context.ReportDiagnostic(
                        SingletonShouldBeSealed,
                        symbol.Locations[0]);
                }

                var propertyIdentifier = attrData.GetNamedArgument("InstanceProperty").CastValueOrDefault<string>();
                if (!SingletonGenerator.IsValidInstancePropertyIdentifier(propertyIdentifier))
                {
                    context.ReportDiagnostic(
                        InvalidIdentifier,
                        symbol.Locations[0],
                        propertyIdentifier);
                }

                var providerIdentifier = attrData.GetNamedArgument("SingletonProviderName").CastValueOrDefault<string>();
                if (providerIdentifier is not null)
                {
                    if (!SingletonGenerator.IsValidProviderIdentifier(providerIdentifier))
                    {
                        context.ReportDiagnostic(
                            InvalidIdentifier,
                            symbol.Locations[0],
                            providerIdentifier);
                    }
                    if (providerIdentifier == propertyIdentifier)
                    {
                        context.ReportDiagnostic(
                            InstancePropertyNameAndSingletonProviderNameShouldBeDifferent,
                            symbol.Locations[0]);
                    }
                }

                // constructors
                switch (symbol.Constructors)
                {
                    case []:
                        break;
                    case [var first]:
                        if (first.IsImplicitlyDeclared)
                            break;
                        if (first is not
                            {
                                DeclaredAccessibility: Accessibility.NotApplicable or Accessibility.Private,
                                Parameters.Length: 0
                            })
                        {
                            // Not private non-param ctor
                            context.ReportDiagnostic(
                                SingletonShouldHaveCorrectCtor,
                                symbol.Locations[0]);
                        }
                        break;
                    default:
                        context.ReportDiagnostic(
                            SingletonShouldHaveCorrectCtor,
                            symbol.Locations[0]);
                        break;
                }


            }, SymbolKind.NamedType);

            // Dont call ctor manually
            context.RegisterOperationAction(context =>
            {
                if (context.IsGeneratedCode)
                    return;

                var operation = (IObjectCreationOperation)context.Operation;

                if (operation.Constructor is null || IsSingletonType(operation.Constructor.ContainingType))
                    return;

                context.ReportDiagnostic(
                    CallSingletonConstructorManuallyIsNotAllowed,
                    operation.Syntax.GetLocation());
            }, OperationKind.ObjectCreation);

            bool IsSingletonType(ITypeSymbol? symbol)
            {
                if (symbol is not INamedTypeSymbol type)
                    return false;

                if (type.IsValueType || type.IsRecord)
                    return false;

                if (type.IsAbstract || type.IsStatic)
                    return false;

                return type.HasAttribute(singletonAttributeSymbol);
            }
        });
    }
}
