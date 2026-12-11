using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using VTSPlugin.Pooling;

namespace VTSPlugin.Responses;

/// <inheritdoc cref="VTSInputParameterListResponse"/>
public readonly struct VTSStructInputParameterListResponse : IVTSPreservable<VTSInputParameterListResponse>, IDisposable
{
    /// <inheritdoc cref="VTSInputParameterListResponse.ModelLoaded"/>
    [JsonPropertyName(VTSAPI.JsonPropertyNames.ModelLoaded)] public bool ModelLoaded { get; init; }

    /// <inheritdoc cref="VTSInputParameterListResponse.ModelName"/>
    [JsonPropertyName(VTSAPI.JsonPropertyNames.ModelName)] public string? ModelName { get; init; }

    /// <inheritdoc cref="VTSInputParameterListResponse.ModelID"/>
    [JsonPropertyName(VTSAPI.JsonPropertyNames.ModelID)] public string? ModelID { get; init; }

    /// <inheritdoc cref="VTSInputParameterListResponse.CustomParameters"/>
    [JsonPropertyName(VTSAPI.JsonPropertyNames.CustomParameters)] public object?[] CustomParameters { get; init; }

    /// <inheritdoc cref="VTSInputParameterListResponse.DefaultParameters"/>
    [JsonPropertyName(VTSAPI.JsonPropertyNames.DefaultParameters)] public object?[] DefaultParameters { get; init; }

    public VTSStructInputParameterListResponse(ReadOnlySpan<byte> utf8json)
    {
        throw new NotImplementedException();
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public VTSInputParameterListResponse Rent() => CopyTo(VTSPool.Rent<VTSInputParameterListResponse>());

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public VTSInputParameterListResponse Preserve() => CopyTo(new());

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public VTSInputParameterListResponse CopyTo(VTSInputParameterListResponse value)
    {
        value.ModelLoaded = ModelLoaded;
        value.ModelName = ModelName;
        value.ModelID = ModelID;
        // TODO: Implement array copying for CustomParameters
        // TODO: Implement array copying for DefaultParameters
        return value;
    }

    /// <inheritdoc/>
    public void Dispose() { } // TODO: Release unmanaged resources.
}

/// <summary>
/// TODO
/// </summary>
/// <remarks>
/// API guide: <see href="https://github.com/DenchiSoft/VTubeStudio#requesting-list-of-available-tracking-parameters"/>
/// </remarks>
[VTSJsonConstructibleWith(nameof(JsonConstruct))]
public sealed class VTSInputParameterListResponse : VTSPacketData
{
    [JsonPropertyName(VTSAPI.JsonPropertyNames.ModelLoaded)] public bool ModelLoaded { get; set; }
    [JsonPropertyName(VTSAPI.JsonPropertyNames.ModelName)] public string? ModelName { get; set; }
    [JsonPropertyName(VTSAPI.JsonPropertyNames.ModelID)] public string? ModelID { get; set; }
    [JsonPropertyName(VTSAPI.JsonPropertyNames.CustomParameters)] public object?[]? CustomParameters { get; set; }
    [JsonPropertyName(VTSAPI.JsonPropertyNames.DefaultParameters)] public object?[]? DefaultParameters { get; set; }

    /// <inheritdoc/>
    public override void Reset()
    {
        ModelLoaded = default;
        ModelName = default;
        ModelID = default;
        // TODO: Implement array resetting for CustomParameters
        // TODO: Implement array resetting for DefaultParameters
    }

    /// <seealso cref="VTSJsonConstructibleWithAttribute"/>
    static object JsonConstruct() => VTSPool.Rent<VTSInputParameterListResponse>();
}
