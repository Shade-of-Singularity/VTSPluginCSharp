using System.CodeDom.Compiler;
using System.Runtime.CompilerServices;
using System.Text.Json;

namespace VTSPlugin.Tooling.Requests;

public static partial class ResponseGenerator
{
    public readonly struct ResponseInfo
    {
        public string Name { get; init; }
        public string JsonAPI { get; init; }
        public string DocsLink { get; init; }
    }

    public static void Generate(string outputDirectory)
    {
        Console.WriteLine($"You are about to generate responses, and output them to: {outputDirectory}");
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

        outputDirectory = Path.Combine(outputDirectory, "Responses");
        Directory.CreateDirectory(outputDirectory);
        foreach (var r in Responses)
        {
            if (r.JsonAPI.Length < 4)
                continue;

            using StringWriter s = new();
            using IndentedTextWriter w = new(s);
            w.WriteLine("using System.Runtime.CompilerServices;");
            w.WriteLine("using System.Text.Json;");
            w.WriteLine("using System.Text.Json.Serialization;");
            w.WriteLine("using VTSPlugin.Pooling;");
            w.WriteLine("using VTSPlugin.Parsing;");
            w.WriteLine();
            w.WriteLine("namespace VTSPlugin.Responses;");
            w.WriteLine();

            string cls = "VTS" + r.Name;
            string str = "VTSStruct" + r.Name;
            JsonDocument doc = JsonDocument.Parse(r.JsonAPI, new() { AllowTrailingCommas = true, CommentHandling = JsonCommentHandling.Skip });



            /// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===<![CDATA[
            /// .
            /// .                                                  Struct
            /// .
            /// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===]]>
            w.WriteLine($"""/// <inheritdoc cref="{cls}"/>""");
            w.WriteLine($"""public readonly struct {str} : IEquatable<{str}>, IVTSPreservable<{cls}>, IDisposable""");
            w.WriteLine('{');
            w.Indent++;

            foreach (var p in doc.RootElement.EnumerateObject())
            {
                string name = CommonGenerator.GetPropertyName(p.Name);
                w.WriteLine($$"""/// <inheritdoc cref="{{cls}}.{{name}}"/>""");
                w.WriteLine($$"""[JsonPropertyName(VTSAPI.JsonPropertyNames.{{name}})]""");
                w.WriteLine($$"""public readonly {{CommonGenerator.KindAsString(p.Value.ValueKind, p.Value)}} {{name}} { get; init; }""");
                w.WriteLine();
            }

            w.WriteLine($$"""public {{str}}(ReadOnlySpan<byte> utf8json)""");
            w.WriteLine('{'); w.Indent++;
            w.WriteLine($$"""if (utf8json.Length < VTSAPI.MinimumJSONPacketDataLength) return;""");
            w.WriteLine();
            w.WriteLine($$"""Utf8JsonReader reader = new(utf8json, VTSAPI.JsonReaderOptions);""");

            ReadObject(w, doc.RootElement.EnumerateObject());
            static void ReadObject(IndentedTextWriter w, JsonElement.ObjectEnumerator enumerator, bool isArray = false, bool isObject = false)
            {
                string prefix = isArray || isObject ? "item." : "";
                if (isArray)
                    w.WriteLine($$"""ArrayParsing: while (reader.Read()) // Skips start array token.""");
                else if (isObject)
                    w.WriteLine($$"""ObjectParsing: while (reader.Read()) // Skips start object token.""");
                else
                    w.WriteLine($$"""while (reader.Read())""");

                w.WriteLine('{'); w.Indent++;
                if (isArray)
                {
                    w.WriteLine($$"""switch (reader.TokenType)""");
                    w.WriteLine('{'); w.Indent++;
                    w.WriteLine($$"""case JsonTokenType.EndObject: hits.Push(in hit); hit = default; continue;""");
                    w.WriteLine($$"""case JsonTokenType.EndArray: break ArrayParsing;""");
                    w.WriteLine($$"""case JsonTokenType.PropertyName: break;""");
                    w.WriteLine($$"""default: continue;""");
                    w.Indent--; w.WriteLine('}');
                }
                else if (isObject)
                {
                    w.WriteLine($$"""switch (reader.TokenType)""");
                    w.WriteLine('{'); w.Indent++;
                    w.WriteLine($$"""case JsonTokenType.EndObject: break ObjectParsing;""");
                    w.WriteLine($$"""case JsonTokenType.PropertyName: break;""");
                    w.WriteLine($$"""default: continue;""");
                    w.Indent--; w.WriteLine('}');
                }
                else
                {
                    w.WriteLine($$"""if (reader.TokenType != JsonTokenType.String)""");
                    w.Indent++;
                    w.WriteLine($$"""continue;""");
                    w.Indent--;
                }
                w.WriteLine();

                bool isFirst = true;
                foreach (JsonProperty p in enumerator)
                {
                    string name = CommonGenerator.GetPropertyName(p.Name);
                    if (isFirst) isFirst = false;
                    else w.Write("else ");

                    w.WriteLine($$"""if (reader.ValueTextEquals(VTSAPI.JsonPropertyNames.{{name}}Bytes.Span))""");
                    w.WriteLine('{'); w.Indent++;
                    w.WriteLine($$"""reader.Read();""");
                    switch (p.Value.ValueKind)
                    {
                        case JsonValueKind.Object:
                            ReadObject(w, p.Value.EnumerateObject(), isObject: true);
                            w.WriteLine($$"""TODO: Set item back to source.""");
                            w.WriteLine($$"""reader.Read(); // Skips end object token.""");
                            break;

                        case JsonValueKind.Array:
                            ReadArray(w, p.Value.EnumerateArray());
                            w.WriteLine($$"""TODO: Store collection.""");
                            w.WriteLine($$"""reader.Read(); // Skips end array token.""");
                            break;

                        case JsonValueKind.String:
                            w.WriteLine($$"""{{prefix}}{{name}} = reader.GetString();""");
                            break;

                        case JsonValueKind.Number:
                            if (p.Value.TryGetInt32(out _))
                                w.WriteLine($$"""{{prefix}}{{name}} = reader.GetInt32();""");
                            else
                                w.WriteLine($$"""{{prefix}}{{name}} = reader.GetSingle();""");
                            break;

                        case JsonValueKind.True:
                        case JsonValueKind.False:
                            w.WriteLine($$"""{{prefix}}{{name}} = reader.GetBoolean();""");
                            break;

                        case JsonValueKind.Null:
                        case JsonValueKind.Undefined:
                        default: w.WriteLine($$"""TODO: Implement reading for {{prefix}}{{name}}."""); break;
                    }
                    w.Indent--; w.WriteLine('}');
                }
                w.Indent--; w.WriteLine('}');
            }

            static void ReadArray(IndentedTextWriter w, JsonElement.ArrayEnumerator enumerator)
            {
                foreach (var p in enumerator)
                {
                    switch (p.ValueKind)
                    {
                        case JsonValueKind.Object:
                            ReadObject(w, p.EnumerateObject(), isArray: true);
                            return;

                        case JsonValueKind.Array:
                            ReadArray(w, p.EnumerateArray());
                            w.WriteLine($$"""TODO: Store collection.""");
                            w.WriteLine($$"""reader.Read(); // Skips end array token.""");
                            return;

                        case JsonValueKind.String:
                            w.WriteLine($$"""TODO: Buffer writing.""");
                            w.WriteLine($$"""reader.ReadStringArray(ref w);""");
                            return;

                        case JsonValueKind.Number:
                            w.WriteLine($$"""TODO: Buffer writing.""");
                            if (p.TryGetInt32(out _))
                                w.WriteLine($$"""reader.ReadInt32Array(ref w);""");
                            else
                                w.WriteLine($$"""reader.ReadSingleArray(ref w);""");
                            return;

                        case JsonValueKind.True:
                        case JsonValueKind.False:
                            w.WriteLine($$"""TODO: Buffer writing.""");
                            w.WriteLine($$"""reader.ReadBooleanArray(ref w);""");
                            return;

                        case JsonValueKind.Null:
                        case JsonValueKind.Undefined:
                        default: w.WriteLine($$"""TODO: Implement array reading."""); return;
                    }
                }
                w.WriteLine($$"""// TODO: Generator cannot read token. Implement array reading.""");
            }
            w.Indent--; w.WriteLine('}');

            w.WriteLine();
            w.WriteLine($"""/// <inheritdoc/>""");
            w.WriteLine($"""[MethodImpl(MethodImplOptions.AggressiveInlining)]""");
            w.WriteLine($"""public readonly {cls} Rent() => CopyTo(VTSPool.Rent<{cls}>());""");

            w.WriteLine();
            w.WriteLine($"""/// <inheritdoc/>""");
            w.WriteLine($"""[MethodImpl(MethodImplOptions.AggressiveInlining)]""");
            w.WriteLine($"""public readonly {cls} Preserve() => CopyTo(new());""");

            w.WriteLine();
            w.WriteLine($"""/// <inheritdoc/>""");
            w.WriteLine($"""[MethodImpl(MethodImplOptions.AggressiveInlining)]""");
            w.WriteLine($"""public readonly {cls} CopyTo({cls} value)""");
            w.WriteLine('{'); w.Indent++;
            foreach (var p in doc.RootElement.EnumerateObject())
            {
                string name = CommonGenerator.GetPropertyName(p.Name);
                switch (p.Value.ValueKind)
                {
                    case JsonValueKind.Object:
                        w.WriteLine($$"""TODO: Implement object copying for {{name}}""");
                        break;
                    case JsonValueKind.Array:
                        w.WriteLine($$"""TODO: Implement array copying for {{name}}""");
                        break;

                    case JsonValueKind.String:
                    case JsonValueKind.Number:
                    case JsonValueKind.True:
                    case JsonValueKind.False:
                        w.WriteLine($$"""value.{{name}} = {{name}};""");
                        break;

                    case JsonValueKind.Null:
                        w.WriteLine($$"""TODO: Implement null copying for {{name}}""");
                        break;

                    default: throw new SwitchExpressionException(p.Value.ValueKind);
                }
            }
            w.WriteLine($$"""return value;""");
            w.Indent--; w.WriteLine('}');

            w.WriteLine();
            w.WriteLine($"""/// <inheritdoc/>""");
            w.WriteLine($$"""public void Dispose() { } // TODO: Release unmanaged resources.""");

            CommonGenerator.WriteEqualityBoilerplate(w, doc, str, false);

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
                w.WriteLine($$"""/// <summary>""");
                w.WriteLine($$"""/// """);
                w.WriteLine($$"""/// </summary>""");
                w.WriteLine($$"""[JsonPropertyName(VTSAPI.JsonPropertyNames.{{name}})] """);
                w.WriteLine($$"""public {{CommonGenerator.KindAsString(p.Value.ValueKind, p.Value)}} {{name}} { get; set; }""");
                w.WriteLine();
            }

            w.WriteLine($"""/// <inheritdoc/>""");
            w.WriteLine($"""public override void Reset()""");
            w.WriteLine('{'); w.Indent++;
            foreach (var p in doc.RootElement.EnumerateObject())
            {
                string name = CommonGenerator.GetPropertyName(p.Name);
                switch (p.Value.ValueKind)
                {
                    case JsonValueKind.Object:
                        w.WriteLine($$"""TODO: Implement object resetting for {{name}}""");
                        break;
                    case JsonValueKind.Array:
                        w.WriteLine($$"""TODO: Implement array resetting for {{name}}""");
                        break;

                    case JsonValueKind.String:
                    case JsonValueKind.Number:
                    case JsonValueKind.True:
                    case JsonValueKind.False:
                        w.WriteLine($$"""{{name}} = default;""");
                        break;

                    case JsonValueKind.Null:
                        w.WriteLine($$"""TODO: Implement null resetting for {{name}}""");
                        break;

                    default: throw new SwitchExpressionException(p.Value.ValueKind);
                }
            }
            w.Indent--; w.WriteLine('}');

            w.WriteLine();
            w.WriteLine($"""/// <seealso cref="VTSJsonConstructibleWithAttribute"/>""");
            w.WriteLine($$"""static object JsonConstruct() => VTSPool.Rent<{{cls}}>();""");

            CommonGenerator.WriteEqualityBoilerplate(w, doc, cls, true);

            w.Indent--;
            w.WriteLine('}');

            File.WriteAllText($"{outputDirectory}/{r.Name}.cs", s.ToString());
        }
    }
}
