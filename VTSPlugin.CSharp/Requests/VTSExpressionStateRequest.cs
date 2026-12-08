using System.Text.Json.Serialization;
using VTSPlugin.Pooling;

namespace VTSPlugin.Requests;

[VTSJsonConstructibleWith(nameof(JsonConstruct))]
public sealed class VTSExpressionStateRequest : VTSPacketData
{
    [JsonPropertyName("details")] public bool Details { get; set; }
    [JsonPropertyName("expressionFile")] public string? ExpressionFile { get; set; }

    /// <inheritdoc/>
    public override void Reset()
    {
        Details = default;
        ExpressionFile = default;
    }

    /// <seealso cref="VTSJsonConstructibleWithAttribute"/>
    static object JsonConstruct() => VTSPool.Rent<VTSExpressionStateRequest>();
}
