using Tomlyn.Serialization;

namespace VTSPlugin.Tooling;

/// <summary>
/// Information about any packet <see cref="VTSPlugin"/> supports.
/// </summary>
public struct PacketInfo
{
    /// <summary>
    /// List for deserializing <see cref="Packets"/> collection.
    /// </summary>
    public sealed class TomlList
    {
        [TomlSingleOrArray]
        [TomlPropertyName("i")]
        public List<PacketInfo>? Packets { get; set; }
    }
    /// <summary>
    /// Packet name.
    /// </summary>
    /// <remarks>
    /// For generic requests - it's MessageType.
    /// For event requests - it's EventName.
    /// </remarks>
    [TomlPropertyName("name")]
    public string Name { get; set; }
    /// <summary>
    /// Link to the VTube Studio API Docs, where you can find more info.
    /// </summary>
    [TomlPropertyName("docs")]
    public string DocsLink { get; set; }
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
    public string JsonAPI { get; set; }
    /// <summary>
    /// Table, clarifying types of members, described in <see cref="JsonAPI"/>.
    /// </summary>
    /// <remarks>
    /// Disambiguation is only needed for empty arrays, null values, and sometimes - objects.
    /// </remarks>
    [TomlPropertyName("types")]
    public Dictionary<string, string>? TypeTable { get; set; }
}