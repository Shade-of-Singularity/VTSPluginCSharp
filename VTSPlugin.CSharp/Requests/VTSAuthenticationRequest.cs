using System.Text.Json.Serialization;
using VTSPlugin.Pooling;

namespace VTSPlugin.Requests;

/// <summary>
/// Request for authenticating VTS plugin from a previous session.
/// To start a new session, first request new token using <see cref="VTSAuthenticationTokenRequest"/>.
/// </summary>
/// <remarks>
/// API guide: <see href="https://github.com/DenchiSoft/VTubeStudio#authentication"/>
/// </remarks>
[VTSJsonConstructibleWith(nameof(JsonConstruct))]
public sealed class VTSAuthenticationRequest : VTSPacketData
{
    /// <summary>
    /// Display name of the plugin.
    /// </summary>
    [JsonPropertyName("pluginName")] public string? PluginName { get; set; }
    /// <summary>
    /// Developers working on this plugin. Shown together with <see cref="PluginName"/>.
    /// </summary>
    [JsonPropertyName("pluginDeveloper")] public string? PluginDeveloper { get; set; }
    /// <summary>
    /// Token, used for authenticating current session.
    /// </summary>
    [JsonPropertyName("authenticationToken")] public string? AuthenticationToken { get; set; }

    /// <inheritdoc/>
    public override void Reset()
    {
        PluginName = default;
        PluginDeveloper = default;
        AuthenticationToken = default;
    }

    /// <seealso cref="VTSJsonConstructibleWithAttribute"/>
    static object JsonConstruct() => VTSPool.Rent<VTSAuthenticationRequest>();
}