using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.CodeDom.Compiler;
using System.Collections.Immutable;
using VTSPlugin.SourceGen.Attributes;

namespace VTSPlugin.SourceGen;

[Generator]
public sealed class RequestAPIMethodGenerator : IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var provider = context.SyntaxProvider.ForAttributeWithMetadataName(
            typeof(VTSGenerateRequestAPIMethods).FullName,
            predicate: static (node, _) => node is MethodDeclarationSyntax,
            transform: static (ctx, _) => new Value(ctx.TargetNode, ctx.TargetSymbol, ctx.Attributes));
        context.RegisterSourceOutput(provider.Collect(), GenerateCollective);
    }

    public readonly record struct Value(SyntaxNode Node, ISymbol Symbol, ImmutableArray<AttributeData> Attributes);
    public void GenerateCollective(SourceProductionContext ctx, ImmutableArray<Value> vs)
    {
        SyntaxNode? node = null;
        try
        {
            using StringWriter s = new();
            using IndentedTextWriter w = new(s);
            w.WriteLine("using Cysharp.Threading.Tasks;");
            w.WriteLine("using System.Diagnostics.CodeAnalysis;");
            w.WriteLine("using System.Runtime.CompilerServices;");
            w.WriteLine("using VTSPlugin.Pooling;");
            w.WriteLine("using VTSPlugin.Requests;");
            w.WriteLine("using VTSPlugin.Responses;");
            w.WriteLine("using VTSPlugin.SourceGen.Attributes;");
            w.WriteLine();
            w.WriteLine("namespace VTSPlugin;");
            w.WriteLine();
            w.WriteLine("partial class VTSRequestSenderExtensions");
            w.WriteLine('{'); w.Indent++;
            w.WriteLine("extension(IVTSRequestSender sender)");
            w.WriteLine('{'); w.Indent++;

            foreach (var v in vs)
            {
                node ??= v.Node;
                Generate(ctx, w, v);
            }

            w.Indent--; w.WriteLine('}');
            w.Indent--; w.WriteLine('}');

            if (node is not null)
            {
                SyntaxNode? parent = node;
                while (parent is not null && parent is not ClassDeclarationSyntax)
                {
                    parent = parent.Parent;
                }

                if (parent is null)
                {
                    ctx.Log(node, "Cannot find a class definition!");
                    return;
                }

                var id = parent.ChildTokens().First(static t => t.IsKind(Microsoft.CodeAnalysis.CSharp.SyntaxKind.IdentifierToken));
                ctx.AddSource($"{id.ValueText}.Requests.g.cs", s.ToString());
            }

        }
        catch (Exception ex)
        {
            if (node is not null)
                ctx.Log(node, $"{ex.GetType().Name}: {ex.Message}\n\r{ex.StackTrace}");
        }
    }
    public void Generate(SourceProductionContext ctx, IndentedTextWriter w, Value v)
    {
        try
        {
            var attribute = v.Attributes.First(static a => a.AttributeClass?.Name == nameof(VTSGenerateRequestAPIMethods));
            string deserializer = attribute.ConstructorArguments[0].Value as string
                ?? throw new ArgumentNullException(nameof(VTSGenerateRequestAPIMethods.DeserializerName));
            string result = attribute.ConstructorArguments[1].Value as string
                ?? throw new ArgumentNullException(nameof(VTSGenerateRequestAPIMethods.DataStructName));

            string task = "UniTask";
            string method = v.Symbol.Name;
            w.WriteLine($$"""/// <inheritdoc cref="{{method}}(IVTSRequestSender, TimeSpan)"/>""");
            w.WriteLine($$"""public {{task}}<Response<{{result}}>> {{method}}(TimeSpan timeout = default)""");
            w.WriteLine('{'); w.Indent++;
            w.WriteLine($$"""var handler = VTSUniTaskAutoResetResponseHandler<{{result}}>.Create();""");
            w.WriteLine($$"""handler.Deserializer = {{deserializer}};""");
            w.WriteLine($$"""{{method}}(sender, handler, timeout);""");
            w.WriteLine($$"""return handler.Task;""");
            w.Indent--; w.WriteLine('}');
            w.WriteLine();

            w.WriteLine($$"""/// <inheritdoc cref="{{method}}(IVTSRequestSender, TimeSpan)"/>""");
            w.WriteLine($$"""public void {{method}}Stack(""");
            w.Indent++;
            w.WriteLine($$"""VTSSuccessResultEventHandler<{{result}}> onSuccess,""");
            w.WriteLine($$"""VTSErrorResultEventHandler onError,""");
            w.WriteLine($$"""TimeSpan timeout = default)""");
            w.Indent--;
            w.WriteLine('{'); w.Indent++;
            w.WriteLine($$"""var handler = VTSPool.Rent<VTSStackResponseHandler<{{result}}>>();""");
            //w.WriteLine($$"""var handler = VTSAPI.PerformancePreset == VTSPerformancePreset.Memory""");
            //w.Indent++;
            //w.WriteLine($$"""? VTSPool.Rent<VTSStackResponseHandler<{{result}}>>()""");
            //w.WriteLine($$""": new VTSStackResponseHandler<{{result}}>();""");
            //w.Indent--;
            w.WriteLine($$"""handler.Deserializer = {{deserializer}};""");
            w.WriteLine($$"""handler.OnSuccess = onSuccess;""");
            w.WriteLine($$"""handler.OnError = onError;""");
            w.WriteLine($$"""{{method}}(sender, handler, timeout);""");
            w.Indent--; w.WriteLine('}');
            w.WriteLine();

            w.WriteLine($$"""/// <inheritdoc cref="{{method}}(IVTSRequestSender, TimeSpan)"/>""");
            w.WriteLine($$"""public void {{method}}Stack<TState>(TState state,""");
            w.Indent++;
            w.WriteLine($$"""VTSStatefulSuccessResultEventHandler<TState, {{result}}> onSuccess,""");
            w.WriteLine($$"""VTSStatefulErrorResultEventHandler<TState> onError,""");
            w.WriteLine($$"""TimeSpan timeout = default)""");
            w.Indent--;
            w.WriteLine('{'); w.Indent++;
            w.WriteLine($$"""var handler = VTSPool.Rent<VTSStackResponseHandler<TState, {{result}}>>();""");
            //w.WriteLine($$"""var handler = VTSAPI.PerformancePreset == VTSPerformancePreset.Memory""");
            //w.Indent++;
            //w.WriteLine($$"""? VTSPool.Rent<VTSStackResponseHandler<TState, {{result}}>>()""");
            //w.WriteLine($$""": new VTSStackResponseHandler<TState, {{result}}>();""");
            //w.Indent--;
            w.WriteLine($$"""handler.Deserializer = {{deserializer}};""");
            w.WriteLine($$"""handler.OnSuccess = onSuccess;""");
            w.WriteLine($$"""handler.OnError = onError;""");
            w.WriteLine($$"""handler.State = state;""");
            w.WriteLine($$"""{{method}}(sender, handler, timeout);""");
            w.Indent--; w.WriteLine('}');
            w.WriteLine();

            w.WriteLine($$"""/// <inheritdoc cref="{{method}}(IVTSRequestSender, TimeSpan)"/>""");
            w.WriteLine($$"""public void {{method}}(""");
            w.Indent++;
            w.WriteLine($$"""VTSSuccessResultEventHandler<{{result}}> onSuccess,""");
            w.WriteLine($$"""VTSErrorResultEventHandler onError,""");
            w.WriteLine($$"""TimeSpan timeout = default)""");
            w.Indent--;
            w.WriteLine('{'); w.Indent++;
            w.WriteLine($$"""var handler = VTSPool.Rent<VTSResponseHandler<{{result}}>>();""");
            //w.WriteLine($$"""var handler = VTSAPI.PerformancePreset == VTSPerformancePreset.Memory""");
            //w.Indent++;
            //w.WriteLine($$"""? VTSPool.Rent<VTSResponseHandler<{{result}}>>()""");
            //w.WriteLine($$""": new VTSResponseHandler<{{result}}>();""");
            //w.Indent--;
            w.WriteLine($$"""handler.Deserializer = {{deserializer}};""");
            w.WriteLine($$"""handler.OnSuccess = onSuccess;""");
            w.WriteLine($$"""handler.OnError = onError;""");
            w.WriteLine($$"""{{method}}(sender, handler, timeout);""");
            w.Indent--; w.WriteLine('}');
            w.WriteLine();

            w.WriteLine($$"""/// <inheritdoc cref="{{method}}(IVTSRequestSender, TimeSpan)"/>""");
            w.WriteLine($$"""public void {{method}}<TState>(TState state,""");
            w.Indent++;
            w.WriteLine($$"""VTSStatefulSuccessResultEventHandler<TState, {{result}}> onSuccess,""");
            w.WriteLine($$"""VTSStatefulErrorResultEventHandler<TState> onError,""");
            w.WriteLine($$"""TimeSpan timeout = default)""");
            w.Indent--;
            w.WriteLine('{'); w.Indent++;
            w.WriteLine($$"""var handler = VTSPool.Rent<VTSResponseHandler<TState, {{result}}>>();""");
            //w.WriteLine($$"""var handler = VTSAPI.PerformancePreset ==  VTSPerformancePreset.Memory""");
            //w.Indent++;
            //w.WriteLine($$"""? VTSPool.Rent<VTSResponseHandler<TState, {{result}}>>()""");
            //w.WriteLine($$""": new VTSResponseHandler<TState, {{result}}>();""");
            //w.Indent--;
            w.WriteLine($$"""handler.Deserializer = {{deserializer}};""");
            w.WriteLine($$"""handler.OnSuccess = onSuccess;""");
            w.WriteLine($$"""handler.OnError = onError;""");
            w.WriteLine($$"""handler.State = state;""");
            w.WriteLine($$"""{{method}}(sender, handler, timeout);""");
            w.Indent--; w.WriteLine('}');
            w.WriteLine();
        }
        catch (Exception ex)
        {
            ctx.Log(v.Node, $"{ex.GetType().Name}: {ex.Message}\n\r{ex.StackTrace}");
        }
    }
}