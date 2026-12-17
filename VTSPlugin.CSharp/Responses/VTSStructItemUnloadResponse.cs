using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using VTSPlugin.Pooling;
using VTSPlugin.Responses;

namespace VTSPlugin;

/// <inheritdoc cref="VTSItemUnloadResponse"/>
public struct VTSStructItemUnloadResponse : IEquatable<VTSStructItemUnloadResponse>, IVTSPreservable<VTSItemUnloadResponse>, IVTSJsonSerializable, IDisposable
{
    /// <inheritdoc cref="VTSItemUnloadResponse.UnloadedItems"/>
    [JsonPropertyName("unloadedItems")]
    public ReadOnlySpan<VTSUnloadedItem> UnloadedItems => m_Buffer.Span[m_UnloadedItemsRange]; // TODO: Implement buffer range reading.



    /// <summary>
    /// Constructor for deserializing VTSStructItemUnloadResponse from raw <paramref name="utf8json"/> bytes.
    /// </summary>
    public VTSStructItemUnloadResponse(ReadOnlySpan<byte> utf8json)
    {
        if (utf8json.Length < VTSAPI.MinimumJSONPacketDataLength) return;

        Utf8JsonReader reader = new(utf8json, VTSAPI.JsonReaderOptions);
        while (reader.Read())
        {
            if (reader.TokenType != JsonTokenType.String)
                continue;

            if (reader.ValueTextEquals("unloadedItems"u8))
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

                    if (reader.ValueTextEquals("instanceID"u8))
                    {
                        reader.Read();
                        item.InstanceID = reader.GetString();
                    }
                    else if (reader.ValueTextEquals("fileName"u8))
                    {
                        reader.Read();
                        item.FileName = reader.GetString();
                    }
                }
                // TODO: Store collection.
                reader.Read();
            }
        }
    }

    /// <inheritdoc/>
    public void Serialize(Utf8JsonWriter writer)
    {
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly VTSItemUnloadResponse Rent() => CopyTo(VTSPool.Rent<VTSItemUnloadResponse>());

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly VTSItemUnloadResponse Preserve() => CopyTo(new());

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly VTSItemUnloadResponse CopyTo(VTSItemUnloadResponse value)
    {
        value.UnloadedItems ??= [];
        value.UnloadedItems.AddRange(UnloadedItems);
        return value;
    }

    /// <inheritdoc/>
    public readonly override string ToString() => this.ToLoggingString();

    /// <inheritdoc/>
    // TODO: Review hash code generation.
    public readonly override int GetHashCode() => HashCode.Combine(UnloadedItems);

    /// <inheritdoc/>
    public readonly override bool Equals(object? obj) => obj is VTSStructItemUnloadResponse e && Equals(e);

    /// <inheritdoc/>
    public readonly bool Equals(VTSStructItemUnloadResponse other)
    {
        // TODO: Review equality generation.
        return other.UnloadedItems.Length == UnloadedItems.Length
            && other.UnloadedItems.SequenceEqual(UnloadedItems);
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(VTSStructItemUnloadResponse left, VTSStructItemUnloadResponse right) => left.Equals(right);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(VTSStructItemUnloadResponse left, VTSStructItemUnloadResponse right) => !left.Equals(right);
}
