using System;
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace dotnetLab.Analyzers;

/// <summary>檢查 Web API 請求模型的型別名稱。</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class RequestTypeNameAnalyzer : DiagnosticAnalyzer
{
    private static readonly DiagnosticDescriptor Rule = new(
        "LAB001",
        "請求模型名稱必須以 Request 結尾",
        "請求模型 '{0}' 的名稱必須以 Request 結尾",
        "Naming",
        DiagnosticSeverity.Warning,
        isEnabledByDefault: true);

    /// <inheritdoc />
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(Rule);

    /// <inheritdoc />
    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterSymbolAction(AnalyzeType, SymbolKind.NamedType);
    }

    private static void AnalyzeType(SymbolAnalysisContext context)
    {
        var type = (INamedTypeSymbol)context.Symbol;
        if (type.TypeKind is TypeKind.Class or TypeKind.Struct
            && type.ContainingType is null
            && type.DeclaredAccessibility == Accessibility.Public
            && !type.Name.EndsWith("Request", StringComparison.Ordinal)
            && type.ContainingNamespace.ToDisplayString() == "dotnetLab.WebApi.Controllers.Requests")
        {
            context.ReportDiagnostic(Diagnostic.Create(Rule, type.Locations[0], type.Name));
        }
    }
}