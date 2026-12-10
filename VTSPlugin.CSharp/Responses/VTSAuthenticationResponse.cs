using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using VTSPlugin.Pooling;
using VTSPlugin.Requests;

namespace VTSPlugin.Responses;

/// <inheritdoc cref="VTSAuthenticationResponse"/>
public readonly struct VTSStackAuthenticationResponse : IVTSPreservable<VTSAuthenticationResponse>, IDisposable
{
    /// <inheritdoc cref="VTSAuthenticationResponse.Authenticated"/>
    [JsonPropertyName(VTSAPI.JsonPropertyNames.Authenticated)] public bool Authenticated { get; init; }

    /// <inheritdoc cref="VTSAuthenticationResponse.Reason"/>
    [JsonPropertyName(VTSAPI.JsonPropertyNames.Reason)] public string? Reason { get; init; }
    public VTSStackAuthenticationResponse(ReadOnlySpan<byte> span)
    {
        if (span.IsEmpty) return;

        Utf8JsonReader reader = new(span, VTSAPI.JsonReaderOptions);
        while (reader.Read())
        {
            if (reader.TokenType != JsonTokenType.PropertyName)
                continue;

            if (reader.ValueTextEquals(VTSAPI.JsonPropertyNames.AuthenticatedBytes.Span))
            {
                reader.Read();
                Authenticated = reader.GetBoolean();
            }
            else if (reader.ValueTextEquals(VTSAPI.JsonPropertyNames.ReasonBytes.Span))
            {
                reader.Read();
                Reason = reader.GetString();
            }
        }
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public VTSAuthenticationResponse Rent() => CopyTo(VTSPool.Rent<VTSAuthenticationResponse>());

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public VTSAuthenticationResponse Preserve() => CopyTo(new());

    /// <inheritdoc/>
    public VTSAuthenticationResponse CopyTo(VTSAuthenticationResponse value)
    {
        value.Authenticated = Authenticated;
        value.Reason = Reason;
        return value;
    }

    /// <inheritdoc/>
    public void Dispose() { }
}

/// <summary>
/// Response packet for <see cref="VTSAuthenticationRequest"/>.
/// Describes whether session was authenticated or not.
/// If not - provides reason in <see cref="Reason"/>, which can be logged or displayed to the user.
/// </summary>
/// <remarks>
/// API guide: <see href="https://github.com/DenchiSoft/VTubeStudio#authentication"/>
/// </remarks>
[VTSJsonConstructibleWith(nameof(JsonConstruct))]
public sealed class VTSAuthenticationResponse : VTSPacketData
{
    [JsonPropertyName(VTSAPI.JsonPropertyNames.Authenticated)] public bool Authenticated { get; set; }
    [JsonPropertyName(VTSAPI.JsonPropertyNames.Reason)] public string? Reason { get; set; }

    /// <inheritdoc/>
    public override void Reset()
    {
        Authenticated = default;
        Reason = default;
    }

    /// <seealso cref="VTSJsonConstructibleWithAttribute"/>
    static object JsonConstruct() => VTSPool.Rent<VTSAuthenticationResponse>();
}