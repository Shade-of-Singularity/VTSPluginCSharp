using Tomlyn.Serialization;

namespace VTSPlugin.SourceGen.DataFiles;

/// <summary>
/// Settings for generating <see cref="VTSPlugin"/>-compatible data packets.
/// </summary>
/// <remarks>
/// Available via <see cref="SourceGenDefinition"/>.
/// </remarks>
public sealed class DataGeneratorSettings
{
    /// <summary>
    /// TOML files to read and generate the packets from.
    /// </summary>
    [TomlSingleOrArray]
    [TomlPropertyName("files")]
    public string[]? Files { get; set; }

    /// <summary>
    /// Usings to include in all generated files.
    /// </summary>
    [TomlSingleOrArray]
    [TomlPropertyName("usings")]
    public string[]? Usings { get; set; }

    /// <summary>
    /// Root namespace at which all packets should reside.
    /// </summary>
    /// <remarks>
    /// Each individual packet has an ability to append to this namespace.
    /// </remarks>
    [TomlPropertyName("namespace")]
    public string? Namespace { get; set; }

    /// <summary>
    /// Whether to use file-scoped namespaces or not.
    /// </summary>
    /// <remarks>
    /// It's just a readability option, though in Unity - it has to be set to false.
    /// </remarks>
    [TomlPropertyName("useFileScopedNamespace")]
    public bool UseFileScopedNamespace { get; set; }

    /// <summary>
    /// Additional information for each <see cref="DataKind"/> separately.
    /// </summary>
    [TomlPropertyName("kinds")]
    public IReadOnlyDictionary<string, DataKindInfo>? Kinds { get; set; }
}
