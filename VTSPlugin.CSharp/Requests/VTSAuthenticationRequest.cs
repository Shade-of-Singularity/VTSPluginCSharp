using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using VTSPlugin.Pooling;

namespace VTSPlugin.Requests;

/// <inheritdoc cref="VTSAuthenticationRequest"/>
public readonly struct VTSStructAuthenticationRequest : IVTSPreservable<VTSAuthenticationRequest>, IVTSJsonSerializable, IDisposable
{
    /// <inheritdoc cref="VTSAuthenticationRequest.PluginName"/>
    [JsonPropertyName(VTSAPI.JsonPropertyNames.PluginName)] public string? PluginName { get; init; }

    /// <inheritdoc cref="VTSAuthenticationRequest.PluginDeveloper"/>
    [JsonPropertyName(VTSAPI.JsonPropertyNames.PluginDeveloper)] public string? PluginDeveloper { get; init; }

    /// <inheritdoc cref="VTSAuthenticationRequest.AuthenticationToken"/>
    [JsonPropertyName(VTSAPI.JsonPropertyNames.AuthenticationToken)] public string? AuthenticationToken { get; init; }

    /// <inheritdoc/>
    public void Serialize(Utf8JsonWriter writer)
    {
        writer.WriteStartObject();
        writer.WriteString(VTSAPI.JsonPropertyNames.PluginNameBytes.Span, PluginName);
        writer.WriteString(VTSAPI.JsonPropertyNames.PluginDeveloperBytes.Span, PluginDeveloper);
        writer.WriteString(VTSAPI.JsonPropertyNames.AuthenticationTokenBytes.Span, AuthenticationToken);
        writer.WriteEndObject();
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public VTSAuthenticationRequest Rent() => CopyTo(VTSPool.Rent<VTSAuthenticationRequest>());

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public VTSAuthenticationRequest Preserve() => CopyTo(new());

    /// <inheritdoc/>
    public VTSAuthenticationRequest CopyTo(VTSAuthenticationRequest value)
    {
        value.PluginName = PluginName;
        value.PluginDeveloper = PluginDeveloper;
        value.AuthenticationToken = AuthenticationToken;
        return value;
    }

    /// <inheritdoc/>
    public void Dispose() { }
}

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
    [JsonPropertyName(VTSAPI.JsonPropertyNames.PluginName)] public string? PluginName { get; set; }
    /// <summary>
    /// Developers working on this plugin. Shown together with <see cref="PluginName"/>.
    /// </summary>
    [JsonPropertyName(VTSAPI.JsonPropertyNames.PluginDeveloper)] public string? PluginDeveloper { get; set; }
    /// <summary>
    /// Token, used for authenticating current session.
    /// </summary>
    [JsonPropertyName(VTSAPI.JsonPropertyNames.AuthenticationToken)] public string? AuthenticationToken { get; set; }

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