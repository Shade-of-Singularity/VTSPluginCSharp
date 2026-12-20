//using Microsoft.CodeAnalysis;
//using Microsoft.CodeAnalysis.CSharp.Syntax;
//using System.CodeDom.Compiler;
//using System.Collections.Immutable;
//using VTSPlugin.Attributes;

//namespace VTSPlugin.SourceGen;

//[Generator]
//public sealed class RequestAPIMethodGenerator : IIncrementalGenerator
//{
//    public void Initialize(IncrementalGeneratorInitializationContext context)
//    {
//        var provider = context.SyntaxProvider.ForAttributeWithMetadataName(
//            typeof(VTSGenerateRequestAPIMethodsAttribute).FullName,
//            predicate: static (node, _) => node is MethodDeclarationSyntax,
//            transform: static (ctx, _) => new Value(ctx.TargetNode, ctx.TargetSymbol, ctx.Attributes));
//        context.RegisterSourceOutput(provider.Collect(), GenerateCollective);
//    }

//    readonly record struct Value(SyntaxNode Node, ISymbol Symbol, ImmutableArray<AttributeData> Attributes);
//    void GenerateCollective(SourceProductionContext ctx, ImmutableArray<Value> vs)
//    {
//        SyntaxNode? node = null;
//        try
//        {
//            node = vs.Length > 0 ? vs[0].Node : default;
//            if (node is null) return;

//            // Attempts to find a class, declaring given method.
//            SyntaxNode? parent = node;
//            while (parent is not null && parent is not ClassDeclarationSyntax)
//            {
//                parent = parent.Parent;
//            }

//            if (parent is null)
//            {
//                ctx.Log(node, "Cannot find a class definition!");
//                return;
//            }

//            // Retrieves class name.
//            string cls = parent.ChildTokens().First(static t => t.IsKind(Microsoft.CodeAnalysis.CSharp.SyntaxKind.IdentifierToken)).ValueText;

//            using StringWriter s = new();
//            using IndentedTextWriter w = new(s);
//            w.WriteLine("using Cysharp.Threading.Tasks;");
//            w.WriteLine("using System.Diagnostics.CodeAnalysis;");
//            w.WriteLine("using System.Runtime.CompilerServices;");
//            w.WriteLine("using VTSPlugin.Pooling;");
//            w.WriteLine("using VTSPlugin.Requests;");
//            w.WriteLine("using VTSPlugin.Responses;");
//            w.WriteLine("using VTSPlugin.Attributes;");
//            w.WriteLine();
//            w.WriteLine("namespace VTSPlugin;");
//            w.WriteLine();
//            w.WriteLine($"partial class {cls}");
//            w.WriteLine('{'); w.Indent++;
//            w.WriteLine("extension(IVTSRequestSender sender)");
//            w.WriteLine('{'); w.Indent++;

//            foreach (var v in vs)
//            {
//                Generate(ctx, w, v);
//            }

//            w.Indent--; w.WriteLine('}');
//            w.Indent--; w.WriteLine('}');

//            ctx.AddSource($"{cls}.Requests.g.cs", s.ToString());
//        }
//        catch (Exception ex)
//        {
//            if (node is not null)
//                ctx.Log(node, $"{ex.GetType().Name}: {ex.Message}\n\r{ex.StackTrace}");
//        }
//    }
//    void Generate(SourceProductionContext ctx, IndentedTextWriter w, Value v)
//    {
//        try
//        {
//            var attribute = v.Attributes.First(static a => a.AttributeClass?.Name == nameof(VTSGenerateRequestAPIMethodsAttribute));
//            var param = attribute.NamedArguments.FirstOrDefault(static a => a.Key == nameof(VTSGenerateRequestAPIMethodsAttribute.ResponseType)).Value.Type;
//            var responseType = param is null ? "" : $"<{param.Name}>";
//            var statefulResponseType = param is null ? "<TState>" : $"<TState, {param.Name}>";

//#if GODOT
//            string task = "GDTask";
//#else
//            string task = "UniTask";
//#endif
//            string method = v.Symbol.Name;

//            // Note: Consider in the future:
//            //w.WriteLine($$"""var handler = VTSAPI.PerformancePreset == VTSPerformancePreset.Memory""");
//            //w.Indent++;
//            //w.WriteLine($$"""? VTSPool.Rent<VTSResponseHandler<{{result}}>>()""");
//            //w.WriteLine($$""": new VTSResponseHandler<{{result}}>();""");
//            //w.Indent--;

//            // Async-based requests:
//            w.WriteLine($$"""/// <inheritdoc cref="{{method}}(IVTSRequestSender, TimeSpan)"/>""");
//            w.WriteLine($$"""[CompilerGenerated]""");
//            w.WriteLine($$"""public {{task}}<VTSResponse{{responseType}}> {{method}}(TimeSpan timeout = default)""");
//            w.WriteLine('{'); w.Indent++;
//            w.WriteLine($$"""var handler = VTSAsyncResponseHandler{{responseType}}.Create();""");
//            w.WriteLine($$"""{{method}}(sender, handler, timeout);""");
//            w.WriteLine($$"""return handler.Task;""");
//            w.Indent--; w.WriteLine('}');
//            w.WriteLine();

//            // Delegate-based requests:
//            w.WriteLine($$"""/// <inheritdoc cref="{{method}}(IVTSRequestSender, TimeSpan)"/>""");
//            w.WriteLine($$"""[CompilerGenerated]""");
//            w.WriteLine($$"""public void {{method}}(""");
//            w.Indent++;
//            w.WriteLine($$"""VTSSuccessResultEventHandler{{responseType}} onSuccess,""");
//            w.WriteLine($$"""VTSErrorResultEventHandler onError,""");
//            w.WriteLine($$"""TimeSpan timeout = default)""");
//            w.Indent--;
//            w.WriteLine('{'); w.Indent++;
//            w.WriteLine($$"""if (VTSAPI.IsMultithreaded)""");
//            w.WriteLine('{'); w.Indent++;
//            w.WriteLine($$"""var handler = VTSPool.Rent<VTSResponseHandler{{responseType}}>();""");
//            w.WriteLine($$"""handler.OnSuccess = onSuccess;""");
//            w.WriteLine($$"""handler.OnError = onError;""");
//            w.WriteLine($$"""{{method}}(sender, handler, timeout);""");
//            w.Indent--; w.WriteLine('}');
//            w.WriteLine($$"""else""");
//            w.WriteLine('{'); w.Indent++;
//            w.WriteLine($$"""var handler = VTSPool.Rent<VTSStackResponseHandler{{responseType}}>();""");
//            w.WriteLine($$"""handler.OnSuccess = onSuccess;""");
//            w.WriteLine($$"""handler.OnError = onError;""");
//            w.WriteLine($$"""{{method}}(sender, handler, timeout);""");
//            w.Indent--; w.WriteLine('}');
//            w.Indent--; w.WriteLine('}');
//            w.WriteLine();

//            w.WriteLine($$"""/// <inheritdoc cref="{{method}}(IVTSRequestSender, TimeSpan)"/>""");
//            w.WriteLine($$"""[CompilerGenerated]""");
//            w.WriteLine($$"""public void {{method}}<TState>(TState state,""");
//            w.Indent++;
//            w.WriteLine($$"""VTSStatefulSuccessResultEventHandler{{statefulResponseType}} onSuccess,""");
//            w.WriteLine($$"""VTSStatefulErrorResultEventHandler<TState> onError,""");
//            w.WriteLine($$"""TimeSpan timeout = default)""");
//            w.Indent--;
//            w.WriteLine('{'); w.Indent++;
//            w.WriteLine($$"""if (VTSAPI.IsMultithreaded)""");
//            w.WriteLine('{'); w.Indent++;
//            w.WriteLine($$"""var handler = VTSPool.Rent<VTSResponseHandler{{statefulResponseType}}>();""");
//            w.WriteLine($$"""handler.OnSuccess = onSuccess;""");
//            w.WriteLine($$"""handler.OnError = onError;""");
//            w.WriteLine($$"""handler.State = state;""");
//            w.WriteLine($$"""{{method}}(sender, handler, timeout);""");
//            w.Indent--; w.WriteLine('}');
//            w.WriteLine($$"""else""");
//            w.WriteLine('{'); w.Indent++;
//            w.WriteLine($$"""var handler = VTSPool.Rent<VTSStackResponseHandler{{statefulResponseType}}>();""");
//            w.WriteLine($$"""handler.OnSuccess = onSuccess;""");
//            w.WriteLine($$"""handler.OnError = onError;""");
//            w.WriteLine($$"""handler.State = state;""");
//            w.WriteLine($$"""{{method}}(sender, handler, timeout);""");
//            w.Indent--; w.WriteLine('}');
//            w.Indent--; w.WriteLine('}');
//            w.WriteLine();
//        }
//        catch (Exception ex)
//        {
//            ctx.Log(v.Node, $"{ex.GetType().Name}: {ex.Message}\n\r{ex.StackTrace}");
//        }
//    }
//}