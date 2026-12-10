using System.Text.Json.Serialization;
using VTSPlugin.Pooling;

namespace VTSPlugin.Responses;

[VTSJsonConstructibleWith(nameof(JsonConstruct))]
public sealed class VTSCurrentModelsResponse : VTSPacketData
{
    [JsonPropertyName("modelLoaded")] public bool ModelLoaded { get; set; }
    [JsonPropertyName("modelName")] public string? ModelName { get; set; }
    [JsonPropertyName("modelID")] public string? ModelID { get; set; }
    [JsonPropertyName("vtsModelName")] public string? VTSModelName { get; set; }
    [JsonPropertyName("vtsModelIconName")] public string? VTSModelIconName { get; set; }
    [JsonPropertyName("live2DModelName")] public string? Live2DModelName { get; set; }
    [JsonPropertyName("modelLoadTime")] public int ModelLoadTime { get; set; }
    [JsonPropertyName("timeSinceModelLoaded")] public int TimeSinceModelLoaded { get; set; }
    [JsonPropertyName("numberOfLive2DParameters")] public int NumberOfLive2DParameters { get; set; }
    [JsonPropertyName("numberOfLive2DArtmeshes")] public int NumberOfLive2DArtmeshes { get; set; }
    [JsonPropertyName("hasPhysicsFile")] public bool HasPhysicsFile { get; set; }
    [JsonPropertyName("numberOfTextures")] public int NumberOfTextures { get; set; }
    [JsonPropertyName("textureResolution")] public int TextureResolution { get; set; }
    [JsonPropertyName("modelPosition")] public Position ModelPosition { get; set; }

    /// <inheritdoc/>
    public override void Reset()
    {
        ModelLoaded = default;
        ModelID = default;
        VTSModelName = default;
        VTSModelIconName = default;
        Live2DModelName = default;
        ModelLoadTime = default;
        TimeSinceModelLoaded = default;
        NumberOfLive2DParameters = default;
        NumberOfLive2DArtmeshes = default;
        HasPhysicsFile = default;
        NumberOfTextures = default;
        TextureResolution = default;
        ModelPosition = default;
    }

    /// <seealso cref="VTSJsonConstructibleWithAttribute"/>
    static object JsonConstruct() => VTSPool.Rent<VTSAvailableModelsResponse>();

    public struct Position
    {
        [JsonPropertyName("positionX")] public float PositionX { get; set; }
        [JsonPropertyName("positionY")] public float PositionY { get; set; }
        [JsonPropertyName("rotation")] public float Rotation { get; set; }
        [JsonPropertyName("size")] public float Size { get; set; }

        public override readonly string ToString() => this.ToLoggingString();
    }
}