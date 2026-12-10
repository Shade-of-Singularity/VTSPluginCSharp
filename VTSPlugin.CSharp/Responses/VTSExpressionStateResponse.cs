using System.Text.Json.Serialization;
using VTSPlugin.Pooling;

namespace VTSPlugin.Responses;

[VTSJsonConstructibleWith(nameof(JsonConstruct))]
public sealed class VTSExpressionStateResponse : VTSPacketData
{
    [JsonPropertyName("modelID")] public string? ModelID { get; set; }
    [JsonPropertyName("modelName")] public string? ModelName { get; set; }
    [JsonPropertyName("modelLoaded")] public bool ModelLoaded { get; set; }
    [JsonPropertyName("expressions")] public List<Expression>? Expressions { get; set; }

    /// <inheritdoc/>
    public override void Reset()
    {
        ModelID = default;
        ModelName = default;
        ModelLoaded = default;
        Expressions?.ClearTrim(256);
    }

    /// <seealso cref="VTSJsonConstructibleWithAttribute"/>
    static object JsonConstruct() => VTSPool.Rent<VTSExpressionStateResponse>();

    public struct Expression
    {
        [JsonPropertyName("name")] public string? Name { get; set; }
        [JsonPropertyName("file")] public string? File { get; set; }
        [JsonPropertyName("active")] public bool Active { get; set; }
        [JsonPropertyName("deactivateWhenKeyIsLetGo")] public bool DeactivateWhenKeyIsLetGo { get; set; }
        [JsonPropertyName("autoDeactivateAfterSeconds")] public bool AutoDeactivateAfterSeconds { get; set; }
        [JsonPropertyName("secondsRemaining")] public float SecondsRemaining { get; set; }
        [JsonPropertyName("usedInHotkeys")] public Hotkey[]? UsedInHotkeys { get; set; }
        [JsonPropertyName("parameters")] public Parameter[]? Parameters { get; set; }

        public override readonly string ToString() => this.ToLoggingString();

        public struct Hotkey
        {
            [JsonPropertyName("name")] public string? Name { get; set; }
            [JsonPropertyName("id")] public string? ID { get; set; }

            public override readonly string ToString() => this.ToLoggingString();
        }

        public struct Parameter
        {
            [JsonPropertyName("name")] public string? Name { get; set; }
            [JsonPropertyName("value")] public float Value { get; set; }

            public override readonly string ToString() => this.ToLoggingString();
        }
    }
}