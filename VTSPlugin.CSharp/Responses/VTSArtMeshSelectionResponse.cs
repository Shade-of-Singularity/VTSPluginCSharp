using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using VTSPlugin.Parsing;
using VTSPlugin.Pooling;

namespace VTSPlugin.Responses;

/// <inheritdoc cref="VTSArtMeshSelectionResponse"/>
public struct VTSStructArtMeshSelectionResponse : IVTSPreservable<VTSArtMeshSelectionResponse>, IDisposable
{
    /// <inheritdoc cref="VTSArtMeshSelectionResponse.Success"/>
    [JsonPropertyName(VTSAPI.JsonPropertyNames.Success)] public readonly bool Success { get; }

    /// <inheritdoc cref="VTSArtMeshSelectionResponse.ActiveArtMeshes"/>
    [JsonPropertyName(VTSAPI.JsonPropertyNames.ActiveArtMeshes)]
    public readonly ReadOnlySpan<string?> ActiveArtMeshes => m_Strings.Span[m_ActiveArtMeshesRange];

    /// <inheritdoc cref="VTSArtMeshSelectionResponse.InactiveArtMeshes"/>
    [JsonPropertyName(VTSAPI.JsonPropertyNames.InactiveArtMeshes)]
    public readonly ReadOnlySpan<string?> InactiveArtMeshes => m_Strings.Span[m_InactiveArtMeshesRange];

    PoolableBuffer<string?> m_Strings;
    readonly Range m_ActiveArtMeshesRange;
    readonly Range m_InactiveArtMeshesRange;
    public VTSStructArtMeshSelectionResponse(ReadOnlySpan<byte> utf8json)
    {
        if (utf8json.IsEmpty) return;

        PoolableBuffer<string?> strings = default;
        Utf8JsonReader reader = new(utf8json);
        while (reader.Read())
        {
            if (reader.TokenType != JsonTokenType.PropertyName)
                continue;

            if (reader.ValueTextEquals(VTSAPI.JsonPropertyNames.SuccessBytes.Span))
            {
                reader.Read();
                Success = reader.GetBoolean();
            }
            else if (reader.ValueTextEquals(VTSAPI.JsonPropertyNames.ActiveArtMeshesBytes.Span))
            {
                reader.Read();
                var w = strings.GetWriter();
                ArrayParsing: while (reader.Read()) // Skips start array.
                {
                    switch (reader.TokenType)
                    {
                        case JsonTokenType.EndArray: break ArrayParsing;
                        case JsonTokenType.String: w.Push(reader.GetString()); continue;
                        default: VTSJsonParsingHelpers.ThrowExpectedString(reader.TokenType); break;
                    }
                }

                m_ActiveArtMeshesRange = w.Range;
            }
            else if (reader.ValueTextEquals(VTSAPI.JsonPropertyNames.InactiveArtMeshesBytes.Span))
            {
                reader.Read();
                var w = strings.GetWriter();
                ArrayParsing: while (reader.Read())
                {
                    switch (reader.TokenType)
                    {
                        case JsonTokenType.EndArray: break ArrayParsing;
                        case JsonTokenType.String: w.Push(reader.GetString()); continue;
                        default: VTSJsonParsingHelpers.ThrowExpectedString(reader.TokenType); break;
                    }
                }

                m_InactiveArtMeshesRange = w.Range;
            }
        }

        m_Strings = strings;
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly VTSArtMeshSelectionResponse Rent() => CopyTo(VTSPool.Rent<VTSArtMeshSelectionResponse>());

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly VTSArtMeshSelectionResponse Preserve() => CopyTo(new());

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly VTSArtMeshSelectionResponse CopyTo(VTSArtMeshSelectionResponse value)
    {
        value.Success = Success;
        value.ActiveArtMeshes ??= [];
        value.ActiveArtMeshes.AddRange(ActiveArtMeshes);
        value.InactiveArtMeshes ??= [];
        value.InactiveArtMeshes.AddRange(InactiveArtMeshes);
        return value;
    }

    /// <inheritdoc/>
    public void Dispose() => m_Strings.Dispose();
}

/// <summary>
/// TODO
/// </summary>
/// <remarks>
/// API guide: <see href="https://github.com/DenchiSoft/VTubeStudio#asking-user-to-select-artmeshes"/>
/// </remarks>
[VTSJsonConstructibleWith(nameof(JsonConstruct))]
public sealed class VTSArtMeshSelectionResponse : VTSPacketData
{
    [JsonPropertyName(VTSAPI.JsonPropertyNames.Success)] public bool Success { get; set; }
    [JsonPropertyName(VTSAPI.JsonPropertyNames.ActiveArtMeshes)] public List<string?>? ActiveArtMeshes { get; set; }
    [JsonPropertyName(VTSAPI.JsonPropertyNames.InactiveArtMeshes)] public List<string?>? InactiveArtMeshes { get; set; }

    /// <inheritdoc/>
    public override void Reset()
    {
        Success = default;
        ActiveArtMeshes?.ClearTrim(1024);
        InactiveArtMeshes?.ClearTrim(1024);
    }

    /// <seealso cref="VTSJsonConstructibleWithAttribute"/>
    static object JsonConstruct() => VTSPool.Rent<VTSArtMeshSelectionResponse>();
}
