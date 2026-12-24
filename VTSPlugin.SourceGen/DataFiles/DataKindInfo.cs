using Tomlyn.Serialization;

namespace VTSPlugin.SourceGen.DataFiles;

/// <summary>
/// Additional info about each data kind.
/// </summary>
public sealed class DataKindInfo // Class, so it can be modified within a readonly dictionary.
{
    /// <summary>
    /// Data kind provided during deserialization.
    /// </summary>
    [TomlIgnore]
    public DataKind Kind { get; set; }
    /// <summary>
    /// Class and filename prefixes for different <see cref="DataKind"/>s.
    /// </summary>
    /// <remarks>
    /// Default is:
    /// <para>"VTS" for <see cref="DataKind.Struct"/></para>
    /// <para>"VTSBound" for <see cref="DataKind.Bound"/></para>
    /// <para>"VTSSlim" for <see cref="DataKind.Slim"/></para>
    /// </remarks>
    [TomlPropertyName("prefix")]
    public string? Prefix { get; set; }
    /// <summary>
    /// Whether the type is a reference type.
    /// </summary>
    [TomlPropertyName("isReference")]
    public bool IsReference { get; set; }
}
