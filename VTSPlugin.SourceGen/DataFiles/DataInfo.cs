using Tomlyn.Serialization;

namespace VTSPlugin.SourceGen.DataFiles;

/// <summary>
/// Info required for packet generation.
/// </summary>
public sealed class DataInfo
{
    /// <summary>
    /// Token for including everything in <see cref="Hashing"/> or <see cref="Equality"/> properties.
    /// </summary>
    public const string EverythingToken = "*";
    /// <summary>
    /// Wrapper around a list of <see cref="DataInfo"/>s.
    /// </summary>
    public struct Array
    {
        /// <summary>
        /// List of packets to deserialize.
        /// </summary>
        [TomlSingleOrArray]
        [TomlPropertyName("i")]
        [TomlTableArrayStyle(Tomlyn.TomlTableArrayStyle.Headers)]
        public DataInfo[]? Packets { get; set; }
    }

    /// <summary>
    /// Packet name.
    /// </summary>
    /// <remarks>
    /// For generic requests - it's MessageType.
    /// For event requests - it's EventName.
    /// </remarks>
    [TomlPropertyName("name")]
    public string? TypeName { get; set; }
    /// <summary>
    /// Data template kinds this data file supports, and which kinds to use in each specific context.
    /// </summary>
    [TomlPropertyName("kinds")]
    public Dictionary<string, DataKind>? Kinds { get; set; }
    /// <summary>
    /// XAML description to add to the target member.
    /// </summary>
    [TomlPropertyName("about")]
    public string? About { get; set; }
    /// <summary>
    /// Link to the VTube Studio API Docs, where you can find more info.
    /// </summary>
    [TomlPropertyName("docs")]
    public string? DocsLink { get; set; }
    /// <summary>
    /// Whether packet is only available in the VTube Studio beta branch.
    /// </summary>
    [TomlPropertyName("beta")]
    public bool IsBeta { get; set; }
    /// <summary>
    /// JSON packet API from the VTube Studio documentation.
    /// All fields from this API are parsed in a packed.
    /// </summary>
    /// <remarks>
    /// For generic requests - it's API for "data" field-only.
    /// For event requests - it's API for "config" field-only.
    /// </remarks>
    [TomlPropertyName("api")]
    public string? JsonAPI { get; set; }
    /// <summary>
    /// Namespace to append to the <see cref="DataGeneratorSettings.Namespace"/>.
    /// </summary>
    [TomlPropertyName("namespace")]
    public string? Namespace { get; set; }
    /// <summary>
    /// Describes properties which should be used for hashing.
    /// </summary>
    /// <remarks>
    /// If contains <see cref="EverythingToken"/> - all members should be included in hashing.
    /// If empty - no members should be included.
    /// Otherwise - only specified members should be included.
    /// </remarks>
    [TomlPropertyName("hashing")]
    public string[]? Hashing { get; set; }
    /// <summary>
    /// Describes properties which should be used for equality comparisons.
    /// </summary>
    /// <remarks>
    /// If contains <see cref="EverythingToken"/> - all members should be included in hashing.
    /// If empty - no members should be included.
    /// Otherwise - only specified members should be included.
    /// </remarks>
    [TomlPropertyName("equality")]
    public string[]? Equality { get; set; }
    /// <summary>
    /// Types table, resolving property names to actual C# object type names.
    /// </summary>
    /// <remarks>
    /// Before generation, all properties will be attempted to be resolved.
    /// Types who's properties cannot be resolved will be excluded from generation, and an error will be logged.
    /// </remarks>
    [TomlPropertyName("types")]
    public Dictionary<string, PropertyInfo>? Types { get; set; }

    /// <inheritdoc/>
    public override string ToString() => TypeName ?? base.ToString();
}