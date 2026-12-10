using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using VTSPlugin.Pooling;
using VTSPlugin.Requests;

namespace VTSPlugin.Responses;

/// <remarks>
/// API guide: <see href="https://github.com/DenchiSoft/VTubeStudio#getting-a-list-of-available-vts-models"/>
/// </remarks>
public struct VTSStructAvailableModelsResponse : IVTSPreservable<VTSAvailableModelsResponse>, IDisposable
{
    /// <inheritdoc cref="VTSAvailableModelsResponse.NumberOfModels"/>
    [JsonPropertyName(VTSAPI.JsonPropertyNames.NumberOfModels)] public readonly int NumberOfModels { get; init; }

    /// <inheritdoc cref="VTSAvailableModelsResponse.AvailableModels"/>
    [JsonPropertyName(VTSAPI.JsonPropertyNames.AvailableModels)] public readonly ReadOnlySpan<VTSAvailableModelsResponse.Model> AvailableModels => m_AvailableModels.Span;

    PoolableBuffer<VTSAvailableModelsResponse.Model> m_AvailableModels;
    public VTSStructAvailableModelsResponse(ReadOnlySpan<byte> utf8json)
    {
        if (utf8json.IsEmpty) return;

        PoolableBuffer<VTSAvailableModelsResponse.Model> models = default;
        Utf8JsonReader reader = new(utf8json);
        while (reader.Read())
        {
            if (reader.TokenType != JsonTokenType.PropertyName)
                continue;

            if (reader.ValueTextEquals(VTSAPI.JsonPropertyNames.NumberOfModelsBytes.Span))
            {
                reader.Read();
                NumberOfModels = reader.GetInt32();
                models.EnsureCapacity(NumberOfModels);
            }
            else if (reader.ValueTextEquals(VTSAPI.JsonPropertyNames.AvailableModelsBytes.Span))
            {
                reader.Read();
                VTSAvailableModelsResponse.Model model = default;
                ArrayParsing: while (reader.Read()) // Consumes object bracket.
                {
                    switch (reader.TokenType)
                    {
                        case JsonTokenType.StartObject: continue; // Was already set to a default value.
                        case JsonTokenType.EndObject:
                            model = default;
                            continue;

                        case JsonTokenType.StartArray: continue;
                        case JsonTokenType.EndArray: break ArrayParsing;

                        case JsonTokenType.PropertyName: break; // Do name parsing.
                        default: continue;
                    }

                    if (reader.ValueTextEquals(VTSAPI.JsonPropertyNames.ModelLoadedBytes.Span))
                    {
                        reader.Read();
                        model.ModelLoaded = reader.GetBoolean();
                    }
                    else if (reader.ValueTextEquals(VTSAPI.JsonPropertyNames.ModelNameBytes.Span))
                    {
                        reader.Read();
                        model.ModelName = reader.GetString();
                    }
                    else if (reader.ValueTextEquals(VTSAPI.JsonPropertyNames.ModelIDBytes.Span))
                    {
                        reader.Read();
                        model.ModelID = reader.GetString();
                    }
                    else if (reader.ValueTextEquals(VTSAPI.JsonPropertyNames.VTSModelNameBytes.Span))
                    {
                        reader.Read();
                        model.VTSModelName = reader.GetString();
                    }
                    else if (reader.ValueTextEquals(VTSAPI.JsonPropertyNames.VTSModelIconNameBytes.Span))
                    {
                        reader.Read();
                        model.VTSModelIconName = reader.GetString();
                    }
                }
            }
        }

        m_AvailableModels = models;
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly VTSAvailableModelsResponse Rent() => CopyTo(VTSPool.Rent<VTSAvailableModelsResponse>());

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly VTSAvailableModelsResponse Preserve() => CopyTo(new());

    /// <inheritdoc/>
    public readonly VTSAvailableModelsResponse CopyTo(VTSAvailableModelsResponse value)
    {
        value.NumberOfModels = NumberOfModels;
        value.AvailableModels ??= [];
        value.AvailableModels.AddRange(AvailableModels);
        return value;
    }

    /// <inheritdoc/>
    public void Dispose() => m_AvailableModels.Dispose();
}

/// <remarks>
/// API guide: <see href="https://github.com/DenchiSoft/VTubeStudio#getting-a-list-of-available-vts-models"/>
/// </remarks>
[VTSJsonConstructibleWith(nameof(JsonConstruct))]
public sealed class VTSAvailableModelsResponse : VTSPacketData
{
    [JsonPropertyName(VTSAPI.JsonPropertyNames.NumberOfModels)] public int NumberOfModels { get; set; }
    [JsonPropertyName(VTSAPI.JsonPropertyNames.AvailableModels)] public List<Model>? AvailableModels { get; set; }

    /// <inheritdoc/>
    public override void Reset()
    {
        NumberOfModels = default;
        AvailableModels?.ClearTrim(256); // TODO: Consider using ListPool here instead, and retrieve/return items from it.
    }

    /// <seealso cref="VTSJsonConstructibleWithAttribute"/>
    static object JsonConstruct() => VTSPool.Rent<VTSAvailableModelsResponse>();

    /// <summary>
    /// Information about a specific VTube Studio model.
    /// </summary>
    public struct Model
    {
        [JsonPropertyName(VTSAPI.JsonPropertyNames.ModelLoaded)] public bool ModelLoaded { get; set; }
        [JsonPropertyName(VTSAPI.JsonPropertyNames.ModelName)] public string? ModelName { get; set; }
        [JsonPropertyName(VTSAPI.JsonPropertyNames.ModelID)] public string? ModelID { get; set; }
        [JsonPropertyName(VTSAPI.JsonPropertyNames.VTSModelName)] public string? VTSModelName { get; set; }
        [JsonPropertyName(VTSAPI.JsonPropertyNames.VTSModelIconName)] public string? VTSModelIconName { get; set; }
        public override readonly string ToString() => this.ToLoggingString();
    }
}
