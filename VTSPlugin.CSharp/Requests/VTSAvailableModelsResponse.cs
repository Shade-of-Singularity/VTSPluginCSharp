using System.Text.Json.Serialization;
using VTSPlugin.Pooling;

namespace VTSPlugin.Requests;

/// <remarks>
/// API guide: <see href="https://github.com/DenchiSoft/VTubeStudio#getting-a-list-of-available-vts-models"/>
/// </remarks>
[VTSJsonConstructibleWith(nameof(JsonConstruct))]
public sealed class VTSAvailableModelsResponse : VTSPacketData
{
    [JsonPropertyName("numberOfModels")] public int NumberOfModels { get; set; }
    [JsonPropertyName("availableModels")] public List<Model>? AvailableModels { get; set; }

    /// <inheritdoc/>
    public override void Reset()
    {
        NumberOfModels = default;
        AvailableModels?.ClearTrim(128);
    }

    /// <seealso cref="VTSJsonConstructibleWithAttribute"/>
    static object JsonConstruct() => VTSPool.Rent<VTSAvailableModelsResponse>();

    public struct Model
    {
        [JsonPropertyName("modelLoaded")] public bool ModelLoaded { get; set; }
        [JsonPropertyName("modelName")] public string? ModelName { get; set; }
        [JsonPropertyName("modelID")] public string? ModelID { get; set; }
        [JsonPropertyName("vtsModelName")] public string? VTSModelName { get; set; }
        [JsonPropertyName("vtsModelIconName")] public string? VTSModelIconName { get; set; }

        public override readonly string ToString() => this.ToLoggingString();
    }
}
