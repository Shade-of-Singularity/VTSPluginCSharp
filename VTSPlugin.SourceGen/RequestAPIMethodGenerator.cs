using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.CodeDom.Compiler;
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
            transform: static (ctx, _) =>
            {
                var attribute = ctx.Attributes.First(static a => a.AttributeClass?.Name == nameof(VTSGenerateRequestAPIMethods));
                var d = (string?)attribute.NamedArguments.First(static pair => pair.Key == nameof(VTSGenerateRequestAPIMethods.DeserializerName)).Value.Value;
                var n = (string?)attribute.NamedArguments.First(static pair => pair.Key == nameof(VTSGenerateRequestAPIMethods.DataStructName)).Value.Value;
                return new Value(ctx.TargetNode, ctx.TargetSymbol, d ?? string.Empty, n ?? string.Empty);
            });
        context.RegisterSourceOutput(provider, Generate);
    }

    public readonly record struct Value(SyntaxNode Node, ISymbol Symbol, string DeserializerName, string DataStructName);
    public void Generate(SourceProductionContext ctx, Value v)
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
        w.WriteLine("partial class VTSPacketSenderExtensions");
        w.WriteLine('{'); w.Indent++;
        w.WriteLine("extension(IVTSRequestSender sender)");
        w.WriteLine('{'); w.Indent++;

        string task = "UniTask";
        string method = v.Symbol.Name;
        string result = v.DataStructName;
        string deserializer = v.DeserializerName;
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
        w.WriteLine($$"""handler.Deserializer = {{deserializer}};""");
        w.WriteLine($$"""handler.OnSuccess = onSuccess;""");
        w.WriteLine($$"""handler.OnError = onError;""");
        w.WriteLine($$"""handler.State = state;""");
        w.WriteLine($$"""{{method}}(sender, handler, timeout);""");
        w.Indent--; w.WriteLine('}');
        w.WriteLine();

        w.Indent--; w.WriteLine('}');
        w.Indent--; w.WriteLine('}');

        SyntaxNode? parent = v.Node;
        while (parent is not null && parent is not ClassDeclarationSyntax)
        {
            parent = parent.Parent;
        }

        if (parent is null)
            ctx.Log(v.Node, "Cannot find a class definition!");
        ctx.AddSource($"{method}.Requests.g.cs", s.ToString());
    }
}