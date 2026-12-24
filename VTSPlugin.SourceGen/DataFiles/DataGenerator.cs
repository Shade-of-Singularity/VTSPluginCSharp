using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
using System.CodeDom.Compiler;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Tomlyn;

namespace VTSPlugin.SourceGen.DataFiles;

/// <summary>
/// Generates all data types, requests, responses, event configs and events procedurally.
/// </summary>
/// <remarks>
/// Workflow is split into stages:
/// <para>
/// 1. Read all input data.
/// 2. Resolve all data types in JSON API.
///     1. Make sure there is no name conflicts.
///     2. Make sure that all property types are identified in all objects.
/// 3. Generate packet data (serializer, deserializer, equality, etc) for all data files.
///     1. Use [i.hashing] array to identify fields, which should be used for hashing.
///     2. Use [i.equality] array to identify fields, which should be used for equality comparison.
/// 4. Output source code into the project.
/// </remarks>
[Generator]
public sealed class DataGenerator : IIncrementalGenerator
{
    static readonly TomlSerializerOptions TomlOptions = new();
    static readonly JsonDocumentOptions DocumentOptions = new() { AllowTrailingCommas = true };
    const string EverythingToken = "*";
    const string TypeReplaceKey = "{0}";
    const string PropertyNameReplaceKey = "{1}";
    const string UTF8JsonPropertyNameReplaceKey = "{2}";

    //static PacketDataGenerator() => DependencyResolver.Install();
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var provider = context.AdditionalTextsProvider.Where(
            static (t) => t.Path.EndsWith(".toml", StringComparison.OrdinalIgnoreCase));
        context.RegisterSourceOutput(provider.Collect(), Generate);
    }

    // Note: 42XX - is a packet source gen prefix.
    static readonly DiagnosticDescriptor SourceGenException = new("VP4000",
        $"{nameof(VTSPlugin)} source gen exception",
        $"{nameof(VTSPlugin)} source gen exception, Exception: {{0}}",
        "VTSPlugin.SourceGen", DiagnosticSeverity.Error, true);

    //static readonly DiagnosticDescriptor SourceGenDefinitionNotFound = new("VP4001",
    //    $"{SourceGenDefinition.FileName} not found",
    //    $"{SourceGenDefinition.FileName} not found",
    //    "VTSPlugin.SourceGen", DiagnosticSeverity.Error, true);

    //static readonly DiagnosticDescriptor SourceGenDefinitionIsEmpty = new("VP4002",
    //    $"{SourceGenDefinition.FileName} is empty",
    //    $"{SourceGenDefinition.FileName} is empty",
    //    "VTSPlugin.SourceGen", DiagnosticSeverity.Error, true);

    static readonly DiagnosticDescriptor SourceGenDefinitionDeserializationException = new("VP4003",
        $"{SourceGenDefinition.FileName} were unable to deserialize",
        $"{SourceGenDefinition.FileName} were unable to deserialize, Exception: {{0}}",
        "VTSPlugin.SourceGen", DiagnosticSeverity.Error, true);

    static bool TryGetSourceGen
        (SourceProductionContext ctx, ImmutableArray<AdditionalText> texts,
        [MaybeNullWhen(false)] out SourceGenDefinition definition, [MaybeNullWhen(false)] out AdditionalText source)
    {
        source = texts.FirstOrDefault(static t => t.Path.EndsWith(SourceGenDefinition.FileName, StringComparison.OrdinalIgnoreCase));
        if (source is null)
        {
            //ctx.ReportDiagnostic(Diagnostic.Create(
            //    SourceGenDefinitionNotFound,
            //    Location.None));
            definition = null;
            return false;
        }

        var sourceText = source.GetText()?.ToString();
        if (sourceText is null)
        {
            //ctx.ReportDiagnostic(Diagnostic.Create(
            //    SourceGenDefinitionIsEmpty,
            //    Location.Create(source.Path, default, default)));
            definition = null;
            return false;
        }

        try
        {
            definition = TomlSerializer.Deserialize<SourceGenDefinition>(sourceText)
                ?? throw new NullReferenceException("Deserialized into null!");

            if (definition.PacketGeneratorSettings is { Kinds: not null } settings)
            {
                // Specifies data kinds for ease of use.
                foreach (var pair in settings.Kinds)
                {
                    if (!Enum.TryParse(pair.Key, ignoreCase: true, out DataKind k))
                        throw new TomlException($"Cannot parse '{pair.Key}' to '{nameof(DataKind)}'!");
                    pair.Value.Kind = k;
                }
            }
        }
        catch (Exception ex)
        {
            ctx.ReportDiagnostic(Diagnostic.Create(
                SourceGenDefinitionDeserializationException,
                Location.Create(source.Path, default, default),
                Path.GetFileName(source.Path), $"{ex.GetType().Name}: {ex.Message}"));
            definition = null;
            return false;
        }

        return true;
    }

    //static readonly DiagnosticDescriptor DataGeneratorSettingsMissing = new("VP4010",
    //    $"Data file generator settings are not defined in {SourceGenDefinition.FileName}",
    //    $"Data file generator settings are not defined in {SourceGenDefinition.FileName}",
    //    "VTSPlugin.SourceGen.DataFiles", DiagnosticSeverity.Error, true);

    static readonly DiagnosticDescriptor DataGeneratorSettingsLackingKinds = new("VP4011",
        $"Data file generator settings lacks a data kind entry",
        $"Data file generator settings lacks a data kind entry, Data kind: {{0}}",
        "VTSPlugin.SourceGen.DataFiles", DiagnosticSeverity.Error, true);

    static readonly DiagnosticDescriptor DataDeserializationFailed = new("VP4030",
        "Data file deserialization failed",
        "Data file deserialization failed: {0}",
        "VTSPlugin.SourceGen.DataFiles", DiagnosticSeverity.Error, true);

    static readonly DiagnosticDescriptor DataNameMissing = new("VP4031",
        "Data file is missing a name",
        "Data file is missing a name, File: {0}",
        "VTSPlugin.SourceGen.DataFiles", DiagnosticSeverity.Error, true);

    static readonly DiagnosticDescriptor DataDuplicateFound = new("VP4032",
        "Duplicate Data file found",
        "Duplicate Data file found: {0}",
        "VTSPlugin.SourceGen.DataFiles", DiagnosticSeverity.Error, true);

    static readonly DiagnosticDescriptor DataJsonAPIUnknownPropertyType = new("VP4033",
        "Data Json API has property of an unknown type",
        "Data Json API has property of an unknown type, Data: {0}  Property: {1}",
        "VTSPlugin.SourceGen.DataFiles", DiagnosticSeverity.Error, true);

    static readonly DiagnosticDescriptor DataJsonSchemaException = new("VP4034",
        "Data Json API is invalid",
        "Data Json API is invalid, Exception: {0}",
        "VTSPlugin.SourceGen.DataFiles", DiagnosticSeverity.Error, true);

    static readonly DiagnosticDescriptor DataArrayOfArraysNotSupported = new("VP4035",
        "Data Json API array of arrays is not supported",
        "Data Json API array of arrays is not supported, Data: {0}  Property: {1}",
        "VTSPlugin.SourceGen.DataFiles", DiagnosticSeverity.Error, true);

    static readonly DiagnosticDescriptor DataInvalidArrayDefaultValue = new("VP4036",
        "Data Json API default array value can only be 'null' or '[]'",
        "Data Json API default array value can only be 'null' or '[]', Data: {0}  Property: {1}",
        "VTSPlugin.SourceGen.DataFiles", DiagnosticSeverity.Error, true);

    static readonly DiagnosticDescriptor DataInvalidObjectDefaultValue = new("VP4037",
        "Data Json API objects should not explicitly define a default type",
        "Data Json API objects should not explicitly define a default type, Data: {0}  Property: {1}",
        "VTSPlugin.SourceGen.DataFiles", DiagnosticSeverity.Error, true);

    //static readonly DiagnosticDescriptor DataKindSlimNotSupported = new("VP4038",
    //    "Slim data kind is not supported as of this version",
    //    "Slim data kind is not supported as of this version. Data: {0}",
    //    "VTSPlugin.SourceGen.DataFiles", DiagnosticSeverity.Error, true);

    static readonly DiagnosticDescriptor CustomTypeShouldDefineReaderAndWriter = new("VP4039",
        "Custom string properties should also define a reader and a writer",
        "Custom string properties should also define a reader and a writer, Data: {0}  Property: {1}",
        "VTSPlugin.SourceGen.DataFiles", DiagnosticSeverity.Error, true);

    static readonly DiagnosticDescriptor DataUndefinedEqualityJsonAPIPropertyName = new("VP4040",
        "Data has an equality property, which is not defined in Json API",
        "Data has an equality property, which is not defined in Json API, Data: {0}  Property: {1}",
        "VTSPlugin.SourceGen.DataFiles", DiagnosticSeverity.Error, true);

    static readonly DiagnosticDescriptor DataUndefinedHashingJsonAPIPropertyName = new("VP4041",
        "Data has a hashing property, which is not defined in Json API",
        "Data has a hashing property, which is not defined in Json API, Data: {0}  Property: {1}",
        "VTSPlugin.SourceGen.DataFiles", DiagnosticSeverity.Error, true);

    static string[] SplitEntries(string file)
    {
        var stack = RentStack<string>.Get(128);
        int lastIndex = 0, index;
        int lastLineStart = 0;
        while ((index = file.IndexOf("[[i]]", lastIndex + 1)) != -1)
        {
            int lineStart = MoveToLineStart(file, index);
            if (file[lineStart] != '#') // Doesn't start from comment.
            {
                if (lastLineStart < lineStart)
                    stack.Push(file[lastLineStart..lineStart]);
            }
            lastIndex = index;
            lastLineStart = lineStart;
        }
        if (file[lastLineStart] != '#')
            stack.Push(file[lastLineStart..]); // Puts the rest as a last entry.
        var result = stack.ToArray();
        stack.Dispose();
        return result;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        static int MoveToLineStart(string file, int index)
        {
            while (index > 0)
            {
                switch (file[index - 1])
                {
                    case '\r' or '\n': return index;
                    default: index--; continue;
                }
            }
            return index;
        }

        //[MethodImpl(MethodImplOptions.AggressiveInlining)]
        //static bool IsStartsFromComment(string file, int start)
        //{
        //    const int IterationLimit = 512;
        //    int minimum = Math.Max(0, start - IterationLimit);
        //    for (int i = start - 1; i >= minimum; i--)
        //    {
        //        switch (file[i])
        //        {
        //            case '#': return true;
        //            case ' ': continue;
        //            default: return false;
        //        }
        //    }
        //    return false;
        //}
    }

    static bool ReadDataFiles(SourceProductionContext ctx, AdditionalText text, scoped ref RentStack<DataInfo> packets)
    {
        var file = text.GetText()?.ToString();
        if (file is null || string.IsNullOrWhiteSpace(file)) // File is empty. Ignore.
            return true;

        var entries = SplitEntries(file);
        for (int i = 0; i < entries.Length; i++)
        {
            string entry = entries[i] ?? throw new NullReferenceException($"{nameof(entry)} is null");
            ExtendedLocationContext etx = new(ctx, file, entries, i, text);
            try
            {
                // Uses list, because all our keys have an 'i.' prefix.
                // In the future, we might reformat entries in a temporary array instead, if it offers better performance.
                var array = TomlSerializer.Deserialize<DataInfo.Array>(entry).Packets ?? [];
                if (array.Length == 0)
                    continue; // Happens if file starts from a comment.
                if (array.Length != 1)
                    throw new InvalidDataException($"Found ({array.Length}) data files in one entry instead of expected 1!");

                var data = array[0];
                if (data.TypeName is null)
                {
                    etx.ReportDiagnostic(DataNameMissing, entry.Replace('\r', ' ').Replace('\n', ' '));
                    // Early exit, because other diagnostics require the name.
                    continue;
                }

                bool invalid = false;

                // Makes sure 'slim' data kind is not used by anyone for now.
                //if (info.Kinds is not null)
                //{
                //    if (info.Kinds.Any(static p => p.Value == DataKind.Slim))
                //    {
                //        invalid = true;
                //        ctx.ReportDiagnostic(
                //            Diagnostic.Create(DataKindSlimNotSupported,
                //            EvaluateLocation(file, entries, i, text),
                //            info.Name));
                //    }
                //}

                //if (info.Types is not null)
                //{
                //    foreach (var pair in info.Types)
                //    {
                //        var name = pair.Key;
                //        var prop = pair.Value;
                //        if (prop.Optional)
                //    }
                //}

                // Validates JSON and looks for unknown types.
                if (data.JsonAPI is not null)
                {
                    try
                    {
                        JsonDocument doc = JsonDocument.Parse(data.JsonAPI, DocumentOptions);
                        foreach (var p in doc.RootElement.EnumerateObject())
                        {
                            Analyze(new(ctx, file, entries, i, text), data, p);
                        }
                    }
                    catch (JsonException ex)
                    {
                        invalid = true;
                        etx.ReportDiagnostic(DataJsonSchemaException, $"{ex.GetType().Name}: {ex.Message}");
                    }
                }

                // Locates missing equality properties.
                if (data.Equality is { Length: > 0 } equality)
                {
                    foreach (var e in equality)
                    {
                        if (e == EverythingToken) continue;
                        if (data.Types?.ContainsKey(e) != true)
                        {
                            invalid = true;
                            etx.ReportDiagnostic(DataUndefinedEqualityJsonAPIPropertyName, data.TypeName, e);
                        }
                    }
                }

                // Locates missing hashing properties.
                if (data.Hashing is { Length: > 0 } hashing)
                {
                    foreach (var e in hashing)
                    {
                        if (e == EverythingToken) continue;
                        if (data.Types?.ContainsKey(e) != true)
                        {
                            invalid = true;
                            etx.ReportDiagnostic(DataUndefinedHashingJsonAPIPropertyName, data.TypeName, e);
                        }
                    }
                }

                if (invalid) continue;

                // Duplicate detection.
                foreach (var item in packets.AsSpan())
                {
                    if (DataInfoEqualityComparer.Instance.Equals(data, item))
                    {
                        invalid = true;
                        etx.ReportDiagnostic(DataDuplicateFound, data.TypeName);
                        break;
                    }
                }

                packets.Push(in data);
            }
            catch (TomlException ex)
            {
                // TODO: Scope exception to a specific position in a file instead of relative one.
                // TODO: Remove empty spaces in JsonAPI.
                string datafile = entry.Replace('\r', ' ').Replace('\n', ' ');
                etx.ReportDiagnostic(DataDeserializationFailed,
                    $"{ex.GetType()}: {ex.Message} Data File: {datafile}");
            }
        }
        return true;
    }

    static bool Analyze(ExtendedLocationContext ctx, DataInfo data, JsonProperty p) => p.Value.ValueKind switch
    {
        JsonValueKind.Null => AnalyzeNull(ctx, data, p),
        JsonValueKind.Object => AnalyzeObject(ctx, data, p),
        JsonValueKind.Array => AnalyzeArray(ctx, data, p),
        JsonValueKind.String => AnalyzeString(ctx, data, p),
        JsonValueKind.Number => AnalyzeNumber(ctx, data, p),
        JsonValueKind.True or JsonValueKind.False => AnalyzeBoolean(ctx, data, p),
        _ => false,
    };

    static bool AnalyzeNull(ExtendedLocationContext ctx, DataInfo data, JsonProperty p)
    {
        if (data.Types?.TryGetValue(p.Name, out var i) == true)
        {
            if (i.Type is not null && i.Reader is not null && i.Writer is not null)
            {
                i.Name = GetPropertyName(p.Name);
                return true;
            }

            ctx.ReportDiagnostic(CustomTypeShouldDefineReaderAndWriter, data.TypeName, p.Name);
            return false;
        }

        ctx.ReportDiagnostic(DataJsonAPIUnknownPropertyType, data.TypeName, p.Name);
        return false;
    }

    static bool AnalyzeObject(ExtendedLocationContext ctx, DataInfo data, JsonProperty p)
    {
        if (data.Types?.TryGetValue(p.Name, out var i) == true && i.Type is not null)
        {
            // Custom deserializers are always allowed.
            if (i.Reader is not null || i.Writer is not null)
            {
                if (i.Reader is null || i.Writer is null)
                {
                    ctx.ReportDiagnostic(CustomTypeShouldDefineReaderAndWriter, data.TypeName, p.Name);
                    return false;
                }
                i.Name = GetPropertyName(p.Name);
                return true;
            }

            i.Name = GetPropertyName(p.Name);
            i.Reader = $"GetObject<{TypeReplaceKey}>()";
            i.Writer = $"WriteObject({UTF8JsonPropertyNameReplaceKey}, {PropertyNameReplaceKey})";
            return true;
        }

        ctx.ReportDiagnostic(DataJsonAPIUnknownPropertyType, data.TypeName, p.Name);
        return false;
    }

    static bool AnalyzeArray(ExtendedLocationContext ctx, DataInfo data, JsonProperty p)
    {
        PropertyInfo? i = null;
        if (data.Types?.TryGetValue(p.Name, out i) == true)
        {
            // Custom deserializers are always allowed.
            if (i.Reader is not null || i.Writer is not null)
            {
                if (i.Reader is null || i.Writer is null)
                {
                    ctx.ReportDiagnostic(CustomTypeShouldDefineReaderAndWriter, data.TypeName, p.Name);
                    return false;
                }

                if (i.Type is not null)
                {
                    i.Name ??= GetPropertyName(p.Name);
                    return true;
                }

                var ie = p.Value.EnumerateArray();
                if (!ie.MoveNext())
                    goto ReportUnknown;
                switch (ie.Current.ValueKind)
                {
                    case JsonValueKind.Array:
                        ctx.ReportDiagnostic(DataArrayOfArraysNotSupported, data.TypeName, p.Name);
                        return false;
                    case JsonValueKind.String:
                        i.Type = "string";
                        break;
                    case JsonValueKind.Number:
                        if (ie.Current.TryGetInt32(out _))
                            i.Type = "int";
                        else if (ie.Current.TryGetInt64(out _))
                            i.Type = "long";
                        else if (ie.Current.TryGetUInt64(out _))
                            i.Type = "ulong";
                        else
                            i.Type = "float";
                        break;
                    case JsonValueKind.True:
                    case JsonValueKind.False:
                        i.Type = "bool";
                        break;
                }
                goto ReportUnknown;
            }
        }

        if (i is null)
        {
            data.Types ??= [];
            data.Types[p.Name] = i = new();
        }

        // Writer is uniform.
        i.Name ??= GetPropertyName(p.Name);
        i.Writer = $"WriteArray({UTF8JsonPropertyNameReplaceKey}, {PropertyNameReplaceKey})";
        if (i.Type is not null && TryGetReader(i.Type, out var rr))
        {
            i.Reader = rr;
            return true;
        }
        var e = p.Value.EnumerateArray();
        if (!e.MoveNext())
            goto ReportUnknown;
        switch (e.Current.ValueKind)
        {
            case JsonValueKind.Object:
                if (i.Type is null) break;
                i.Reader = $"GetObjectArray<{TypeReplaceKey}>()";
                return true;
            case JsonValueKind.Array:
                ctx.ReportDiagnostic(DataArrayOfArraysNotSupported, data.TypeName, p.Name);
                return false;
            case JsonValueKind.String:
                i.Type = "string";
                i.Reader = $"GetStringArray()";
                return true;
            case JsonValueKind.Number:
                if (i.Type is null)
                {
                    if (e.Current.TryGetInt32(out _))
                        i.Type = "int";
                    else if (e.Current.TryGetInt64(out _))
                        i.Type = "long";
                    else if (e.Current.TryGetUInt64(out _))
                        i.Type = "ulong";
                    else
                        i.Type = "float";
                }
                if (TryGetReader(i.Type, out var reader))
                {
                    i.Reader = reader;
                    return true;
                }
                break;
            case JsonValueKind.True:
            case JsonValueKind.False:
                i.Type = "bool";
                i.Reader = $"GetBooleanArray()";
                return true;
        }

        ReportUnknown:
        i.Writer = default;
        ctx.ReportDiagnostic(DataJsonAPIUnknownPropertyType, data.TypeName, p.Name);
        return false;

        static bool TryGetReader(string name, [MaybeNullWhen(false)] out string reader)
        {
            switch (name)
            {
                case "bool": reader = $"GetBooleanArray()"; return true;
                case "sbyte": reader = $"GetSByteArray()"; return true;
                case "short": reader = $"GetInt16Array()"; return true;
                case "int": reader = $"GetInt32Array()"; return true;
                case "long": reader = $"GetInt64Array()"; return true;
                case "byte": reader = $"GetByteArray()"; return true;
                case "ushort": reader = $"GetUInt16Array()"; return true;
                case "uint": reader = $"GetUInt32Array()"; return true;
                case "ulong": reader = $"GetUInt64Array()"; return true;
                case "float": reader = $"GetSingleArray()"; return true;
                case "double": reader = $"GetDoubleArray()"; return true;
                case "decimal": reader = $"GetDecimalArray()"; return true;
                case "string": reader = $"GetStringArray()"; return true;
            }
            reader = default;
            return false;
        }
    }

    static bool AnalyzeString(ExtendedLocationContext ctx, DataInfo data, JsonProperty p)
    {
        if (data.Types?.TryGetValue(p.Name, out var i) == true)
        {
            // Custom deserializers are always allowed.
            if (i.Reader is not null || i.Writer is not null)
            {
                if (i.Reader is null || i.Writer is null)
                {
                    ctx.ReportDiagnostic(CustomTypeShouldDefineReaderAndWriter, data.TypeName, p.Name);
                    return false;
                }
                i.Name ??= GetPropertyName(p.Name);
                i.Type ??= "string";
                return true;
            }
        }

        data.Types ??= [];
        data.Types[p.Name] = new()
        {
            Name = GetPropertyName(p.Name),
            Type = "string",
            Reader = $"GetString()",
            Writer = $"WriteString({UTF8JsonPropertyNameReplaceKey}, {PropertyNameReplaceKey})"
        };
        return true;
    }

    static bool AnalyzeNumber(ExtendedLocationContext ctx, DataInfo data, JsonProperty p)
    {
        PropertyInfo? i = null;
        if (data.Types?.TryGetValue(p.Name, out i) == true)
        {
            // Custom deserializers are always allowed.
            if (i.Reader is not null || i.Writer is not null)
            {
                if (i.Reader is null || i.Writer is null)
                {
                    ctx.ReportDiagnostic(CustomTypeShouldDefineReaderAndWriter, data.TypeName, p.Name);
                    return false;
                }
            }
        }
        if (i is null)
        {
            data.Types ??= [];
            data.Types[p.Name] = i = new();
        }
        if (i.Type is null)
        {
            if (p.Value.TryGetInt32(out _))
                i.Type = "int";
            else if (p.Value.TryGetInt64(out _))
                i.Type = "long";
            else if (p.Value.TryGetUInt64(out _))
                i.Type = "ulong";
            else
                i.Type = "float";
        }
        i.Name ??= GetPropertyName(p.Name);
        // Writer is uniform.
        i.Writer ??= $"WriteNumber({UTF8JsonPropertyNameReplaceKey}, {PropertyNameReplaceKey})";
        if (i.Reader is null)
        {
            switch (i.Type)
            {
                case "sbyte": i.Reader = $"GetSByte()"; break;
                case "short": i.Reader = $"GetInt16()"; break;
                case "int": i.Reader = $"GetInt32()"; break;
                case "long": i.Reader = $"GetInt64()"; break;
                case "byte": i.Reader = $"GetByte()"; break;
                case "ushort": i.Reader = $"GetUInt16()"; break;
                case "uint": i.Reader = $"GetUInt32()"; break;
                case "ulong": i.Reader = $"GetUInt64()"; break;
                case "float": i.Reader = $"GetSingle()"; break;
                case "double": i.Reader = $"GetDouble()"; break;
                case "decimal": i.Reader = $"GetDecimal()"; break;
                default:
                    ctx.ReportDiagnostic(DataJsonAPIUnknownPropertyType, data.TypeName, p.Name);
                    return false;
            }
        }
        return true;
    }

    static bool AnalyzeBoolean(ExtendedLocationContext ctx, DataInfo data, JsonProperty p)
    {
        if (data.Types?.TryGetValue(p.Name, out var i) == true)
        {
            // Custom deserializers are always allowed.
            if (i.Reader is not null || i.Writer is not null)
            {
                if (i.Reader is null || i.Writer is null)
                {
                    ctx.ReportDiagnostic(CustomTypeShouldDefineReaderAndWriter, data.TypeName, p.Name);
                    return false;
                }
                i.Name ??= GetPropertyName(p.Name);
                i.Type ??= "bool";
                return true;
            }
        }

        data.Types ??= [];
        data.Types[p.Name] = new()
        {
            Name = GetPropertyName(p.Name),
            Type = "bool",
            Reader = $"GetBoolean()",
            Writer = $"WriteBoolean({UTF8JsonPropertyNameReplaceKey}, {PropertyNameReplaceKey})"
        };
        return true;
    }

    readonly struct ExtendedLocationContext(SourceProductionContext context, string file, string[] entries, int index, AdditionalText text)
    {
        public readonly SourceProductionContext Context = context;
        public readonly string File = file;
        public readonly string[] Entries = entries;
        public readonly int Index = index;
        public readonly AdditionalText Text = text;
        public void ReportDiagnostic(DiagnosticDescriptor descriptor, params object?[]? messageArgs)
            => Context.ReportDiagnostic(Diagnostic.Create(
            descriptor, EvaluateLocation(File, Entries, Index, Text), messageArgs));
    }

    static Location EvaluateLocation(string file, string[] entries, int index, AdditionalText text)
    {
        int total = 0;
        for (int i = 0; i < index; i++)
        {
            total += GetTotalNewLines(entries[i]);
        }

        string entry = entries[index];
        int start = file.IndexOf(entry);
        if (start < 0) start = 0;

        LinePosition a = new(total, 0);
        LinePosition b = new(total + GetTotalNewLines(entry), GetLastCharacterIndex(entry));
        return Location.Create(text.Path, TextSpan.FromBounds(start, start + entry.Length), new LinePositionSpan(a, b));

        static int GetTotalNewLines(string str)
        {
            int index;
            int total = 0;
            int lastNewLine = 0;
            while ((index = str.IndexOfAny(['\r', '\n'], lastNewLine)) != -1)
            {
                total++;
                if (index + 1 < str.Length && str[index + 1] == '\n')
                    lastNewLine = index + 2;
                else lastNewLine = index + 1;
            }
            return total;
        }

        static int GetLastCharacterIndex(string entry)
        {
            int index = entry.LastIndexOf('\n');
            return index < 0
                ? entry.Length - 1
                : entry.Length - index - 1;
        }
    }

    static Location GetLocation(AdditionalText text)
    {
        var t = text.GetText();
        if (t is null) return Location.Create(text.Path, default, default);

        LinePosition a = new(0, 0);
        LinePosition b = new(t.Lines.Count, t.Lines[^1].End);
        return Location.Create(text.Path, TextSpan.FromBounds(0, t.Length), new(a, b));
    }

    static void Generate(SourceProductionContext ctx, ImmutableArray<AdditionalText> texts)
    {
        AdditionalText? definitionText = null;
        try
        {
            if (!TryGetSourceGen(ctx, texts, out var definition, out definitionText))
                return;

            var settings = definition.PacketGeneratorSettings;
            if (settings is null)
            {
                //ctx.ReportDiagnostic(Diagnostic.Create(
                //    DataGeneratorSettingsMissing,
                //    GetLocation(definitionText)));
                return;
            }

            // Packet reading and validation.
            ImmutableDictionary<string, DataInfo> packets;
            {
                var stack = RentStack<DataInfo>.Get(128);
                foreach (var text in texts)
                {
                    bool found = false;
                    foreach (var file in settings.Files ?? [])
                    {
                        if (text.Path.EndsWith(file, StringComparison.OrdinalIgnoreCase))
                        {
                            found = true;
                            break;
                        }
                    }

                    if (found && !ReadDataFiles(ctx, text, ref stack))
                        return;
                }
                packets = stack.ToImmutableDictionary(static p => p.TypeName is not null, static p => p.TypeName!, StringComparer.Ordinal);
                stack.Dispose();
            }

            // TODO: Identify properties, which have not been provided anywhere in the toml files.
            //  such files can be provided manually, but they will need to be registered in the generator's toml
            //  (which is currently not implemented).

            // File generation.
            foreach (var data in packets.Values)
            {
                if (data.Kinds is null) continue;
                foreach (var kind in data.Kinds.Values.Distinct())
                {
                    if (kind == DataKind.Slim) continue;
                    if (settings.Kinds?.TryGetValue(kind.ToString().ToLower(), out var info) == true)
                    {
                        Generate(ctx, packets, settings, data, info);
                    }
                    else
                    {
                        ctx.ReportDiagnostic(
                            Diagnostic.Create(DataGeneratorSettingsLackingKinds,
                            GetLocation(definitionText),
                            kind));
                    }
                }
            }
        }
        catch (Exception ex)
        {
            ctx.ReportDiagnostic(
                Diagnostic.Create(SourceGenException,
                definitionText is null ? Location.None : GetLocation(definitionText),
                $"{ex.GetType()}: {ex.Message}/ {string.Join("/ ", ex.StackTrace.Split(["\r\n", "\r", "\n"], StringSplitOptions.None))}"));
        }
    }

    static void Generate(SourceProductionContext ctx, ImmutableDictionary<string, DataInfo> packets,
        DataGeneratorSettings settings, DataInfo data, DataKindInfo info)
    {
        // API-less types are defined only for completeness.
        if (data.Types is null) return;
        if (data.JsonAPI is null) return;
        data.Equality ??= [];
        data.Hashing ??= [];
        switch (info.Kind)
        {
            case DataKind.Standard:
            case DataKind.Bound: break;
            case DataKind.Slim: throw new InvalidOperationException($"{nameof(DataKind)} '{info.Kind}' is not supported yet.");
            default: throw new InvalidOperationException($"Unknown {nameof(DataKind)}");
        }

        using StringWriter s = new();
        using IndentedTextWriter w = new(s);
        w.WriteLine("#nullable enable");
        w.WriteLine();

        // Usings.
        foreach (var u in settings.Usings ?? [])
        {
            w.WriteLine($$"""using {{u}};""");
        }
        w.WriteLine();

        // Namespace start.
        if (settings.UseFileScopedNamespace)
        {
            if (data.Namespace is not null)
                w.WriteLine($$"""namespace {{settings.Namespace}}.{{data.Namespace}};""");
            else
                w.WriteLine($$"""namespace {{settings.Namespace}};""");
            w.WriteLine();
        }
        else
        {
            if (data.Namespace is not null)
                w.WriteLine($$"""namespace {{settings.Namespace}}.{{data.Namespace}}""");
            else
                w.WriteLine($$"""namespace {{settings.Namespace}}""");
            w.ScopeLine();
        }

        // Type and content.
        string name = $"{info.Prefix}{data.TypeName}";
        if (data.About is not null)
        {
            w.WriteLine($$"""/// <summary>""");
            foreach (var line in data.About.Split(["\r\n", "\r", "\n"], StringSplitOptions.None))
            {
                w.WriteLine($$"""/// {{line}}""");
            }
            w.WriteLine($$"""/// </summary>""");
        }
        if (data.DocsLink is not null)
        {
            w.WriteLine($$"""/// <remarks>""");
            w.WriteLine($$"""/// API docs: <see href="{{data.DocsLink}}"/>""");
            w.WriteLine($$"""/// </remarks>""");
        }
        if (info.Kind == DataKind.Bound)
            w.WriteLine($$"""public partial class {{name}}()""");
        else
            w.WriteLine($$"""public partial struct {{name}}()""");
        w.Indent++; w.WriteLine($$""": IEquatable<{{name}}>, IVTSJsonDeserializable, IVTSJsonSerializable, IDisposable""");
        w.Indent--;
        w.ScopeLine();
        {
            string readonlyToken = info.Kind == DataKind.Bound ? "" : "readonly ";

            // Properties.
            JsonDocument doc = JsonDocument.Parse(data.JsonAPI, DocumentOptions);
            foreach (var p in doc.RootElement.EnumerateObject())
            {
                var propName = GetPropertyName(p.Name);
                if (data.Types.TryGetValue(p.Name, out var i))
                {
                    if (i.Type is null)
                        throw new NullReferenceException("Resolved type name should not be null. It's a bug.");

                    string? typeName = null;
                    if (packets.TryGetValue(i.Type, out var d) && d.Kinds?.TryGetValue(info.Kind.ToString().ToLower(), out var k) == true)
                    {
                        if (settings.Kinds?.TryGetValue(k.ToString().ToLower(), out DataKindInfo v) == true)
                        {
                            typeName = v.Prefix + i.Type;
                        }
                        else if (settings.Kinds?.TryGetValue(nameof(DataKind.Standard).ToLower(), out v) == true)
                        {
                            typeName = v.Prefix + i.Type;
                        }
                    }
                    typeName ??= i.Type;

                    // XAML documentation.
                    if (i.About is not null)
                    {
                        w.WriteLine($$"""/// <summary>""");
                        foreach (var line in i.About.Split(["\r\n", "\r", "\n"], StringSplitOptions.None))
                        {
                            w.WriteLine($$"""/// {{line}}""");
                        }
                        w.WriteLine($$"""/// </summary>""");
                    }

                    // Actual property.
                    w.WriteLine($$"""[JsonPropertyName("{{p.Name}}")]""");
                    w.WriteLine($$"""public {{typeName}} {{propName}} { {{readonlyToken}}get; set; }""");
                    w.WriteLine();
                }
            }

            // Constructor.
            w.WriteLine($$"""/// <summary>""");
            w.WriteLine($$"""/// Deserializes <see cref="{{name}}"/> from raw <paramref name="utf8Json"/> bytes.""");
            w.WriteLine($$"""/// </summary>""");
            w.WriteLine($$"""public {{name}}(ReadOnlySpan<byte> utf8Json) : this()""");
            w.ScopeLine();
            w.WriteLine($$"""if (utf8Json.Length < VTSAPI.MinimumJSONPacketDataLength)""");
            w.Indent++; w.WriteLine($$"""return;""");
            w.Indent--; w.WriteLine();
            w.WriteLine($$"""Utf8JsonReader reader = new(utf8Json, VTSAPI.JsonReaderOptions);""");
            w.WriteLine($$"""if (reader.Read())""");
            w.ScopeLine();
            w.WriteLine($$"""Deserialize(ref reader);""");
            w.UnScopeLine();
            w.UnScopeLine();

            // Deserialization.
            // Note: we put deserialization first, because construct uses it.
            //  Like this it's easier to read that ctor is involved and extends some logic.
            w.WriteLine();
            w.WriteLine($$"""/// <inheritdoc/>""");
            w.WriteLine($$"""public void Deserialize(ref Utf8JsonReader reader)""");
            w.ScopeLine();
            w.WriteLine($$"""Reset();""");
            w.WriteLine($$"""switch (reader.TokenType)""");
            w.ScopeLine();
            w.WriteLine($$"""case JsonTokenType.Null: return;""");
            w.WriteLine($$"""case JsonTokenType.StartObject: break;""");
            w.WriteLine($$"""default: VTSJsonHelpers.ThrowExpectedStartObjectOrNull(reader.TokenType); break;""");
            w.UnScopeLine();
            w.WriteLine();
            w.WriteLine($$"""while (reader.Read())""");
            w.ScopeLine();
            w.WriteLine($$"""switch (reader.TokenType)""");
            w.ScopeLine();
            w.WriteLine($$"""case JsonTokenType.EndObject: return;""");
            w.WriteLine($$"""case JsonTokenType.PropertyName: break;""");
            w.WriteLine($$"""default: VTSJsonHelpers.ThrowExpectedPropertyNameOrEndObject(reader.TokenType); break;""");
            w.UnScopeLine();
            w.WriteLine();
            w.WriteLine($"reader.Read();");
            foreach (var p in doc.RootElement.EnumerateObject())
            {
                var propName = GetPropertyName(p.Name);
                w.WriteLine($$"""if (reader.ValueTextEquals("{{p.Name}}"u8))""");
                w.ScopeLine();
                if (data.Types.TryGetValue(p.Name, out var i))
                {
                    string reader = string.Format(i.Reader, name, propName, $"\"{p.Name}\"u8");
                    w.WriteLine($$"""{{propName}} = reader.{{reader}};""");
                }
                w.UnScopeLine();
            }
            w.UnScopeLine();
            w.UnScopeLine();

            // Serialization.
            w.WriteLine();
            w.WriteLine($$"""/// <inheritdoc/>""");
            w.WriteLine($$"""public {{readonlyToken}}void Serialize(Utf8JsonWriter writer)""");
            w.ScopeLine();
            w.WriteLine($$"""writer.WriteStartObject();""");
            foreach (var p in doc.RootElement.EnumerateObject())
            {
                var propName = GetPropertyName(p.Name);
                if (data.Types?.TryGetValue(p.Name, out var i) == true)
                {
                    string writer = string.Format(i.Writer, name, propName, $"\"{p.Name}\"u8");
                    w.WriteLine($$"""writer.{{writer}};""");
                }
                else
                {
                    throw new InvalidOperationException($"Property '{p.Name}' is not defined in types.");
                }
            }
            w.WriteLine($$"""writer.WriteEndObject();""");
            w.UnScopeLine();

            // TODO: Detect if any of those methods are provided in a partial declaration from the user.
            // Object methods.
            w.WriteLine();
            w.WriteLine($$"""/// <inheritdoc/>""");
            w.WriteLine($$"""public {{readonlyToken}}override string ToString() => this.ToLoggingString();""");

            // Hashing.
            ImmutableArray<JsonProperty> properties;
            if (data.Hashing.Contains(EverythingToken))
            {
                properties = [.. doc.RootElement.EnumerateObject()];
            }
            else
            {
                properties = [.. doc.RootElement.EnumerateObject().Where(p => data.Hashing.Contains(p.Name, StringComparer.OrdinalIgnoreCase))];
            }
            if (properties.Length <= 0)
            {
                w.WriteLine();
                w.WriteLine($$"""/// <inheritdoc/>""");
                w.WriteLine($$"""[MethodImpl(MethodImplOptions.AggressiveInlining)]""");
                w.WriteLine($$"""public {{readonlyToken}}override int GetHashCode() => 0;""");
            }
            else if (properties.Length == 1)
            {
                string propName = GetPropertyName(properties[0].Name);
                w.WriteLine();
                w.WriteLine($$"""/// <inheritdoc/>""");
                w.WriteLine($$"""public {{readonlyToken}}override int GetHashCode() => HashCode.Combine({{propName}});""");
            }
            else
            {
                w.WriteLine();
                w.WriteLine($$"""/// <inheritdoc/>""");
                w.WriteLine($$"""public {{readonlyToken}}override int GetHashCode()""");
                w.ScopeLine();
                bool isFirst = true;
                w.Write($$"""return HashCode.Combine(""");
                foreach (var p in properties)
                {
                    if (isFirst) isFirst = false;
                    else w.Write(", ");

                    w.Write(GetPropertyName(p.Name));
                }
                w.WriteLine(");");
                w.UnScopeLine();
            }

            // Equality.
            if (data.Equality.Contains(EverythingToken))
            {
                properties = [.. doc.RootElement.EnumerateObject()];
            }
            else
            {
                properties = [.. doc.RootElement.EnumerateObject().Where(p => data.Equality.Contains(p.Name, StringComparer.OrdinalIgnoreCase))];
            }
            if (properties.Length <= 0)
            {
                w.WriteLine();
                w.WriteLine($$"""/// <inheritdoc/>""");
                w.WriteLine($$"""[MethodImpl(MethodImplOptions.AggressiveInlining)]""");
                w.WriteLine($$"""public {{readonlyToken}}override bool Equals(object? other) => other is not null;""");

                w.WriteLine();
                w.WriteLine($$"""/// <inheritdoc/>""");
                w.WriteLine($$"""[MethodImpl(MethodImplOptions.AggressiveInlining)]""");
                w.WriteLine($$"""public {{readonlyToken}}bool Equals({{name}} other) => true;""");
            }
            else if (properties.Length == 1)
            {
                w.WriteLine();
                w.WriteLine($$"""/// <inheritdoc/>""");
                w.WriteLine($$"""public {{readonlyToken}}override bool Equals(object? other) => other is {{name}} o && Equals(o);""");

                string propName = GetPropertyName(properties[0].Name);
                w.WriteLine($$"""public {{readonlyToken}}override int GetHashCode() => HashCode.Combine({{propName}});""");
            }
            else
            {
                w.WriteLine();
                w.WriteLine($$"""/// <inheritdoc/>""");
                w.WriteLine($$"""public {{readonlyToken}}override bool Equals(object? other) => other is {{name}} o && Equals(o);""");

                w.WriteLine($$"""public {{readonlyToken}}override int GetHashCode()""");
                w.ScopeLine();
                bool isFirst = true;
                w.Write($$"""return HashCode.Combine(""");
                foreach (var p in properties)
                {
                    if (isFirst) isFirst = false;
                    else w.Write(", ");

                    w.Write(GetPropertyName(p.Name));
                }
                w.WriteLine(");");
                w.UnScopeLine();
            }

            // Disposing.
            w.WriteLine();
            w.WriteLine($$"""/// <inheritdoc/>""");
            w.WriteLine($$"""[MethodImpl(MethodImplOptions.AggressiveInlining)]""");
            w.WriteLine($$"""public {{readonlyToken}}void Dispose() { }""");

            // Resetting.
            int count = doc.RootElement.EnumerateObject().Count();
            if (count == 0)
            {
                w.WriteLine();
                w.WriteLine($$"""/// <inheritdoc/>""");
                w.WriteLine($$"""[MethodImpl(MethodImplOptions.AggressiveInlining)]""");
                w.WriteLine($$"""public {{readonlyToken}}void Reset() { }""");
            }
            // Only use a default strategy if no field should be set to a specific default value.
            else if (info.Kind != DataKind.Bound && data.Types?.Any(static t => t.Value.DefaultValue is not null) != true)
            {
                // TODO: Test if resetting like this works.
                w.WriteLine();
                w.WriteLine($$"""/// <inheritdoc/>""");
                w.WriteLine($$"""[MethodImpl(MethodImplOptions.AggressiveInlining)]""");
                w.WriteLine($$"""public void Reset() => this = default;""");
            }
            else
            {
                w.WriteLine();
                w.WriteLine($$"""/// <inheritdoc/>""");
                w.WriteLine($$"""public void Reset()""");
                w.ScopeLine();
                foreach (var p in doc.RootElement.EnumerateObject())
                {
                    // TODO: Consider resetting to 0s when deserializing.
                    //  Maybe default values should only be a thing during serialization.
                    if (data.Types?.TryGetValue(p.Name, out var i) == true)
                    {
                        w.WriteLine($$"""{{i.Name}} = {{i.DefaultValue ?? "default"}};""");
                    }
                    else
                    {
                        throw new InvalidOperationException($"Property '{p.Name}' is not defined in types.");
                    }
                }
                w.UnScopeLine();
            }

            // Equality operators.
            w.WriteLine();
            w.WriteLine($$"""/// <inheritdoc/>""");
            w.WriteLine($$"""[MethodImpl(MethodImplOptions.AggressiveInlining)]""");
            w.WriteLine($$"""public static bool operator ==({{name}} left, {{name}} right) => left.Equals(right);""");

            w.WriteLine();
            w.WriteLine($$"""/// <inheritdoc/>""");
            w.WriteLine($$"""[MethodImpl(MethodImplOptions.AggressiveInlining)]""");
            w.WriteLine($$"""public static bool operator !=({{name}} left, {{name}} right) => !left.Equals(right);""");
        }
        w.UnScopeLine();

        // Namespace end.
        if (!settings.UseFileScopedNamespace)
        {
            w.UnScopeLine();
        }

        ctx.AddSource($"{name}.g.cs", s.ToString());
    }

    //static PropertyMeta GetPropertyMeta(DataGeneratorSettings settings, JsonProperty p,
    //    ImmutableDictionary<string, DataInfo> packets, in DataInfo data)
    //{
    //    return new(
    //        name: GetPropertyName(p.Name),
    //        type: GetPropertyType(settings, p, packets, in data, out bool nullable),
    //        nullable: nullable,
    //        about: data.Types?.TryGetValue(p.Name, out var i) == true ? i.About : null);
    //}

    //static string GetPropertyType(DataGeneratorSettings settings, JsonProperty p,
    //    ImmutableDictionary<string, DataInfo> packets, in DataInfo data, out bool nullable)
    //{
    //    if (data.Types?.TryGetValue(p.Name, out var i) == true)
    //    {
    //        if (packets.TryGetValue(i.Name, out var ii))
    //        {
    //            if (ii.Name is null)
    //                throw new NullReferenceException("Other's packet name should not be null. It's a bug.");
    //            nullable = true; // Temporary.
    //            return ii.Name;
    //        }
    //    }
    //}

    //public readonly struct PropertyMeta(string name, string type, bool nullable, string? about)
    //{
    //    public readonly string Name = name;
    //    public readonly string Type = type;
    //    public readonly bool Nullable = nullable;
    //    public readonly string? About = about;
    //}

    public static string GetPropertyName(string name)
    {
        if (name.StartsWith("api", StringComparison.OrdinalIgnoreCase))
            return "API" + name[3..].Trim();
        if (name.StartsWith("ndi", StringComparison.OrdinalIgnoreCase))
            return "NDI" + name[3..].Trim();
        if (name.StartsWith("vts", StringComparison.OrdinalIgnoreCase))
            return "VTS" + name[3..].Trim();
        if (name.StartsWith("id", StringComparison.Ordinal))
            return "ID" + name[2..].Trim();
        return name[..1].ToUpperInvariant() + name[1..].Trim();
    }


    public static void WriteEqualityBoilerplate(IndentedTextWriter w, JsonDocument doc, string str, bool isClass)
    {
        bool isFirst;
        string readonlyToken = isClass ? "" : "readonly ";
        w.WriteLine($$"""/// <inheritdoc/>""");
        w.WriteLine($$"""public {{readonlyToken}}override string ToString() => this.ToLoggingString();""");

        w.WriteLine();
        w.WriteLine($$"""/// <inheritdoc/>""");
        w.WriteLine($$"""// TODO: Review hash code generation.""");
        w.Write($$"""public {{readonlyToken}}override int GetHashCode() => HashCode.Combine(""");
        isFirst = true;
        foreach (var item in doc.RootElement.EnumerateObject())
        {
            string name = GetPropertyName(item.Name);
            if (isFirst)
            {
                isFirst = false;
                w.Write(name);
            }
            else
            {
                w.Write(", ");
                w.Write(name);
            }
        }
        w.WriteLine($$""");""");

        if (isClass)
        {
            WriteClassEquality(w, doc, str);
        }
        else
        {
            WriteStructEquality(w, doc, str);
        }

        w.WriteLine();
        w.WriteLine($$"""/// <inheritdoc/>""");
        w.WriteLine($$"""[MethodImpl(MethodImplOptions.AggressiveInlining)]""");
        w.WriteLine($$"""public static bool operator ==({{str}} left, {{str}} right) => left.Equals(right);""");

        w.WriteLine();
        w.WriteLine($$"""/// <inheritdoc/>""");
        w.WriteLine($$"""[MethodImpl(MethodImplOptions.AggressiveInlining)]""");
        w.WriteLine($$"""public static bool operator !=({{str}} left, {{str}} right) => !left.Equals(right);""");
    }

    static void WriteClassEquality(IndentedTextWriter w, JsonDocument doc, string str)
    {
        w.WriteLine();
        w.WriteLine($$"""/// <inheritdoc/>""");
        w.WriteLine($$"""public override bool Equals(object? obj) => Equals(obj as {{str}});""");

        w.WriteLine();
        w.WriteLine($$"""/// <inheritdoc/>""");
        w.Write($$"""public bool Equals({{str}}? other)""");
        w.WriteLine('{'); w.Indent++;
        w.WriteLine($$"""// TODO: Review equality generation.""");
        w.Write($$"""return other is not null""");
        w.Indent++;
        // Non-array items first.
        foreach (var item in doc.RootElement.EnumerateObject())
        {
            if (item.Value.ValueKind == JsonValueKind.Array)
                continue;

            string name = GetPropertyName(item.Name);
            w.WriteLine();
            w.Write($$"""&& other.{{name}} == {{name}}""");
        }
        // Array items next.
        foreach (var item in doc.RootElement.EnumerateObject())
        {
            if (item.Value.ValueKind != JsonValueKind.Array)
                continue;

            string name = GetPropertyName(item.Name);
            w.WriteLine();
            w.Write($$"""&& other.{{name}}.SafeSequenceEqual({{name}})""");
        }
        w.Write(';');
        w.Indent--;
        w.Indent--;
        w.WriteLine();
        w.WriteLine('}');
    }

    static void WriteStructEquality(IndentedTextWriter w, JsonDocument doc, string str)
    {
        bool isFirst;
        w.WriteLine();
        w.WriteLine($$"""/// <inheritdoc/>""");
        w.WriteLine($$"""public readonly override bool Equals(object? obj) => obj is {{str}} e && Equals(e);""");

        w.WriteLine();
        w.WriteLine($$"""/// <inheritdoc/>""");
        w.Write($$"""public readonly bool Equals({{str}} other)""");
        w.WriteLine('{'); w.Indent++;
        w.WriteLine($$"""// TODO: Review equality generation.""");
        isFirst = true;
        // Non-arrays and array length comparisons first.
        foreach (var item in doc.RootElement.EnumerateObject())
        {
            string name = GetPropertyName(item.Name);
            if (isFirst)
            {
                isFirst = false;
                if (item.Value.ValueKind == JsonValueKind.Array)
                    w.Write($$"""return other.{{name}}.Length == {{name}}.Length""");
                else
                    w.Write($$"""return other.{{name}} == {{name}}""");
                w.Indent++;
            }
            else
            {
                w.WriteLine();
                if (item.Value.ValueKind == JsonValueKind.Array)
                    w.Write($$"""&& other.{{name}}.Length == {{name}}.Length""");
                else
                    w.Write($$"""&& other.{{name}} == {{name}}""");
            }
        }
    }
}