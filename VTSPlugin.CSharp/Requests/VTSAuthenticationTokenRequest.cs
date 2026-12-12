using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using VTSPlugin.Pooling;

namespace VTSPlugin.Requests;

/// <inheritdoc cref="VTSAuthenticationTokenRequest"/>
public readonly struct VTSStructAuthenticationTokenRequest : IVTSPreservable<VTSAuthenticationTokenRequest>, IVTSJsonSerializable, IDisposable
{
    /// <inheritdoc cref="VTSAuthenticationTokenRequest.PluginName"/>
    [JsonPropertyName(VTSAPI.JsonPropertyNames.PluginName)] public string? PluginName { get; init; }

    /// <inheritdoc cref="VTSAuthenticationTokenRequest.PluginDeveloper"/>
    [JsonPropertyName(VTSAPI.JsonPropertyNames.PluginDeveloper)] public string? PluginDeveloper { get; init; }

    /// <inheritdoc cref="VTSAuthenticationTokenRequest.PluginIcon"/>
    [JsonPropertyName(VTSAPI.JsonPropertyNames.PluginIcon)] public string? PluginIcon { get; init; }

    /// <inheritdoc/>
    public void Serialize(Utf8JsonWriter writer)
    {
        writer.WriteStartObject();
        writer.WriteString(VTSAPI.JsonPropertyNames.PluginNameBytes.Span, PluginName);
        writer.WriteString(VTSAPI.JsonPropertyNames.PluginDeveloperBytes.Span, PluginDeveloper);
        writer.WriteString(VTSAPI.JsonPropertyNames.PluginIconBytes.Span, PluginIcon);
        writer.WriteEndObject();
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public VTSAuthenticationTokenRequest Rent() => CopyTo(VTSPool.Rent<VTSAuthenticationTokenRequest>());

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public VTSAuthenticationTokenRequest Preserve() => CopyTo(new());

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public VTSAuthenticationTokenRequest CopyTo(VTSAuthenticationTokenRequest value)
    {
        value.PluginName = PluginName;
        value.PluginDeveloper = PluginDeveloper;
        value.PluginIcon = PluginIcon;
        return value;
    }

    /// <inheritdoc/>
    public void Dispose() { } // TODO: Release unmanaged resources.
}

/// <summary>
/// TODO
/// </summary>
/// <remarks>
/// API guide: <see href="https://github.com/DenchiSoft/VTubeStudio#authentication"/>
/// </remarks>
[VTSJsonConstructibleWith(nameof(JsonConstruct))]
public sealed class VTSAuthenticationTokenRequest : VTSPacketData
{
    [JsonPropertyName(VTSAPI.JsonPropertyNames.PluginName)] public string? PluginName { get; set; }
    [JsonPropertyName(VTSAPI.JsonPropertyNames.PluginDeveloper)] public string? PluginDeveloper { get; set; }
    [JsonPropertyName(VTSAPI.JsonPropertyNames.PluginIcon)] public string? PluginIcon { get; set; }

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
