using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;
using System.Collections.Immutable;
using Trarizon.Library.Roslyn;

namespace Trarizon.Library.CodeAnalysis.Generators.Analyzers;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
internal sealed partial class NoDiscardAnalyzer : DiagnosticAnalyzer
{
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } = [Diag];

    private static readonly DiagnosticDescriptor Diag = new(
        DiagnosticIds.Robustness + "00",
        "Return value is not used",
        "Return value of '{0}' is not used",
        Categories.Robustness,
        DiagnosticSeverity.Warning, true);

    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.Analyze | GeneratedCodeAnalysisFlags.ReportDiagnostics);

        context.RegisterCompilationStartAction(context =>
        {
            if (!context.Compilation.TryGetTypeByMetadataName("Trarizon.Library.CodeAnalysis.Diagnostics.NoDiscardAttribute", out var noDiscardAttributeSymbol))
                return;

            context.RegisterOperationAction(context =>
            {
                ISymbol? target = context.Operation switch
                {
                    IInvocationOperation invocation => invocation.TargetMethod,
                    IPropertyReferenceOperation propertyReference => propertyReference.Property,
                    _ => null,
                };

                if (target is null || !target.HasAttribute(noDiscardAttributeSymbol))
                    return;

                if (IsResultUsed(context.Operation))
                    return;

                context.ReportDiagnostic(Diag, context.Operation.Syntax.GetLocation(), target.ToDisplayString());
            }, OperationKind.Invocation, OperationKind.PropertyReference);
        });
    }

    private static bool IsResultUsed(IOperation operation)
    {
        var parent = operation.Parent;
        while (parent is not null)
        {
            switch (parent)
            {
                // The value is dropped only when the operation is the entire expression of an expression statement.
                case IExpressionStatementOperation expressionStatement:
                    return expressionStatement.Operation != operation;

                // Any other parent that consumes the operation's value counts as a use.
                case IOperation _:
                    return true;
            }
        }
        return true;
    }
}