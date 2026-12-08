using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.CodeDom.Compiler;
using System.Collections.Immutable;
using VTSPlugin.SourceGen.Attributes;

namespace VTSPlugin.SourceGen;

[Generator]
public sealed partial class JsonPropertyNamesGenerator : IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var provider = context.SyntaxProvider.ForAttributeWithMetadataName(typeof(VTSGenerateJsonPropertyNames).FullName,
            predicate: static (node, token) => node is ClassDeclarationSyntax or StructDeclarationSyntax,
            transform: static (ctx, token) => new Value(ctx.Attributes, ctx.TargetNode, ctx.TargetSymbol));
        context.RegisterSourceOutput(provider, Generate);
    }

    public readonly record struct Value(ImmutableArray<AttributeData> Attributes, SyntaxNode Node, ISymbol Symbol);
    static void Generate(SourceProductionContext ctx, Value v)
    {
        var a = v.Attributes.FirstOrDefault(static a => a.AttributeClass?.ToString() == typeof(VTSGenerateJsonPropertyNames).FullName);
        if (a is null)
        {
            ctx.Log(v.Node, $"{nameof(VTSGenerateJsonPropertyNames)} is missing!");
            return;
        }

        if (!v.Node.ChildTokens().Any(static t => t.IsKind(SyntaxKind.PartialKeyword)))
        {
            ctx.Log(v.Node, $"{v.Symbol.Name} must be partial in order to use {nameof(VTSGenerateJsonPropertyNames)} generator!");
            return;
        }

        if (v.Node.Parent?.Parent is not CompilationUnitSyntax cu)
        {
            ctx.Log(v.Node, $"Cannot locate {nameof(CompilationUnitSyntax)} in {v.Symbol.Name}!");
            return;
        }

        ctx.Log(v.Node, $"Node: {v.Node.GetType().Name}");
        ctx.Log(v.Node, $"Symbol Name: {v.Symbol.Name}");
        ctx.Log(v.Node, $"Has args? {a.ConstructorArguments.Length}");
        ctx.Log(v.Node, string.Join(", ", a.ConstructorArguments.Select(static a => a.Value?.ToString())));

        string namesSource;
        if (a.ConstructorArguments.Length > 0)
        {
            if (a.ConstructorArguments[0].Kind == TypedConstantKind.Type)
            {
                var val = a.ConstructorArguments[0].Value?.ToString();
                if (val is null)
                {
                    ctx.Log(v.Node, $"Attribute .ctor value at position 0 cannot be null!");
                    return;
                }

                namesSource = val;
            }
            else
            {
                ctx.Log(v.Node, $"Unsupported attribute ctor value type at 0th position: {a.ConstructorArguments[0].Kind}");
                return;
            }
        }
        else
        {
            namesSource = "JsonPropertyNames";
        }

        StringWriter sw = new();
        IndentedTextWriter w = new(sw, "    ");
        foreach (var directive in cu.ChildNodes().Where(static c => c is UsingDirectiveSyntax))
        {
            w.WriteLine(directive.ToString());
        }

        if (cu.ChildNodes().Any(static c => c is NamespaceDeclarationSyntax))
        {
            ctx.Log(v.Node, $"VTS Json name generation doesn't support regular namespace declaration. Use File-scoped declaration instead.");
            return;
        }

        // Constructs namespace declaration.
        var n = cu.ChildNodes().FirstOrDefault(static c => c is FileScopedNamespaceDeclarationSyntax);
        if (n is not null)
        {
            w.WriteLine();

            foreach (var item in n.ChildNodesAndTokens())
            {
                if (item.IsToken)
                {
                    var token = item.AsToken();
                    if (token.IsKind(SyntaxKind.SemicolonToken))
                    {
                        w.WriteLine(token.ToString());
                        break;
                    }

                    w.Write(token.ToString());
                    w.Write(' ');
                }
                else
                {
                    var node = item.AsNode();
                    if (node is null || node is StructDeclarationSyntax or ClassDeclarationSyntax or InterfaceDeclarationSyntax)
                        break;

                    w.Write(node.ToString());
                }
            }

            w.WriteLine();
        }

        // Class/struct declaration itself:
        bool first = true;
        foreach (var token in cu.ChildTokens())
        {
            if (token.IsKind(SyntaxKind.OpenBraceToken))
                break;

            if (!first) w.Write(' ');
            w.Write(token.ToString());
        }

        w.WriteLine('{');
        w.Indent++;

        // Content:
        List<PropertyDeclarationSyntax> list = [];
        foreach (var property in v.Node.ChildNodes().Where(static n => n is PropertyDeclarationSyntax).Cast<PropertyDeclarationSyntax>())
        {
            if (property.ChildTokens().Any(static t => t.IsKind(SyntaxKind.PartialKeyword))
                && property.ChildTokens().Any(static t => t.IsKind(SyntaxKind.IdentifierToken)))
            {
                var token = property.ChildTokens().First(static t => t.IsKind(SyntaxKind.IdentifierToken));
                w.Write($"[System.Text.Json.JsonPropertyName({namesSource}.{token})] ");
                w.WriteLine(property.ToString().Replace("partial ", ""));
                list.Add(property);
            }
        }

        if (list.Count > 0)
        {
            w.WriteLine();
            w.WriteLine($"public static partial class JsonPropertyNames");
            w.Write('{');
            w.Indent++;

            foreach (var p in list)
            {
                var id = p.ChildTokens().First(static t => t.IsKind(SyntaxKind.IdentifierToken));
                string name = id.ToString();

                w.WriteLine($"public const string {id} = \"{id.ToString()}\"")
            }

            w.WriteLine()

            w.Indent--;
            w.Write('}');
        }

        w.Indent--;
        w.WriteLine('}');

        ctx.Log(v.Node, "Result: " + sw.ToString());
        ctx.AddSource($"{v.Symbol.Name}.VTSJsonNames.g.cs", sw.ToString());
    }
}