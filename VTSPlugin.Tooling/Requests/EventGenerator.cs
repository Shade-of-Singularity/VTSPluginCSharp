using System.CodeDom.Compiler;
using System.Runtime.CompilerServices;
using System.Text.Json;

namespace VTSPlugin.Tooling.Requests;

public static partial class EventGenerator
{
    public readonly struct EventInfo
    {
        public string Name { get; init; }
        public string JsonAPI { get; init; }
        public string DocsLink { get; init; }
    }

    public readonly struct EventConfigInfo
    {
        public string Name { get; init; }
        public string JsonAPI { get; init; }
        public string DocsLink { get; init; }
    }

    public static void GenerateEventConfigs(string outputDirectory)
    {
        Console.WriteLine($"You are about to generate event configs, and output them to: {outputDirectory}");
        Console.Write($"Are you sure? (y/n) ");
        string? line = Console.ReadLine()?.ToLowerInvariant();
        if (line is null || (!line.StartsWith('y') && !line.StartsWith('n')))
        {
            Console.WriteLine($"Invalid input: {line}");
            Console.WriteLine($"Press any key to exit...");
            Console.ReadKey();
            return;
        }

        if (line.StartsWith('n')) return;

        outputDirectory = Path.Combine(outputDirectory, "Configs");
        Directory.CreateDirectory(outputDirectory);
        foreach (var r in Configs)
        {
            if (r.JsonAPI.Length < 4)
                continue;

            using StringWriter s = new();
            using IndentedTextWriter w = new(s);
            w.WriteLine("using System.Runtime.CompilerServices;");
            w.WriteLine("using System.Text.Json;");
            w.WriteLine("using System.Text.Json.Serialization;");
            w.WriteLine("using VTSPlugin.Pooling;");
            w.WriteLine();
            w.WriteLine("namespace VTSPlugin.Events;");
            w.WriteLine();

            string cls = "VTSEC" + r.Name[..^5];
            string str = "VTSECStruct" + r.Name[..^5];
            JsonDocument doc = JsonDocument.Parse(r.JsonAPI, new() { AllowTrailingCommas = true, CommentHandling = JsonCommentHandling.Skip });



            /// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===<![CDATA[
            /// .
            /// .                                                  Struct
            /// .
            /// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===]]>
            w.WriteLine($"""/// <inheritdoc cref="{cls}"/>""");
            w.WriteLine($"""public readonly struct {str} : IEquatable<{str}>, IVTSPreservable<{cls}>, IVTSJsonSerializable, IDisposable""");
            w.WriteLine('{');
            w.Indent++;

            foreach (var p in doc.RootElement.EnumerateObject())
            {
                string name = CommonGenerator.GetPropertyName(p.Name);
                w.WriteLine($$"""/// <inheritdoc cref="{{cls}}.{{name}}"/>""");
                w.Write($$"""[JsonPropertyName(VTSAPI.JsonPropertyNames.{{name}})] """);
                w.WriteLine($$"""public {{CommonGenerator.KindAsString(p.Value.ValueKind, p.Value)}} {{name}} { get; init; }""");
                w.WriteLine();
            }

            w.WriteLine($"""/// <inheritdoc/>""");
            w.WriteLine($"""public void Serialize(Utf8JsonWriter writer)""");
            w.WriteLine('{'); w.Indent++;
            foreach (var p in doc.RootElement.EnumerateObject())
            {
                Write(w, p);
                static void Write(IndentedTextWriter w, JsonProperty p, string prefix = "")
                {
                    string name = CommonGenerator.GetPropertyName(p.Name);
                    switch (p.Value.ValueKind)
                    {
                        case JsonValueKind.Object:
                            w.WriteLine($$"""writer.WriteStartObject(VTSAPI.JsonPropertyNames.{{name}}Bytes.Span);""");
                            foreach (var item in p.Value.EnumerateObject())
                                Write(w, item);
                            w.WriteLine($$"""writer.WriteEndObject();""");
                            break;
                        case JsonValueKind.Array:
                            w.WriteLine($$"""foreach (var item in {{name}})""");
                            w.WriteLine('{'); w.Indent++;
                            foreach (var item in p.Value.EnumerateArray())
                            {
                                WriteItem(w, item, "item.");
                                break; // Only processed one item.
                            }
                            w.Indent--; w.WriteLine('}');
                            break;
                        case JsonValueKind.String:
                            w.WriteLine($$"""writer.WriteString(VTSAPI.JsonPropertyNames.{{name}}Bytes.Span, {{prefix}}{{name}});""");
                            break;
                        case JsonValueKind.Number:
                            w.WriteLine($$"""writer.WriteNumber(VTSAPI.JsonPropertyNames.{{name}}Bytes.Span, {{prefix}}{{name}});""");
                            break;
                        case JsonValueKind.True:
                        case JsonValueKind.False:
                            w.WriteLine($$"""writer.WriteBoolean(VTSAPI.JsonPropertyNames.{{name}}Bytes.Span, {{prefix}}{{name}});""");
                            break;

                        case JsonValueKind.Null:
                            w.WriteLine($$"""// Implement null writing for {{prefix}}{{name}}""");
                            break;

                        default: throw new SwitchExpressionException(p.Value.ValueKind);
                    }
                }
                static void WriteItem(IndentedTextWriter w, JsonElement value, string prefix = "")
                {
                    switch (value.ValueKind)
                    {
                        case JsonValueKind.Object:
                            w.WriteLine($$"""writer.WriteStartObject();""");
                            foreach (var item in value.EnumerateObject())
                                Write(w, item, prefix);
                            w.WriteLine($$"""writer.WriteEndObject();""");
                            break;
                        case JsonValueKind.Array:
                            w.WriteLine($$"""// Such a deep array nesting is not supported.""");
                            //w.WriteLine($$"""foreach (var item in item)""");
                            //w.WriteLine('{'); w.Indent++;
                            //foreach (var item in value.EnumerateArray())
                            //{

                            //}
                            //w.Indent--; w.WriteLine('}');
                            break;
                        case JsonValueKind.String:
                            w.WriteLine($$"""writer.WriteStringValue(item);""");
                            break;
                        case JsonValueKind.Number:
                            w.WriteLine($$"""writer.WriteNumberValue(item);""");
                            break;
                        case JsonValueKind.True:
                        case JsonValueKind.False:
                            w.WriteLine($$"""writer.WriteBooleanValue(item);""");
                            break;

                        case JsonValueKind.Null:
                            w.WriteLine($$"""// Implement null writing for item.""");
                            break;

                        default: throw new SwitchExpressionException(value.ValueKind);
                    }
                }
            }
            w.Indent--; w.WriteLine('}');

            w.WriteLine();
            w.WriteLine($"""/// <inheritdoc/>""");
            w.WriteLine($"""[MethodImpl(MethodImplOptions.AggressiveInlining)]""");
            w.WriteLine($"""public {cls} Rent() => CopyTo(VTSPool.Rent<{cls}>());""");

            w.WriteLine();
            w.WriteLine($"""/// <inheritdoc/>""");
            w.WriteLine($"""[MethodImpl(MethodImplOptions.AggressiveInlining)]""");
            w.WriteLine($"""public {cls} Preserve() => CopyTo(new());""");

            w.WriteLine();
            w.WriteLine($"""/// <inheritdoc/>""");
            w.WriteLine($"""[MethodImpl(MethodImplOptions.AggressiveInlining)]""");
            w.WriteLine($"""public {cls} CopyTo({cls} value)""");
            w.WriteLine('{'); w.Indent++;
            foreach (var p in doc.RootElement.EnumerateObject())
            {
                string name = CommonGenerator.GetPropertyName(p.Name);
                switch (p.Value.ValueKind)
                {
                    case JsonValueKind.Object:
                        w.WriteLine($$"""// TODO: Implement object copying for {{name}}""");
                        break;
                    case JsonValueKind.Array:
                        w.WriteLine($$"""// TODO: Implement array copying for {{name}}""");
                        break;

                    case JsonValueKind.String:
                    case JsonValueKind.Number:
                    case JsonValueKind.True:
                    case JsonValueKind.False:
                        w.WriteLine($$"""value.{{name}} = {{name}};""");
                        break;

                    case JsonValueKind.Null:
                        w.WriteLine($$"""// Implement null copying for {{name}}""");
                        break;

                    default: throw new SwitchExpressionException(p.Value.ValueKind);
                }
            }
            w.WriteLine($$"""return value;""");
            w.Indent--; w.WriteLine('}');

            w.WriteLine();
            w.WriteLine($"""/// <inheritdoc/>""");
            w.WriteLine($$"""public void Dispose() { } // TODO: Release unmanaged resources.""");

            w.Indent--;
            w.WriteLine('}');
            w.WriteLine();



            /// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===<![CDATA[
            /// .
            /// .                                                   Class 
            /// .
            /// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===]]>
            w.WriteLine($$"""/// <summary>""");
            w.WriteLine($$"""/// TODO""");
            w.WriteLine($$"""/// </summary>""");
            w.WriteLine($$"""/// <remarks>""");
            w.WriteLine($$"""/// API guide: <see href="{{r.DocsLink}}"/>""");
            w.WriteLine($$"""/// </remarks>""");
            w.WriteLine($$"""[VTSJsonConstructibleWith(nameof(JsonConstruct))]""");
            w.WriteLine($"""public sealed class {cls} : VTSPacketData, IEquatable<{cls}>""");
            w.WriteLine('{');
            w.Indent++;

            foreach (var p in doc.RootElement.EnumerateObject())
            {
                string name = CommonGenerator.GetPropertyName(p.Name);
                w.Write($$"""[JsonPropertyName(VTSAPI.JsonPropertyNames.{{name}})] """);
                w.WriteLine($$"""public {{CommonGenerator.KindAsString(p.Value.ValueKind, p.Value)}} {{name}} { get; set; }""");
            }
            w.WriteLine();

            w.WriteLine($"""/// <inheritdoc/>""");
            w.WriteLine($"""public override void Reset()""");
            w.WriteLine('{'); w.Indent++;
            foreach (var p in doc.RootElement.EnumerateObject())
            {
                string name = CommonGenerator.GetPropertyName(p.Name);
                switch (p.Value.ValueKind)
                {
                    case JsonValueKind.Object:
                        w.WriteLine($$"""// TODO: Implement object resetting for {{name}}""");
                        break;
                    case JsonValueKind.Array:
                        w.WriteLine($$"""// TODO: Implement array resetting for {{name}}""");
                        break;

                    case JsonValueKind.String:
                    case JsonValueKind.Number:
                    case JsonValueKind.True:
                    case JsonValueKind.False:
                        w.WriteLine($$"""{{name}} = default;""");
                        break;

                    case JsonValueKind.Null:
                        w.WriteLine($$"""// Implement null resetting for {{name}}""");
                        break;

                    default: throw new SwitchExpressionException(p.Value.ValueKind);
                }
            }
            w.Indent--; w.WriteLine('}');

            w.WriteLine();
            w.WriteLine($"""/// <seealso cref="VTSJsonConstructibleWithAttribute"/>""");
            w.WriteLine($$"""static object JsonConstruct() => VTSPool.Rent<{{cls}}>();""");

            w.Indent--;
            w.WriteLine('}');

            File.WriteAllText($"{outputDirectory}/{r.Name}.cs", s.ToString());
        }
    }

    public static void GenerateEvents(string outputDirectory)
    {

    }
}
