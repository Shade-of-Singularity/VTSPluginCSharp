using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using VTSPlugin.Pooling;

namespace VTSPlugin.Responses;

/// <inheritdoc cref="VTSFaceFoundResponse"/>
public readonly struct VTSStructFaceFoundResponse : IVTSPreservable<VTSFaceFoundResponse>, IDisposable
{
    /// <inheritdoc cref="VTSFaceFoundResponse.Found"/>
    [JsonPropertyName(VTSAPI.JsonPropertyNames.Found)] public bool Found { get; init; }

    public VTSStructFaceFoundResponse(ReadOnlySpan<byte> utf8json)
    {
        if (utf8json.Length < VTSAPI.MinimumJSONPacketDataLength) return;

        Utf8JsonReader reader = new(utf8json);
        while (reader.Read())
        {
            if (reader.TokenType != JsonTokenType.PropertyName)
                continue;

            if (reader.ValueTextEquals(VTSAPI.JsonPropertyNames.FoundBytes.Span))
            {
                reader.Read();
                Found = reader.GetBoolean();
            }
        }
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public VTSFaceFoundResponse Rent() => CopyTo(VTSPool.Rent<VTSFaceFoundResponse>());

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public VTSFaceFoundResponse Preserve() => CopyTo(new());

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public VTSFaceFoundResponse CopyTo(VTSFaceFoundResponse value)
    {
        value.Found = Found;
        return value;
    }

    /// <inheritdoc/>
    public void Dispose() { } // TODO: Release unmanaged resources.
}

/// <summary>
/// TODO
/// </summary>
/// <remarks>
/// API guide: <see href="https://github.com/DenchiSoft/VTubeStudio#checking-if-face-is-currently-found-by-tracker"/>
/// </remarks>
[VTSJsonConstructibleWith(nameof(JsonConstruct))]
public sealed class VTSFaceFoundResponse : VTSPacketData
{
    [JsonPropertyName(VTSAPI.JsonPropertyNames.Found)] public bool Found { get; set; }
    /// <inheritdoc/>
    public override void Reset()
    {
        Found = default;
    }

    /// <seealso cref="VTSJsonConstructibleWithAttribute"/>
    static object JsonConstruct() => VTSPool.Rent<VTSFaceFoundResponse>();
}
