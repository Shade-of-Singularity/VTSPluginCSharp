using Tomlyn.Serialization;
using VTSPlugin.SourceGen.DataFiles;

namespace VTSPlugin.SourceGen;

/// <summary>
/// Definition class for everything our source generators and analyzers need.
/// </summary>
public sealed class SourceGenDefinition
{
    /// <summary>
    /// Name of the file, which describes a <see cref="SourceGenDefinition"/>.
    /// </summary>
    public const string FileName = "VTSPluginSourceGen.toml";

    /// <summary>
    /// Settings for generating packets.
    /// </summary>
    [TomlPropertyName("packetGenerator")]
    public DataGeneratorSettings? PacketGeneratorSettings { get; set; }
}
