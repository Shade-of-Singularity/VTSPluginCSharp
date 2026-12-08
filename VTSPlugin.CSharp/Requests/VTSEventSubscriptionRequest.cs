using System.Text.Json.Serialization;
using VTSPlugin.Pooling;

namespace VTSPlugin.Requests;

[VTSJsonConstructibleWith(nameof(JsonConstruct))]
public sealed class VTSEventSubscriptionRequest : VTSPacketData
{
    [JsonPropertyName("eventName")] public string? EventName { get; set; }
    [JsonPropertyName("subscribe")] public bool Subscribe { get; set; }
    [JsonPropertyName("config")] public VTSEventConfig? Config { get; set; }

    /// <inheritdoc/>
    public override void Reset()
    {
        EventName = default;
        Subscribe = default;
        Config = default;
    }

    /// <seealso cref="VTSJsonConstructibleWithAttribute"/>
    static object JsonConstruct() => VTSPool.Rent<VTSEventSubscriptionRequest>();
}