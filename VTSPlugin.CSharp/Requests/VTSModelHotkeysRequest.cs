using System.Text.Json.Serialization;
using VTSPlugin.Pooling;

namespace VTSPlugin.Requests;

[VTSJsonConstructibleWith(nameof(JsonConstruct))]
public sealed class VTSModelHotkeysRequest : VTSPacketData
{
    [JsonPropertyName("modelID")] public string? ModelID { get; set; }
    [JsonPropertyName("live2DItemFileName")] public string? Live2DItemFileName { get; set; }

    /// <inheritdoc/>
    public override void Reset()
    {
        ModelID = default;
        Live2DItemFileName = default;
    }

    /// <seealso cref="VTSJsonConstructibleWithAttribute"/>
    static object JsonConstruct() => VTSPool.Rent<VTSModelHotkeysRequest>();
}