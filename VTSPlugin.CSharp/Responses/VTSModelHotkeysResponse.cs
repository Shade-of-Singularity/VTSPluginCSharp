using System.Text.Json.Serialization;
using VTSPlugin.Pooling;

namespace VTSPlugin.Responses;

[VTSJsonConstructibleWith(nameof(JsonConstruct))]
public sealed class VTSModelHotkeysResponseData : VTSPacketData
{
    [JsonPropertyName("modelLoaded")] public bool ModelLoaded { get; set; }
    [JsonPropertyName("modelName")] public string? ModelName { get; set; }
    [JsonPropertyName("modelID")] public string? ModelID { get; set; }
    [JsonPropertyName("availableHotkeys")] public List<Hotkey>? AvailableHotkeys { get; set; }

    /// <inheritdoc/>
    public override void Reset()
    {
        ModelLoaded = default;
        ModelName = default;
        ModelID = default;
        AvailableHotkeys?.ClearTrim(512);
    }

    /// <seealso cref="VTSJsonConstructibleWithAttribute"/>
    static object JsonConstruct() => VTSPool.Rent<VTSModelHotkeysResponseData>();

    public struct Hotkey
    {
        [JsonPropertyName("name")] public string? Name { get; set; }
        [JsonPropertyName("type")] public string? Type { get; set; }
        [JsonPropertyName("description")] public string? Description { get; set; }
        [JsonPropertyName("file")] public string? File { get; set; }
        [JsonPropertyName("hotkeyID")] public string? HotkeyID { get; set; }
        [JsonPropertyName("onScreenButtonID")] public int OnScreenButtonID { get; set; }

        public override readonly string ToString() => this.ToLoggingString();
    }
}