using Microsoft.CodeAnalysis;
using System.CodeDom.Compiler;
using System.Collections.Immutable;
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

    public static ImmutableArray<T> ToImmutableArray<T>(this RentStack<T> stack) => ImmutableArray.Create(stack.AsSpan());
    public static ImmutableDictionary<TKey, T> ToImmutableDictionary<TKey, T>
        (this RentStack<T> stack, Func<T, TKey> identifier) where TKey : notnull
    {
        var builder = ImmutableDictionary.CreateBuilder<TKey, T>();
        foreach (var item in stack)
        {
            builder.Add(identifier(item), item);
        }
        return builder.ToImmutable();
    }
    public static ImmutableDictionary<TKey, T> ToImmutableDictionary<TKey, T>
        (this RentStack<T> stack, Func<T, TKey> identifier, IEqualityComparer<TKey> keyComparer) where TKey : notnull
    {
        var builder = ImmutableDictionary.CreateBuilder<TKey, T>(keyComparer);
        foreach (var item in stack)
        {
            builder.Add(identifier(item), item);
        }
        return builder.ToImmutable();
    }
    public static ImmutableDictionary<TKey, T> ToImmutableDictionary<TKey, T>
        (this RentStack<T> stack, Predicate<T> validate, Func<T, TKey> identifier) where TKey : notnull
    {
        var builder = ImmutableDictionary.CreateBuilder<TKey, T>();
        foreach (var item in stack)
        {
            if (validate(item))
                builder.Add(identifier(item), item);
        }
        return builder.ToImmutable();
    }
    public static ImmutableDictionary<TKey, T> ToImmutableDictionary<TKey, T>
        (this RentStack<T> stack, Predicate<T> validate, Func<T, TKey> identifier, IEqualityComparer<TKey> keyComparer) where TKey : notnull
    {
        var builder = ImmutableDictionary.CreateBuilder<TKey, T>(keyComparer);
        foreach (var item in stack)
        {
            if (validate(item))
                builder.Add(identifier(item), item);
        }
        return builder.ToImmutable();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void ScopeLine(this IndentedTextWriter w)
    {
        w.WriteLine('{'); w.Indent++;
    }
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void UnScopeLine(this IndentedTextWriter w)
    {
        w.Indent--; w.WriteLine('}');
    }
}
