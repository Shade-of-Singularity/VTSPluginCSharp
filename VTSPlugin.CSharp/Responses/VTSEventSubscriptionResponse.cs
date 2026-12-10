using System.Text.Json.Serialization;
using VTSPlugin.Pooling;

namespace VTSPlugin.Responses;

[VTSJsonConstructibleWith(nameof(JsonConstruct))]
public sealed class VTSEventSubscriptionResponse : VTSPacketData
{
    [JsonPropertyName("subscribedEventCount")] public int SubscribedEventCount { get; set; }
    [JsonPropertyName("subscribedEvents")] public List<string>? SubscribedEvents { get; set; }

    /// <inheritdoc/>
    public override void Reset()
    {
        SubscribedEventCount = default;
        SubscribedEvents?.ClearTrim(512);
    }

    /// <seealso cref="VTSJsonConstructibleWithAttribute"/>
    static object JsonConstruct() => VTSPool.Rent<VTSEventSubscriptionResponse>();
}
