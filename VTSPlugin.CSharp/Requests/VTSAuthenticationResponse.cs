using System.Text.Json.Serialization;
using VTSPlugin.Pooling;

namespace VTSPlugin.Requests;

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
    [JsonPropertyName("authenticated")] public bool Authenticated { get; set; }
    [JsonPropertyName("reason")] public string? Reason { get; set; }

    /// <inheritdoc/>
    public override void Reset()
    {
        Authenticated = default;
        Reason = default;
    }

    /// <seealso cref="VTSJsonConstructibleWithAttribute"/>
    static object JsonConstruct() => VTSPool.Rent<VTSAuthenticationResponse>();
}