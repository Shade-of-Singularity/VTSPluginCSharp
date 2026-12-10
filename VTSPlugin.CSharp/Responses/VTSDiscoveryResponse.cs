using System.Text.Json.Serialization;
using VTSPlugin.Pooling;

namespace VTSPlugin.Responses;

[VTSJsonConstructibleWith(nameof(JsonConstruct))]
public sealed class VTSDiscoveryResponse : VTSPacketData
{
    [JsonPropertyName("active")] public bool Active { get; set; }
    [JsonPropertyName("port")] public ushort Port { get; set; }
    [JsonPropertyName("instanceID")] public string? InstanceID { get; set; }
    [JsonPropertyName("windowTitle")] public string? WindowTitle { get; set; }

    /// <inheritdoc/>
    public override void Reset()
    {
        Active = default;
        Port = default;
        InstanceID = default;
        WindowTitle = default;
    }

    /// <seealso cref="VTSJsonConstructibleWithAttribute"/>
    static object JsonConstruct() => VTSPool.Rent<VTSDiscoveryResponse>();
}
