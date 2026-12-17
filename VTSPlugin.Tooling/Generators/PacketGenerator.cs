using System.CodeDom.Compiler;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using Tomlyn;
using VTSPlugin.Tooling.Requests;

namespace VTSPlugin.Tooling.Generators;

public static class PacketGenerator
{
    static bool LocateInputDirectory(string inputDirectory)
    {
        if (!Directory.Exists(inputDirectory))
        {
            Console.WriteLine($"Cannot locate directory at: {inputDirectory}");
            Input.PressAnyKeyToContinue();
            return false;
        }
        return true;
    }

    static bool LocateInputFile(string inputFilePath)
    {
        if (!File.Exists(inputFilePath))
        {
            Console.WriteLine($"Cannot locate file at: {inputFilePath}");
            Input.PressAnyKeyToContinue();
            return false;
        }
        return true;
    }

    static void LocateSettingsFile(string settingsFilePath)
    {
        Console.WriteLine($"Cannot locate common settings at: {settingsFilePath}");
        Console.WriteLine($"New file will be created instead.");
        File.WriteAllText(settingsFilePath, TomlSerializer.Serialize(CommonSettings.Default));
    }

    static void PrepareOutputDirectory(string outputDirectory)
    {
        if (Directory.Exists(outputDirectory))
        {
            foreach (var file in Directory.GetFiles(outputDirectory, "", SearchOption.AllDirectories))
                File.Delete(file);
            Directory.Delete(outputDirectory);
        }
        else
        {
            Directory.CreateDirectory(outputDirectory);
        }
    }

    static void PrepareOutputFile(string outputFilePath)
    {
        if (File.Exists(outputFilePath))
            File.Delete(outputFilePath);
        else
            Directory.CreateDirectory(Path.GetDirectoryName(outputFilePath) ?? string.Empty);
    }

    public static void GenerateRequests(string inputDirectory, string outputDirectory)
    {
        if (!Input.Approve("You are about to regenerate all request packets.")) return;
        Directory.CreateDirectory(inputDirectory);

        string settingsFile = Path.Combine(inputDirectory, $"Common.toml");
        LocateSettingsFile(settingsFile);

        string inputFile = Path.Combine(inputDirectory, $"Requests.toml");
        if (!LocateInputFile(inputFile)) return;

        outputDirectory = Path.Combine(outputDirectory, "Requests");
        PrepareOutputDirectory(outputDirectory);

        CommonSettings settings;
        List<PacketInfo> requests;
        using (FileStream stream = File.OpenRead(settingsFile))
            settings = TomlSerializer.Deserialize<CommonSettings>(stream) ?? CommonSettings.Default;
        using (FileStream stream = File.OpenRead(inputFile))
            requests = TomlSerializer.Deserialize<PacketInfo.TomlList>(stream)?.Packets ?? [];

        PacketMeta meta = new()
        {
            Usings = settings.Usings ?? [],
            Namespace = settings.Namespace + ".Requests",
            IsNamespaceFileScoped = settings.UseFileScopedNamespace,
            ClassNameFormat = "VTS{name}",
            StructNameFormat = "VTSStruct{name}",
        };
        foreach (var request in requests)
        {
            Generate(in meta, in request, outputDirectory);
        }
    }

    public static void GenerateResponses(string inputDirectory, string outputDirectory)
    {
        if (!Input.Approve("You are about to regenerate all response packets.")) return;
        Directory.CreateDirectory(inputDirectory);

        string settingsFile = Path.Combine(inputDirectory, $"Common.toml");
        LocateSettingsFile(settingsFile);

        string inputFile = Path.Combine(inputDirectory, $"Responses.toml");
        if (!LocateInputFile(inputFile)) return;

        outputDirectory = Path.Combine(outputDirectory, "Responses");
        PrepareOutputDirectory(outputDirectory);

        CommonSettings settings;
        List<PacketInfo> responses;
        using (FileStream stream = File.OpenRead(settingsFile))
            settings = TomlSerializer.Deserialize<CommonSettings>(stream) ?? CommonSettings.Default;
        using (FileStream stream = File.OpenRead(inputFile))
            responses = TomlSerializer.Deserialize<PacketInfo.TomlList>(stream)?.Packets ?? [];

        PacketMeta meta = new()
        {
            Usings = settings.Usings ?? [],
            Namespace = settings.Namespace + ".Responses",
            IsNamespaceFileScoped = settings.UseFileScopedNamespace,
            ClassNameFormat = "VTS{name}",
            StructNameFormat = "VTSStruct{name}",
        };
        foreach (var request in responses)
        {
            Generate(in meta, in request, outputDirectory);
        }
    }

    static void Generate(in PacketMeta meta, in PacketInfo packet, string outputDirectory)
    {
        string cls = meta.ClassNameFormat.Replace(PacketMeta.NameKey, packet.Name);
        string str = meta.StructNameFormat.Replace(PacketMeta.NameKey, packet.Name);
        string clsFile = Path.Combine(outputDirectory, $"{cls}.cs");
        string strFile = Path.Combine(outputDirectory, $"{str}.cs");
        PrepareOutputFile(clsFile);
        PrepareOutputFile(strFile);

        EvaluateCommonMeta(in meta, in packet, cls, out var common);
        using (FileStream fs = File.Open(strFile, FileMode.Create, FileAccess.Write, FileShare.Write))
        {
            using StreamWriter s = new(fs, Encoding.UTF8) { AutoFlush = true };
            GenerateStruct(s, cls, str, in meta, in packet, in common);
            //s.Flush();
        }
        using (FileStream fs = File.Open(clsFile, FileMode.Create, FileAccess.Write, FileShare.Write))
        {
            using StreamWriter s = new(fs, Encoding.UTF8) { AutoFlush = true };
            GenerateClass(s, cls, str, in meta, in packet, in common);
            //s.Flush();
        }
    }

    static void EvaluateCommonMeta(in PacketMeta meta, in PacketInfo packet, string type, out CommonMeta common)
    {
        var doc = JsonDocument.Parse(packet.JsonAPI, VTSAPI.JsonDocumentOptions);
        Dictionary<string, FieldKind> kinds = [];
        ObjectKinds(kinds, in packet, doc.RootElement.EnumerateObject(), type);
        common = new()
        {
            RootDoc = doc,
            KindLookup = kinds,
        };

        static void ObjectKinds(Dictionary<string, FieldKind> kinds, in PacketInfo packet,
            JsonElement.ObjectEnumerator enumerator, string type)
        {
            foreach (var p in enumerator)
            {
                if (p.Value.ValueKind == JsonValueKind.Array)
                {
                    ArrayKinds(kinds, in packet, p, p.Value.EnumerateArray(), type);
                    continue;
                }

                var kind = EvaluateFieldKind(p, in packet, type);
                if (!kinds.TryAdd(p.Name, kind) && kinds[p.Name] != kind)
                {
                    throw new JsonException($"Multiple properties with the same name ({p.Name}) has different field kinds: ({kinds[p.Name]}) and ({kind})");
                }
            }
        }

        static void ArrayKinds(Dictionary<string, FieldKind> kinds, in PacketInfo packet, JsonProperty p, JsonElement.ArrayEnumerator enumerator, string type)
        {
            foreach (var item in enumerator)
            {
                if (item.ValueKind == JsonValueKind.Array)
                {
                    throw new NotSupportedException($"Nested array fields are not supported yet. Type: {type}");
                }
                else if (item.ValueKind == JsonValueKind.Object)
                {
                    ObjectKinds(kinds, in packet, item.EnumerateObject(), type);
                }
                else if (item.ValueKind == JsonValueKind.Null)
                {
                    throw new JsonException($"Cannot resolve array item type of field ({p.Name}) in JsonAPI for type ({type}).");
                }
                else
                {
                    var kind = EvaluateFieldKind(p, in packet, type);
                    if (!kinds.TryAdd(p.Name, kind) && kinds[p.Name] != kind)
                    {
                        throw new JsonException($"Multiple properties with the same name ({p.Name}) has different field kinds: ({kinds[p.Name]}) and ({kind})");
                    }
                }
            }
        }
    }

    static void GenerateStruct(StreamWriter s, string cls, string str, in PacketMeta meta, in PacketInfo packet, in CommonMeta common)
    {
        using IndentedTextWriter w = new(s, "    ");
        WriteUsingsAndNamespace(w, in meta);
        w.WriteLine($$"""/// <inheritdoc cref="{{cls}}"/>""");
        w.WriteLine($$"""public struct {{str}} : IEquatable<{{str}}>, IVTSPreservable<{{cls}}>, IVTSJsonSerializable, IDisposable""");
        w.ScopeLine();
        StructGenerators.WriteTopLevelFields(w, cls, str, in meta, in packet, in common);
        Generators.WriteVTSJsonDeserializerMethod(w, str, isClass: false, in meta, in packet, in common);
        Generators.WriteVTSJsonSerializerMethod(w, str, in meta, in packet, in common);
        StructGenerators.WritePreserveMethods(w, cls, str, in meta, in packet, in common);
        CommonGenerator.WriteEqualityBoilerplate(w, common.RootDoc, str, isClass: false);

        w.UnScopeLine();
        WriteNamespaceEnd(w, in meta);
    }

    static void GenerateClass(StreamWriter s, string cls, string str, in PacketMeta meta, in PacketInfo packet, in CommonMeta common)
    {
        using IndentedTextWriter w = new(s, "    ");
        WriteUsingsAndNamespace(w, in meta);
        w.WriteLine($$"""/// <summary>""");
        w.WriteLine($$"""/// """);
        w.WriteLine($$"""/// </summary>""");
        w.WriteLine($$"""/// <remarks>""");
        if (packet.IsBeta)
            w.WriteLine($$"""/// <para><b>[BETA]</b> Only available in VTube Studio's public beta branch!</para>""");
        w.WriteLine($$"""/// API guide: {{packet.DocsLink}}""");
        w.WriteLine($$"""/// </remarks>""");
        w.WriteLine($$"""[VTSJsonConstructibleWith(nameof(JsonConstruct))]""");
        w.WriteLine($$"""public sealed class {{cls}} : VTSPacketData, IEquatable<{{cls}}>, IVTSJsonSerializable, IVTSJsonDeserializable, IVTSPoolable, IDisposable""");
        w.ScopeLine();
        ClassGenerators.WriteTopLevelFields(w, cls, in meta, in packet, in common);
        Generators.WriteVTSJsonDeserializerMethod(w, cls, isClass: true, in meta, in packet, in common);
        Generators.WriteVTSJsonSerializerMethod(w, cls, in meta, in packet, in common);
        CommonGenerator.WriteEqualityBoilerplate(w, common.RootDoc, cls, isClass: true);

        // Json construct.
        // Dispose by returning to the pool.
        w.UnScopeLine();
        WriteNamespaceEnd(w, in meta);
    }

    static void WriteUsingsAndNamespace(IndentedTextWriter w, in PacketMeta meta)
    {
        if (meta.Usings?.Length > 0)
        {
            foreach (var u in meta.Usings)
                w.WriteLine($"using {u};");
            w.WriteLine();
        }

        if (meta.Namespace is not null)
        {
            if (meta.IsNamespaceFileScoped)
            {
                w.WriteLine($"namespace {meta.Namespace};");
                w.WriteLine();
            }
            else
            {
                w.WriteLine($"namespace {meta.Namespace}");
                w.ScopeLine();
            }
        }
    }

    static void WriteNamespaceEnd(IndentedTextWriter w, in PacketMeta meta)
    {
        if (meta.Namespace is not null && !meta.IsNamespaceFileScoped)
        {
            w.UnScopeLine();
        }
    }

    // TODO: Resolve by path instead of a name, in case of a name conflict.
    static FieldKind GetFieldKind(JsonProperty property, in PacketInfo packet, in CommonMeta common, string type)
    {
        if (common.KindLookup.TryGetValue(property.Name, out FieldKind kind))
            return kind;

        return EvaluateFieldKind(property, in packet, type);
    }

    static FieldKind EvaluateFieldKind(JsonProperty property, in PacketInfo packet, string type)
    {
        if (packet.TypeTable?.TryGetValue(property.Name, out string? name) == true && name is not null)
        {
            return new() { Type = name.Replace("[]", ""), IsArray = name.Contains("[]") };
        }

        return new()
        {
            Type = property.Value.ValueKind switch
            {
                JsonValueKind.Object => ResolveObjectType(property, in packet, type),
                JsonValueKind.Array => ResolveArrayType(property, type),
                JsonValueKind.String => "string?",
                JsonValueKind.Number => property.Value.TryGetInt32(out _) ? "int" : "float",
                JsonValueKind.True => "bool",
                JsonValueKind.False => "bool",
                _ => throw new JsonException($"Cannot resolve ambiguity of field ({property.Name}) in JsonAPI for type ({type})."),
            },
            IsArray = property.Value.ValueKind == JsonValueKind.Array
        };
    }

    static string ResolveArrayType(JsonProperty property, string type)
    {
        foreach (var value in property.Value.EnumerateArray())
        {
            return value.ValueKind switch
            {
                JsonValueKind.Object => throw new JsonException($"Cannot resolve array object type of field ({property.Name}) in JsonAPI for type ({type})."),
                JsonValueKind.Array => throw new NotSupportedException($"Arrays in Arrays are pending support."),
                JsonValueKind.String => "string?",
                JsonValueKind.Number => value.TryGetInt32(out _) ? "int" : "float",
                JsonValueKind.True => "bool",
                JsonValueKind.False => "bool",
                _ => throw new JsonException($"Cannot resolve array item type of field ({property.Name}) in JsonAPI for type ({type})."),
            };
        }
        throw new JsonException($"Cannot resolve array item type of field ({property.Name}) in JsonAPI for type ({type}).");
    }

    static string ResolveObjectType(JsonProperty property, in PacketInfo packet, string type)
    {
        throw new NotImplementedException($"Object resolution is not supported yet. Type: {type}");
    }

    static class Generators
    {
        // TODO: Implement as Deserialize method in classes instead, because otherwise each deserialization will instantiate new instance.
        public static void WriteVTSJsonDeserializerMethod
            (IndentedTextWriter w, string type, bool isClass, in PacketMeta meta, in PacketInfo packet, in CommonMeta common)
        {
            if (isClass)
            {
                w.WriteLine($$"""/// <inheritdoc/>""");
                w.WriteLine($$"""public void Deserialize(ReadOnlySpan<byte> utf8json)""");
                w.ScopeLine();
                w.WriteLine($$"""/// Note: Yes, this results in Reset being called twice.""");
                w.WriteLine($$"""/// (1) when you return instance to VTSPool.""");
                w.WriteLine($$"""/// (2) when you then Rent it, and Deserialize into it again.""");
                w.WriteLine($$"""/// Note: No, we wont be split it into two separate Release and Reset methods for a time being.""");
                w.WriteLine($$"""/// This will make system very fragile and API excessively verbose.""");
                w.WriteLine($$"""Reset();""");
                w.WriteLine();
            }
            else
            {
                w.WriteLine($$"""/// <summary>""");
                w.WriteLine($$"""/// Constructor for deserializing {{type}} from raw <paramref name="utf8json"/> bytes.""");
                w.WriteLine($$"""/// </summary>""");
                w.WriteLine($$"""public {{type}}(ReadOnlySpan<byte> utf8json)""");
                w.ScopeLine();
            }
            w.WriteLine($$"""if (utf8json.Length < {{nameof(VTSAPI)}}.{{nameof(VTSAPI.MinimumJSONPacketDataLength)}}) return;""");
            w.WriteLine();

            // Caches all the spans, needed for iteration.
            //w.WriteLine($$"""// Span construction is expensive when done frequently, so we do it ahead of time.""");
            //foreach (var p in common.RootDoc.RootElement.EnumerateObject().SelectMany<JsonProperty, JsonProperty>(static p =>
            //{
            //    return p.Value.ValueKind == JsonValueKind.Object ? p.Value.EnumerateObject() : [p];
            //}).DistinctBy(static p => p.Name))
            //{
            //    string name = CommonGenerator.GetPropertyName(p.Name);
            //    w.WriteLine($$"""var {{name}}Bytes = VTS.JsonPropertyNames.{{name}}Bytes.Span;""");
            //}
            //w.WriteLine();

            // TODO: Add buffer writers.
            // TODO: Write to lists instead in regular packets.
            w.WriteLine($$"""Utf8JsonReader reader = new(utf8json, {{nameof(VTSAPI)}}.{{nameof(VTSAPI.JsonReaderOptions)}});""");
            WriteObjectReader(w, in meta, in packet, in common, common.RootDoc.RootElement.EnumerateObject(), isClass);

            w.UnScopeLine();
            w.WriteLine();
        }

        static void WriteObjectReader(IndentedTextWriter w, in PacketMeta meta, in PacketInfo packet, in CommonMeta common,
            JsonElement.ObjectEnumerator enumerator, bool isClass, bool isArray = false, bool isObject = false, JsonProperty owner = default)
        {
            string prefix = isArray || isObject ? "item." : "";
            if (isArray)
            {
                w.WriteLine($$"""ArrayParsing: while (reader.Read())""");
            }
            else if (isObject)
            {
                FieldKind kind = GetFieldKind(owner, in packet, in common, string.Empty);
                w.WriteLine($$"""{{kind.Type}} item = default;""");
                w.WriteLine($$"""ObjectParsing: while (reader.Read())""");
            }
            else
            {
                w.WriteLine($$"""while (reader.Read())""");
            }

            w.ScopeLine();
            if (isArray)
            {
                // TODO: Add list support for class writing.
                w.WriteLine($$"""switch (reader.TokenType)""");
                w.ScopeLine();
                if (isClass)
                {
                    string n = CommonGenerator.GetPropertyName(owner.Name);
                    w.WriteLine($$"""case JsonTokenType.EndObject: {{n}} ??= []; {{n}}.Add(item); item = default; continue;""");
                }
                else
                {
                    w.WriteLine($$"""case JsonTokenType.EndObject: items.Push(in item); item = default; continue; // TODO: Change items type.""");
                }
                w.WriteLine($$"""case JsonTokenType.EndArray: break ArrayParsing;""");
                w.WriteLine($$"""case JsonTokenType.PropertyName: break;""");
                w.WriteLine($$"""case JsonTokenType.Null: break ArrayParsing;""");
                w.WriteLine($$"""default: continue;""");
                w.UnScopeLine();
            }
            else if (isObject)
            {
                w.WriteLine($$"""switch (reader.TokenType)""");
                w.ScopeLine();
                w.WriteLine($$"""case JsonTokenType.EndObject: break ObjectParsing;""");
                w.WriteLine($$"""case JsonTokenType.PropertyName: break;""");
                w.WriteLine($$"""case JsonTokenType.Null: break ArrayParsing;""");
                w.WriteLine($$"""default: continue;""");
                w.UnScopeLine();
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

                w.WriteLine($$"""if (reader.ValueTextEquals("{{p.Name}}"u8))""");
                w.ScopeLine();
                switch (p.Value.ValueKind)
                {
                    case JsonValueKind.Object:
                        WriteObjectReader(w, in meta, in packet, in common, p.Value.EnumerateObject(), isClass, isObject: true, owner: p);
                        w.WriteLine($$"""// TODO: Set item back to source.""");
                        w.WriteLine($$"""reader.Read();""");
                        break;

                    case JsonValueKind.Array:
                        WriteArrayReader(w, in meta, in packet, in common, p.Value.EnumerateArray(), isClass, p);
                        w.WriteLine($$"""// TODO: Store collection.""");
                        w.WriteLine($$"""reader.Read();""");
                        break;

                    case JsonValueKind.String:
                        w.WriteLine($$"""reader.Read();""");

                        w.WriteLine($$"""{{prefix}}{{name}} = reader.GetString();""");
                        break;

                    case JsonValueKind.Number:
                        w.WriteLine($$"""reader.Read();""");
                        if (p.Value.TryGetInt32(out _))
                            w.WriteLine($$"""{{prefix}}{{name}} = reader.GetInt32();""");
                        else
                            w.WriteLine($$"""{{prefix}}{{name}} = reader.GetSingle();""");
                        break;

                    case JsonValueKind.True:
                    case JsonValueKind.False:
                        w.WriteLine($$"""reader.Read();""");
                        w.WriteLine($$"""{{prefix}}{{name}} = reader.GetBoolean();""");
                        break;

                    case JsonValueKind.Null:
                    case JsonValueKind.Undefined:
                    default:
                        w.WriteLine($$"""reader.Read();""");
                        w.WriteLine($$"""// TODO: Implement reading for {{prefix}}{{name}}.""");
                        break;
                }
                w.UnScopeLine();
            }
            w.UnScopeLine();
        }

        static void WriteArrayReader(IndentedTextWriter w, in PacketMeta meta, in PacketInfo packet, in CommonMeta common,
            JsonElement.ArrayEnumerator enumerator, bool isClass, JsonProperty owner)
        {
            foreach (var p in enumerator)
            {
                switch (p.ValueKind)
                {
                    case JsonValueKind.Object:
                        WriteObjectReader(w, in meta, in packet, in common, p.EnumerateObject(), isClass, isArray: true, owner: owner);
                        return;

                    case JsonValueKind.Array:
                        WriteArrayReader(w, in meta, in packet, in common, p.EnumerateArray(), isClass, owner);
                        w.WriteLine($$"""// TODO: Store collection.""");
                        w.WriteLine($$"""reader.Read(); // Skips end array token.""");
                        return;

                    case JsonValueKind.String:
                        w.WriteLine($$"""// TODO: Buffer writing.""");
                        w.WriteLine($$"""reader.ReadStringArray(ref w);""");
                        return;

                    case JsonValueKind.Number:
                        w.WriteLine($$"""// TODO: Buffer writing.""");
                        if (p.TryGetInt32(out _))
                            w.WriteLine($$"""reader.ReadInt32Array(ref w);""");
                        else
                            w.WriteLine($$"""reader.ReadSingleArray(ref w);""");
                        return;

                    case JsonValueKind.True:
                    case JsonValueKind.False:
                        w.WriteLine($$"""// TODO: Buffer writing.""");
                        w.WriteLine($$"""reader.ReadBooleanArray(ref w);""");
                        return;

                    case JsonValueKind.Null:
                    case JsonValueKind.Undefined:
                    default: w.WriteLine($$"""// TODO: Implement array reading."""); return;
                }
            }
            w.WriteLine($$"""// TODO: Generator cannot read token. Implement array reading.""");
        }

        /// <seealso cref="IVTSJsonSerializable"/>
        public static void WriteVTSJsonSerializerMethod(IndentedTextWriter w, string type, in PacketMeta meta, in PacketInfo packet, in CommonMeta common)
        {
            w.WriteLine($$"""/// <inheritdoc/>""");
            w.WriteLine($$"""public void Serialize(Utf8JsonWriter writer)""");
            w.ScopeLine();

            w.UnScopeLine();
            w.WriteLine();
        }
    }

    static class StructGenerators
    {
        public static void WriteTopLevelFields(IndentedTextWriter w, string cls, string str, in PacketMeta meta, in PacketInfo packet, in CommonMeta common)
        {
            foreach (var p in common.RootDoc.RootElement.EnumerateObject())
            {
                string name = CommonGenerator.GetPropertyName(p.Name);
                FieldKind kind = GetFieldKind(p, in packet, in common, str);
                w.WriteLine($$"""/// <inheritdoc cref="{{cls}}.{{name}}"/>""");
                w.Write($$"""[JsonPropertyName("{{p.Name}}")] """);
                if (kind.IsArray)
                    w.WriteLine($$"""public ReadOnlySpan<{{kind.Type}}> {{name}} => m_Buffer.Span[m_{{name}}Range]; // TODO: Implement buffer range reading.""");
                else
                    w.WriteLine($$"""public {{kind}} {{name}} { get; set; }""");
                w.WriteLine();
            }
        }

        public static void WritePreserveMethods(IndentedTextWriter w, string cls, string str, in PacketMeta meta, in PacketInfo packet, in CommonMeta common)
        {
            w.WriteLine($$"""/// <inheritdoc/>""");
            w.WriteLine($$"""[MethodImpl(MethodImplOptions.AggressiveInlining)]""");
            w.WriteLine($$"""public readonly {{cls}} Rent() => CopyTo(VTSPool.Rent<{{cls}}>());""");

            w.WriteLine();
            w.WriteLine($$"""/// <inheritdoc/>""");
            w.WriteLine($"""[MethodImpl(MethodImplOptions.AggressiveInlining)]""");
            w.WriteLine($$"""public readonly {{cls}} Preserve() => CopyTo(new());""");

            w.WriteLine();
            w.WriteLine($$"""/// <inheritdoc/>""");
            w.WriteLine($$"""[MethodImpl(MethodImplOptions.AggressiveInlining)]""");
            w.WriteLine($$"""public readonly {{cls}} CopyTo({{cls}} value)""");
            w.ScopeLine();
            foreach (var p in common.RootDoc.RootElement.EnumerateObject())
            {
                string name = CommonGenerator.GetPropertyName(p.Name);
                FieldKind kind = GetFieldKind(p, in packet, in common, str);
                switch (p.Value.ValueKind)
                {
                    case JsonValueKind.Object:
                        if (kind.Type.EndsWith('?')) // If reference type.
                            w.WriteLine($$"""// TODO: Review object copying for {{name}}""");
                        // TODO: Analyze whether type used in a struct and a class are the same types via common meta.
                        goto case JsonValueKind.String;

                    case JsonValueKind.Array:
                        w.WriteLine($$"""value.{{name}} ??= [];""");
                        w.WriteLine($$"""value.{{name}}.AddRange({{name}});""");
                        break;

                    case JsonValueKind.String:
                    case JsonValueKind.Number:
                    case JsonValueKind.True:
                    case JsonValueKind.False:
                        w.WriteLine($$"""value.{{name}} = {{name}};""");
                        break;

                    case JsonValueKind.Null:
                        if (kind.IsArray)
                        {
                            w.WriteLine($$"""value.{{name}} ??= [];""");
                            w.WriteLine($$"""value.{{name}}.AddRange({{name}});""");
                        }

                        // TODO: Analyze whether type used in a struct and a class are the same types via common meta.
                        goto case JsonValueKind.String;

                    default: throw new SwitchExpressionException(p.Value.ValueKind);
                }
            }
            w.WriteLine($$"""return value;""");
            w.UnScopeLine();
            w.WriteLine();
        }
    }

    static class ClassGenerators
    {
        public static void WriteTopLevelFields(IndentedTextWriter w, string cls, in PacketMeta meta, in PacketInfo packet, in CommonMeta common)
        {
            foreach (var p in common.RootDoc.RootElement.EnumerateObject())
            {
                string name = CommonGenerator.GetPropertyName(p.Name);
                FieldKind kind = GetFieldKind(p, in packet, in common, cls);
                w.WriteLine($$"""/// <summary>""");
                w.WriteLine($$"""/// """);
                w.WriteLine($$"""/// </summary>""");
                w.Write($$"""[JsonPropertyName("{{p.Name}}")] """);
                if (kind.IsArray)
                    w.WriteLine($$"""public List<{{kind.Type}}>? {{name}} { get; set; }""");
                else
                    w.WriteLine($$"""public {{kind}} {{name}} { get; set; }""");
                w.WriteLine();
            }
        }
    }
}
