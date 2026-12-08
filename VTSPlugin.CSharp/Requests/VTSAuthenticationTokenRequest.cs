using System.Text.Json.Serialization;
using VTSPlugin.Pooling;

namespace VTSPlugin.Requests;

/// <remarks>
/// API guide: <see href="https://github.com/DenchiSoft/VTubeStudio#authentication"/>
/// </remarks>
[VTSJsonConstructibleWith(nameof(JsonConstruct))]
public sealed class VTSAuthenticationTokenRequest : VTSPacketData
{
    [JsonPropertyName("pluginName")] public string? PluginName { get; set; }
    [JsonPropertyName("pluginDeveloper")] public string? PluginDeveloper { get; set; }
    [JsonPropertyName("pluginIcon")] public string? PluginIcon { get; set; }

    /// <inheritdoc/>
    public override void Reset()
    {
        PluginName = default;
        PluginDeveloper = default;
        PluginIcon = default;
    }

    /// <seealso cref="VTSJsonConstructibleWithAttribute"/>
    static object JsonConstruct() => VTSPool.Rent<VTSAuthenticationTokenRequest>();
}