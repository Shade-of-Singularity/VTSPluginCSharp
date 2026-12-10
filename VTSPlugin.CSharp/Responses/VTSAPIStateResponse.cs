using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using VTSPlugin.Pooling;
using VTSPlugin.Requests;

namespace VTSPlugin.Responses;

/// <inheritdoc cref="VTSAPIStateResponse"/>
public readonly struct VTSStructAPIStateResponse : IVTSPreservable<VTSAPIStateResponse>, IDisposable
{
    /// <inheritdoc cref="VTSAPIStateResponse.Active"/>
    [JsonPropertyName(VTSAPI.JsonPropertyNames.Active)] public bool Active { get; init; }

    /// <inheritdoc cref="VTSAPIStateResponse.VTubeStudioVersion"/>
    [JsonPropertyName(VTSAPI.JsonPropertyNames.VTubeStudioVersion)] public string? VTubeStudioVersion { get; init; }

    /// <inheritdoc cref="VTSAPIStateResponse.CurrentSessionAuthenticated"/>
    [JsonPropertyName(VTSAPI.JsonPropertyNames.CurrentSessionAuthenticated)] public bool CurrentSessionAuthenticated { get; init; }

    public VTSStructAPIStateResponse(ReadOnlySpan<byte> utf8json)
    {
        if (utf8json.IsEmpty) return;

        Utf8JsonReader reader = new(utf8json);
        while (reader.Read())
        {
            if (reader.TokenType != JsonTokenType.PropertyName)
                return;

            if (reader.ValueTextEquals(VTSAPI.JsonPropertyNames.ActiveBytes.Span))
            {
                reader.Read();
                Active = reader.GetBoolean();
            }
            if (reader.ValueTextEquals(VTSAPI.JsonPropertyNames.VTubeStudioVersionBytes.Span))
            {
                reader.Read();
                VTubeStudioVersion = reader.GetString();
            }
            if (reader.ValueTextEquals(VTSAPI.JsonPropertyNames.CurrentSessionAuthenticatedBytes.Span))
            {
                reader.Read();
                CurrentSessionAuthenticated = reader.GetBoolean();
            }
        }
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public VTSAPIStateResponse Rent() => CopyTo(VTSPool.Rent<VTSAPIStateResponse>());

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public VTSAPIStateResponse Preserve() => CopyTo(new());

    /// <inheritdoc/>
    public VTSAPIStateResponse CopyTo(VTSAPIStateResponse value)
    {
        value.Active = Active;
        value.VTubeStudioVersion = VTubeStudioVersion;
        value.CurrentSessionAuthenticated = CurrentSessionAuthenticated;
        return value;
    }

    /// <inheritdoc/>
    public void Dispose() { }
}

/// <summary>
/// Describes a state of a currently connected VTube Studio app.
/// </summary>
/// <remarks>
/// API guide: <see href="https://github.com/DenchiSoft/VTubeStudio#api-details"/>
/// </remarks>
[VTSJsonConstructibleWith(nameof(JsonConstruct))]
public sealed class VTSAPIStateResponse : VTSPacketData
{
    [JsonPropertyName(VTSAPI.JsonPropertyNames.Active)] public bool Active { get; set; }
    [JsonPropertyName(VTSAPI.JsonPropertyNames.VTubeStudioVersion)] public string? VTubeStudioVersion { get; set; }
    [JsonPropertyName(VTSAPI.JsonPropertyNames.CurrentSessionAuthenticated)] public bool CurrentSessionAuthenticated { get; set; }

    /// <inheritdoc/>
    public override void Reset()
    {
        Active = default;
        VTubeStudioVersion = default;
        CurrentSessionAuthenticated = default;
    }

    /// <seealso cref="VTSJsonConstructibleWithAttribute"/>
    static object JsonConstruct() => VTSPool.Rent<VTSAuthenticationRequest>();
}