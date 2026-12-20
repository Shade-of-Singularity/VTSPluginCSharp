using Microsoft.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace VTSPlugin.SourceGen;

internal static class Extensions
{
    static int counter;
    public static void Log(this SourceProductionContext ctx, AdditionalText? text, string message)
    {
        if (text is not null)
            ctx.ReportDiagnostic(GetDiagnostic(text, message));
        Log(ctx, message);
    }

    public static void Log(this SourceProductionContext ctx, SyntaxNode? node, string message)
    {
        if (node is not null)
            ctx.ReportDiagnostic(GetDiagnostic(node, message));
        Log(ctx, message);
    }

    public static void Log(this SourceProductionContext ctx, string message)
    {
        ctx.AddSource($"Log-{Interlocked.Increment(ref counter)}.g.cs", message);
    }

    static readonly DiagnosticDescriptor LogDescriptor = new("LOG", "Log message", "{0}", "Logging", DiagnosticSeverity.Error, true);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static Diagnostic GetDiagnostic(AdditionalText text, string message)
    {
        return Diagnostic.Create(LogDescriptor, Location.Create(text.Path, default, default), message);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static Diagnostic GetDiagnostic(SyntaxNode node, string message)
    {
        return Diagnostic.Create(LogDescriptor, node.GetLocation(), message);
    }
}
