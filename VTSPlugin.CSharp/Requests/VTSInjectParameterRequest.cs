using System.Text.Json.Serialization;
using VTSPlugin.Pooling;

namespace VTSPlugin.Requests;

[VTSJsonConstructibleWith(nameof(JsonConstruct))]
public sealed class VTSInjectParameterDataRequestData() : VTSPacketData
{
    [JsonPropertyName("faceFound")] public bool FaceFound { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonPropertyName("mode")] public string? Mode { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonPropertyName("parameterValues")] public List<ParameterValue>? ParameterValues { get; set; }

    /// <inheritdoc/>
    public override void Reset()
    {
        FaceFound = default;
        Mode = default;
        ParameterValues?.ClearTrim(512);
    }

    /// <seealso cref="VTSJsonConstructibleWithAttribute"/>
    static object JsonConstruct() => VTSPool.Rent<VTSInjectParameterDataRequestData>();

    public struct ParameterValue
    {
        [JsonPropertyName("id")] public string ID { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)]
        [JsonPropertyName("value")] public float Value { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)]
        [JsonPropertyName("weight")] public float Weight { get; set; }

        public override readonly string ToString() => this.ToLoggingString();
    }
}