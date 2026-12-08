using System.Text.Json.Serialization;
using VTSPlugin.Pooling;

namespace VTSPlugin.Requests;

[VTSJsonConstructibleWith(nameof(JsonConstruct))]
public sealed class VTSHotkeyTriggerRequest : VTSPacketData
{
    [JsonPropertyName("hotkeyID")] public string? HotkeyID { get; set; }
    [JsonPropertyName("itemInstanceID")] public string? ItemInstanceID { get; set; }

    /// <inheritdoc/>
    public override void Reset()
    {
        HotkeyID = default;
        ItemInstanceID = default;
    }

    /// <seealso cref="VTSJsonConstructibleWithAttribute"/>
    static object JsonConstruct() => VTSPool.Rent<VTSHotkeyTriggerRequest>();
}