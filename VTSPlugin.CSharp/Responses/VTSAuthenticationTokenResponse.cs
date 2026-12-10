using System.Text.Json.Serialization;
using VTSPlugin.Pooling;

namespace VTSPlugin.Responses;

/// <remarks>
/// API guide: <see href="https://github.com/DenchiSoft/VTubeStudio#authentication"/>
/// </remarks>
[VTSJsonConstructibleWith(nameof(JsonConstruct))]
public sealed class VTSAuthenticationTokenResponse : VTSPacketData
{
    [JsonPropertyName("authenticationToken")] public string? AuthenticationToken { get; set; }

    /// <inheritdoc/>
    public override void Reset()
    {
        AuthenticationToken = default;
    }

    /// <seealso cref="VTSJsonConstructibleWithAttribute"/>
    static object JsonConstruct() => VTSPool.Rent<VTSAuthenticationTokenResponse>();
}