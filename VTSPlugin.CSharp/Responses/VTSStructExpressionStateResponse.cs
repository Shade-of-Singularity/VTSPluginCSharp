using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using VTSPlugin.Pooling;

namespace VTSPlugin.Responses;

/// <inheritdoc cref="VTSExpressionStateResponse"/>
public struct VTSStructExpressionStateResponse
    : IEquatable<VTSStructExpressionStateResponse>, IVTSPreservable<VTSExpressionStateResponse>, IVTSJsonDeserializable, IVTSJsonSerializable, IDisposable
{
    /// <inheritdoc cref="VTSExpressionStateResponse.ModelLoaded"/>
    [JsonPropertyName("modelLoaded")] public bool ModelLoaded { get; set; }

    /// <inheritdoc cref="VTSExpressionStateResponse.ModelName"/>
    [JsonPropertyName("modelName")] public string? ModelName { get; set; }

    /// <inheritdoc cref="VTSExpressionStateResponse.ModelID"/>
    [JsonPropertyName("modelID")] public string? ModelID { get; set; }

    /// <inheritdoc cref="VTSExpressionStateResponse.Expressions"/>
    [JsonPropertyName("expressions")] public ReadOnlySpan<Expression> Expressions => m_Buffer.Span[m_ExpressionsRange]; // TODO: Implement buffer range reading.

    /// <summary>
    /// Deserializes VTSStructExpressionStateResponse from raw <paramref name="utf8json"/> bytes.
    /// </summary>
    public VTSStructExpressionStateResponse(ReadOnlySpan<byte> utf8json)
    {
        if (utf8json.Length < VTSAPI.MinimumJSONPacketDataLength) return;

        Utf8JsonReader reader = new(utf8json, VTSAPI.JsonReaderOptions);
        DeserializeInternal(ref reader);
    }

    /// <inheritdoc/>
    public void Deserialize(scoped ref Utf8JsonReader reader)
    {
        Reset();
        DeserializeInternal(ref reader);
    }

    void DeserializeInternal(scoped ref Utf8JsonReader reader)
    {
        while (reader.Read())
        {
            if (reader.TokenType != JsonTokenType.String)
                continue;

            if (reader.ValueTextEquals("modelLoaded"u8))
            {
                reader.Read();
                ModelLoaded = reader.GetBoolean();
            }
            else if (reader.ValueTextEquals("modelName"u8))
            {
                reader.Read();
                ModelName = reader.GetString();
            }
            else if (reader.ValueTextEquals("modelID"u8))
            {
                reader.Read();
                ModelID = reader.GetString();
            }
            else if (reader.ValueTextEquals("expressions"u8))
            {
                ArrayParsing: while (reader.Read())
                {
                    switch (reader.TokenType)
                    {
                        case JsonTokenType.EndObject: items.Push(in item); item = default; continue; // TODO: Change items type.
                        case JsonTokenType.EndArray: break ArrayParsing;
                        case JsonTokenType.PropertyName: break;
                        case JsonTokenType.Null: break ArrayParsing;
                        default: continue;
                    }

                    if (reader.ValueTextEquals("name"u8))
                    {
                        reader.Read();
                        item.Name = reader.GetString();
                    }
                    else if (reader.ValueTextEquals("file"u8))
                    {
                        reader.Read();
                        item.File = reader.GetString();
                    }
                    else if (reader.ValueTextEquals("active"u8))
                    {
                        reader.Read();
                        item.Active = reader.GetBoolean();
                    }
                    else if (reader.ValueTextEquals("deactivateWhenKeyIsLetGo"u8))
                    {
                        reader.Read();
                        item.DeactivateWhenKeyIsLetGo = reader.GetBoolean();
                    }
                    else if (reader.ValueTextEquals("autoDeactivateAfterSeconds"u8))
                    {
                        reader.Read();
                        item.AutoDeactivateAfterSeconds = reader.GetBoolean();
                    }
                    else if (reader.ValueTextEquals("secondsRemaining"u8))
                    {
                        reader.Read();
                        item.SecondsRemaining = reader.GetInt32();
                    }
                    else if (reader.ValueTextEquals("usedInHotkeys"u8))
                    {
                        ArrayParsing: while (reader.Read())
                        {
                            switch (reader.TokenType)
                            {
                                case JsonTokenType.EndObject: items.Push(in item); item = default; continue; // TODO: Change items type.
                                case JsonTokenType.EndArray: break ArrayParsing;
                                case JsonTokenType.PropertyName: break;
                                case JsonTokenType.Null: break ArrayParsing;
                                default: continue;
                            }

                            if (reader.ValueTextEquals("name"u8))
                            {
                                reader.Read();
                                item.Name = reader.GetString();
                            }
                            else if (reader.ValueTextEquals("id"u8))
                            {
                                reader.Read();
                                item.ID = reader.GetString();
                            }
                        }
                        // TODO: Store collection.
                        reader.Read();
                    }
                    else if (reader.ValueTextEquals("parameters"u8))
                    {
                        ArrayParsing: while (reader.Read())
                        {
                            switch (reader.TokenType)
                            {
                                case JsonTokenType.EndObject: items.Push(in item); item = default; continue; // TODO: Change items type.
                                case JsonTokenType.EndArray: break ArrayParsing;
                                case JsonTokenType.PropertyName: break;
                                case JsonTokenType.Null: break ArrayParsing;
                                default: continue;
                            }

                            if (reader.ValueTextEquals("name"u8))
                            {
                                reader.Read();
                                item.Name = reader.GetString();
                            }
                            else if (reader.ValueTextEquals("value"u8))
                            {
                                reader.Read();
                                item.Value = reader.GetInt32();
                            }
                        }
                        // TODO: Store collection.
                        reader.Read();
                    }
                }
                // TODO: Store collection.
                reader.Read();
            }
        }
    }

    /// <inheritdoc/>
    public readonly void Serialize(Utf8JsonWriter writer)
    {
        JsonSerializer.Serialize(writer, "123", VTSAPI.JsonOptions);
    }

    public void Reset()
    {
        throw new NotImplementedException();
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly VTSExpressionStateResponse Rent() => CopyTo(VTSPool.Rent<VTSExpressionStateResponse>());

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly VTSExpressionStateResponse Preserve() => CopyTo(new());

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly VTSExpressionStateResponse CopyTo(VTSExpressionStateResponse value)
    {
        value.ModelLoaded = ModelLoaded;
        value.ModelName = ModelName;
        value.ModelID = ModelID;
        value.Expressions ??= [];
        value.Expressions.AddRange(Expressions);
        return value;
    }

    /// <inheritdoc/>
    public readonly override string ToString() => this.ToLoggingString();

    /// <inheritdoc/>
    // TODO: Review hash code generation.
    public readonly override int GetHashCode() => HashCode.Combine(ModelLoaded, ModelName, ModelID, Expressions);

    /// <inheritdoc/>
    public readonly override bool Equals(object? obj) => obj is VTSStructExpressionStateResponse e && Equals(e);

    /// <inheritdoc/>
    public readonly bool Equals(VTSStructExpressionStateResponse other)
    {
        // TODO: Review equality generation.
        return other.ModelLoaded == ModelLoaded
            && other.ModelName == ModelName
            && other.ModelID == ModelID
            && other.Expressions.Length == Expressions.Length
            && other.Expressions.SequenceEqual(Expressions);
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(VTSStructExpressionStateResponse left, VTSStructExpressionStateResponse right) => left.Equals(right);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(VTSStructExpressionStateResponse left, VTSStructExpressionStateResponse right) => !left.Equals(right);
}
