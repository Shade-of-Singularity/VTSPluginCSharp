using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using VTSPlugin.Pooling;

namespace VTSPlugin.Responses;

/// <inheritdoc cref="VTSCurrentModelResponse"/>
public readonly struct VTSStructCurrentModelResponse : IVTSPreservable<VTSCurrentModelResponse>, IDisposable
{
    /// <inheritdoc cref="VTSCurrentModelResponse.ModelLoaded"/>
    [JsonPropertyName(VTSAPI.JsonPropertyNames.ModelLoaded)] public bool ModelLoaded { get; init; }

    /// <inheritdoc cref="VTSCurrentModelResponse.ModelName"/>
    [JsonPropertyName(VTSAPI.JsonPropertyNames.ModelName)] public string? ModelName { get; init; }

    /// <inheritdoc cref="VTSCurrentModelResponse.ModelID"/>
    [JsonPropertyName(VTSAPI.JsonPropertyNames.ModelID)] public string? ModelID { get; init; }

    /// <inheritdoc cref="VTSCurrentModelResponse.VTSModelName"/>
    [JsonPropertyName(VTSAPI.JsonPropertyNames.VTSModelName)] public string? VTSModelName { get; init; }

    /// <inheritdoc cref="VTSCurrentModelResponse.VTSModelIconName"/>
    [JsonPropertyName(VTSAPI.JsonPropertyNames.VTSModelIconName)] public string? VTSModelIconName { get; init; }

    /// <inheritdoc cref="VTSCurrentModelResponse.Live2DModelName"/>
    [JsonPropertyName(VTSAPI.JsonPropertyNames.Live2DModelName)] public string? Live2DModelName { get; init; }

    /// <inheritdoc cref="VTSCurrentModelResponse.ModelLoadTime"/>
    [JsonPropertyName(VTSAPI.JsonPropertyNames.ModelLoadTime)] public float ModelLoadTime { get; init; }

    /// <inheritdoc cref="VTSCurrentModelResponse.TimeSinceModelLoaded"/>
    [JsonPropertyName(VTSAPI.JsonPropertyNames.TimeSinceModelLoaded)] public float TimeSinceModelLoaded { get; init; }

    /// <inheritdoc cref="VTSCurrentModelResponse.NumberOfLive2DParameters"/>
    [JsonPropertyName(VTSAPI.JsonPropertyNames.NumberOfLive2DParameters)] public float NumberOfLive2DParameters { get; init; }

    /// <inheritdoc cref="VTSCurrentModelResponse.NumberOfLive2DArtmeshes"/>
    [JsonPropertyName(VTSAPI.JsonPropertyNames.NumberOfLive2DArtmeshes)] public float NumberOfLive2DArtmeshes { get; init; }

    /// <inheritdoc cref="VTSCurrentModelResponse.HasPhysicsFile"/>
    [JsonPropertyName(VTSAPI.JsonPropertyNames.HasPhysicsFile)] public bool HasPhysicsFile { get; init; }

    /// <inheritdoc cref="VTSCurrentModelResponse.NumberOfTextures"/>
    [JsonPropertyName(VTSAPI.JsonPropertyNames.NumberOfTextures)] public float NumberOfTextures { get; init; }

    /// <inheritdoc cref="VTSCurrentModelResponse.TextureResolution"/>
    [JsonPropertyName(VTSAPI.JsonPropertyNames.TextureResolution)] public float TextureResolution { get; init; }

    /// <inheritdoc cref="VTSCurrentModelResponse.ModelPosition"/>
    [JsonPropertyName(VTSAPI.JsonPropertyNames.ModelPosition)] public object? ModelPosition { get; init; }

    public VTSStructCurrentModelResponse(ReadOnlySpan<byte> utf8json)
    {
        throw new NotImplementedException();
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public VTSCurrentModelResponse Rent() => CopyTo(VTSPool.Rent<VTSCurrentModelResponse>());

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public VTSCurrentModelResponse Preserve() => CopyTo(new());

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public VTSCurrentModelResponse CopyTo(VTSCurrentModelResponse value)
    {
        value.ModelLoaded = ModelLoaded;
        value.ModelName = ModelName;
        value.ModelID = ModelID;
        value.VTSModelName = VTSModelName;
        value.VTSModelIconName = VTSModelIconName;
        value.Live2DModelName = Live2DModelName;
        value.ModelLoadTime = ModelLoadTime;
        value.TimeSinceModelLoaded = TimeSinceModelLoaded;
        value.NumberOfLive2DParameters = NumberOfLive2DParameters;
        value.NumberOfLive2DArtmeshes = NumberOfLive2DArtmeshes;
        value.HasPhysicsFile = HasPhysicsFile;
        value.NumberOfTextures = NumberOfTextures;
        value.TextureResolution = TextureResolution;
        // TODO: Implement object copying for ModelPosition
        return value;
    }

    /// <inheritdoc/>
    public void Dispose() { } // TODO: Release unmanaged resources.
}

/// <summary>
/// TODO
/// </summary>
/// <remarks>
/// API guide: <see href="https://github.com/DenchiSoft/VTubeStudio#getting-the-currently-loaded-model"/>
/// </remarks>
[VTSJsonConstructibleWith(nameof(JsonConstruct))]
public sealed class VTSCurrentModelResponse : VTSPacketData
{
    [JsonPropertyName(VTSAPI.JsonPropertyNames.ModelLoaded)] public bool ModelLoaded { get; set; }
    [JsonPropertyName(VTSAPI.JsonPropertyNames.ModelName)] public string? ModelName { get; set; }
    [JsonPropertyName(VTSAPI.JsonPropertyNames.ModelID)] public string? ModelID { get; set; }
    [JsonPropertyName(VTSAPI.JsonPropertyNames.VTSModelName)] public string? VTSModelName { get; set; }
    [JsonPropertyName(VTSAPI.JsonPropertyNames.VTSModelIconName)] public string? VTSModelIconName { get; set; }
    [JsonPropertyName(VTSAPI.JsonPropertyNames.Live2DModelName)] public string? Live2DModelName { get; set; }
    [JsonPropertyName(VTSAPI.JsonPropertyNames.ModelLoadTime)] public float ModelLoadTime { get; set; }
    [JsonPropertyName(VTSAPI.JsonPropertyNames.TimeSinceModelLoaded)] public float TimeSinceModelLoaded { get; set; }
    [JsonPropertyName(VTSAPI.JsonPropertyNames.NumberOfLive2DParameters)] public float NumberOfLive2DParameters { get; set; }
    [JsonPropertyName(VTSAPI.JsonPropertyNames.NumberOfLive2DArtmeshes)] public float NumberOfLive2DArtmeshes { get; set; }
    [JsonPropertyName(VTSAPI.JsonPropertyNames.HasPhysicsFile)] public bool HasPhysicsFile { get; set; }
    [JsonPropertyName(VTSAPI.JsonPropertyNames.NumberOfTextures)] public float NumberOfTextures { get; set; }
    [JsonPropertyName(VTSAPI.JsonPropertyNames.TextureResolution)] public float TextureResolution { get; set; }
    [JsonPropertyName(VTSAPI.JsonPropertyNames.ModelPosition)] public object? ModelPosition { get; set; }

    /// <inheritdoc/>
    public override void Reset()
    {
        ModelLoaded = default;
        ModelName = default;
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
        // TODO: Implement object resetting for ModelPosition
    }

    /// <seealso cref="VTSJsonConstructibleWithAttribute"/>
    static object JsonConstruct() => VTSPool.Rent<VTSCurrentModelResponse>();

    public struct Position
    {
        [JsonPropertyName("positionX")] public float PositionX { get; set; }
        [JsonPropertyName("positionY")] public float PositionY { get; set; }
        [JsonPropertyName("rotation")] public float Rotation { get; set; }
        [JsonPropertyName("size")] public float Size { get; set; }

        public override readonly string ToString() => this.ToLoggingString();
    }
}
