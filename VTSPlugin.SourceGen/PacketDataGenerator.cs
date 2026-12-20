using Microsoft.CodeAnalysis;
using System.Collections.Immutable;
using System.Text.Json;
using Tomlyn;
using Tomlyn.Serialization;

namespace VTSPlugin.SourceGen;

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
/// </para>
/// Specifics:
/// <para>
/// 
/// </para>
/// </remarks>
[Generator]
public sealed class PacketDataGenerator : IIncrementalGenerator
{
    static readonly TomlSerializerOptions Options = new();

    //static PacketDataGenerator() => DependencyResolver.Install();
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var provider = context.AdditionalTextsProvider.Where(
            static (t) => t.Path.EndsWith(".toml", StringComparison.OrdinalIgnoreCase));
        context.RegisterSourceOutput(provider.Collect(), Generate);
    }

    static void Generate(SourceProductionContext ctx, ImmutableArray<AdditionalText> texts)
    {
        AdditionalText? source = null;
        try
        {
            /// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===<![CDATA[
            /// .
            /// .                                           Source Gen Definition
            /// .
            /// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===]]>
            source = texts.FirstOrDefault(static t => t.Path.EndsWith("SourceGenDefinition.toml", StringComparison.OrdinalIgnoreCase));
            if (source is null)
            {
                ctx.Log($"Cannot locate SourceGenDefinition.toml");
                return;
            }

            var sourceText = source.GetText()?.ToString();
            if (sourceText is null)
            {
                ctx.Log(source, $"SourceGenDefinition.toml is empty!");
                return;
            }

            var definition = TomlSerializer.Deserialize<SourceGenDefinition>(sourceText);
            if (definition is null)
            {
                ctx.Log(source, $"Failed to deserialize SourceGenDefinition.toml!");
                return;
            }



            /// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===<![CDATA[
            /// .
            /// .                                                  Packets
            /// .
            /// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===]]>
            ImmutableArray<PacketInfo> packets = default;
            {
                List<PacketInfo> listing = [];
                foreach (var text in texts)
                {
                    if (text.Path.EndsWith("SourceGenDefinition.toml", StringComparison.OrdinalIgnoreCase))
                        continue;

                    var t = text.GetText();
                    if (t is null) continue;
                    var list = TomlSerializer.Deserialize<PacketInfo.TomlList>(t.ToString(), Options).Packets ?? [];
                    for (int i = 0; i < list.Count; i++)
                    {
                        var item = list[i];
                        if (item.Name is null)
                        {
                            ctx.Log($"Found a packet data with missing names!");
                            list.RemoveAt(i); i--;
                        }
                        else if (item.Namespace is null)
                        {
                            ctx.Log($"{item} is missing a namespace declaration!");
                            list.RemoveAt(i); i--;
                        }
                        else if (string.IsNullOrEmpty(item.JsonAPI))
                        {
                            ctx.Log($"{item} has no JsonAPI!");
                            list.RemoveAt(i); i--;
                        }
                    }
                    listing.AddRange(list);
                }
                foreach (var packet in listing)
                {
                    var list = listing.FindAll(p => PacketInfo.EqualityComparer.Instance.Equals(packet, p));
                    if (list.Count > 1)
                    {
                        ctx.Log(source, $"Found duplicates for packet ({packet})({list.Count})! Only one of them will remain.");
                    }
                }
                packets = [.. listing.Distinct(PacketInfo.EqualityComparer.Instance)];
            }



            /// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===<![CDATA[
            /// .
            /// .                                           Missing Data Analysis
            /// .
            /// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===]]>
            {
                foreach (var packet in packets)
                {
                    JsonDocument doc = JsonDocument.Parse(packet.JsonAPI!);
                    foreach (JsonProperty p in doc.RootElement.EnumerateObject())
                    {
                        switch (p.Value.ValueKind)
                        {
                            case JsonValueKind.Object:
                                if (packet.Types?.TryGetValue(p.Name, out _) != true)
                                    goto case JsonValueKind.Null;
                                break;
                            case JsonValueKind.Array:
                                foreach (var v in p.Value.EnumerateArray())
                                {
                                    switch (v.ValueKind)
                                    {
                                        case JsonValueKind.Object:
                                            if (packet.Types?.TryGetValue(p.Name, out _) != true)
                                                goto case JsonValueKind.Null;
                                            break;
                                        case JsonValueKind.Array:
                                            ctx.Log(source, $"Arrays within arrays are not supported at the moment. Packet: {packet}");
                                            break;

                                        case JsonValueKind.String:
                                        case JsonValueKind.Number:
                                        case JsonValueKind.True:
                                        case JsonValueKind.False: break;

                                        case JsonValueKind.Undefined:
                                        case JsonValueKind.Null:
                                        default:
                                            ctx.Log(source, $"Cannot resolve array type for '{p.Name}' property in packet ({packet})!");
                                            break;
                                    }
                                }
                                break;

                            case JsonValueKind.String:
                            case JsonValueKind.Number:
                            case JsonValueKind.True:
                            case JsonValueKind.False:
                                break;

                            case JsonValueKind.Undefined:
                            case JsonValueKind.Null:
                            default:
                                ctx.Log(source, $"Cannot resolve '{p.Name}' property in packet ({packet})!");
                                break;
                        }
                    }
                }
            }



            /// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===<![CDATA[
            /// .
            /// .                                              File Generation
            /// .
            /// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===]]>

        }
        catch (Exception ex)
        {
            ctx.Log(source, string.Join("\r\n", $"{ex.GetType()}: {ex.Message}\r\n{ex.StackTrace}"
                .Split(["\r\n", "\r", "\n"], StringSplitOptions.None).Select(static s => "// " + s)));
        }
    }
}

//public struct PacketMeta
//{
//    public Dictionary<string, >
//}

//public struct FieldKind
//{

//}


public sealed class SourceGenDefinition
{
    [TomlPropertyName("namespace")] public string? Namespace { get; set; }
}

public sealed class PacketInfo
{
    public struct TomlList
    {
        [TomlPropertyName("i")] public List<PacketInfo> Packets { get; set; }
    }
    [TomlPropertyName("beta")] public bool Beta { get; set; }
    [TomlPropertyName("name")] public string? Name { get; set; }
    [TomlPropertyName("namespace")] public string? Namespace { get; set; }
    [TomlPropertyName("docs")] public string? DocsLink { get; set; }
    [TomlPropertyName("api")] public string? JsonAPI { get; set; }
    [TomlPropertyName("types")] public IReadOnlyDictionary<string, DataTypeInfo>? Types { get; set; }
    [TomlPropertyName("hashing")] public IReadOnlyCollection<string>? Hashing { get; set; }
    [TomlPropertyName("equality")] public IReadOnlyCollection<string>? Equality { get; set; }
    public override string ToString() => Name ?? base.ToString();
    public sealed class EqualityComparer : EqualityComparer<PacketInfo>
    {
        public static readonly EqualityComparer Instance = new();
        private EqualityComparer() { }

        /// <inheritdoc/>
        public override int GetHashCode(PacketInfo obj) => obj.Name is null ? 0 : obj.Name.GetHashCode();

        /// <inheritdoc/>
        public override bool Equals(PacketInfo x, PacketInfo y)
        {
            return x.Name is not null && y.Name is not null && x.Name == y.Name;
        }
    }
}

public struct DataTypeInfo
{
    [TomlPropertyName("name")] public string? Name { get; set; }
    [TomlPropertyName("kind")] public DataTypeKind? Kind { get; set; }
}

[TomlConverter(typeof(DataTypeKindTomlConverter))]
public enum DataTypeKind
{
    Normal = 0,
    Enum,
}

public sealed class DataTypeKindTomlConverter : TomlConverter<DataTypeKind>
{
    public override DataTypeKind Read(TomlReader reader)
    {
        var value = reader.GetString();
        if (value.Equals(nameof(DataTypeKind.Normal), StringComparison.OrdinalIgnoreCase))
            return DataTypeKind.Normal;
        if (value.Equals(nameof(DataTypeKind.Enum), StringComparison.OrdinalIgnoreCase))
            return DataTypeKind.Enum;
        throw new InvalidDataException($"Cannot parse ({value}) to {nameof(DataTypeKind)}!");
    }

    public override void Write(TomlWriter writer, DataTypeKind value)
    {
        writer.WriteStringValue(value switch
        {
            DataTypeKind.Normal => "normal",
            DataTypeKind.Enum => "enum",
            _ => "normal",
        });
    }
}