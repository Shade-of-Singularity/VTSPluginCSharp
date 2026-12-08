using Microsoft.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace VTSPlugin.SourceGen;

internal static class Extensions
{
    public static void Log(this SourceProductionContext ctx, SyntaxNode node, string message)
    {
        ctx.ReportDiagnostic(GetDiagnostic(node, message));
    }

    static readonly DiagnosticDescriptor LogDescriptor = new("LG0000", "Log message", "{0}", "Logging", DiagnosticSeverity.Error, true);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static Diagnostic GetDiagnostic(SyntaxNode node, string message)
    {
        return Diagnostic.Create(LogDescriptor, node.GetLocation(), message);
    }
}
