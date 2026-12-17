using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using VTSPlugin.Pooling;

namespace VTSPlugin.Responses;

/// <summary>
/// Unloaded item information for <see cref="VTSItemUnloadResponse"/> and <see cref="VTSStructItemUnloadResponse"/>.
/// </summary>
/// <remarks>
/// API guide: https://github.com/DenchiSoft/VTubeStudio#removing-item-from-the-scene
/// </remarks>
public struct VTSUnloadedItem
{
    [JsonPropertyName("instanceID")] public string? InstanceID { get; set; }
    [JsonPropertyName("fileName")] public string? FileName { get; set; }
}

/// <summary>
/// 
/// </summary>
/// <remarks>
/// API guide: https://github.com/DenchiSoft/VTubeStudio#removing-item-from-the-scene
/// </remarks>
public sealed class VTSItemUnloadResponse
    : VTSPacketData, IEquatable<VTSItemUnloadResponse>, IVTSJsonSerializable, IVTSJsonDeserializable, IVTSPoolable, IDisposable
{
    /// <summary>
    /// 
    /// </summary>
    [JsonPropertyName("unloadedItems")]
    public List<VTSUnloadedItem>? UnloadedItems { get; set; }

    /// <inheritdoc/>
    public void Deserialize(ReadOnlySpan<byte> utf8json)
    {
        /// Note: Yes, this results in Reset being called twice.
        /// (1) when you return instance to VTSPool.
        /// (2) when you then Rent it, and Deserialize into it again.
        /// Note: No, we wont be split it into two separate Release and Reset methods for a time being.
        /// This will make system very fragile and API excessively verbose.
        Reset();

        if (utf8json.Length < VTSAPI.MinimumJSONPacketDataLength) return;

        Utf8JsonReader reader = new(utf8json, VTSAPI.JsonReaderOptions);
        while (reader.Read())
        {
            if (reader.TokenType != JsonTokenType.String)
                continue;

            if (reader.ValueTextEquals("unloadedItems"u8))
            {
                VTSUnloadedItem item = default;
                ArrayParsing: while (reader.Read())
                {
                    switch (reader.TokenType)
                    {
                        case JsonTokenType.EndObject: UnloadedItems ??= []; UnloadedItems.Add(item); item = default; continue;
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
                UnloadedItems ??= [];
                UnloadedItems.Add(item);
                reader.Read();
            }
        }
    }

    /// <inheritdoc/>
    public void Serialize(Utf8JsonWriter writer)
    {
    }

    /// <inheritdoc/>
    public override string ToString() => this.ToLoggingString();

    /// <inheritdoc/>
    // TODO: Review hash code generation.
    public override int GetHashCode() => HashCode.Combine(UnloadedItems);

    /// <inheritdoc/>
    public override bool Equals(object? obj) => Equals(obj as VTSItemUnloadResponse);

    /// <inheritdoc/>
    public bool Equals(VTSItemUnloadResponse? other)
    {
        // TODO: Review equality generation.
        return other is not null
            && other.UnloadedItems.SafeSequenceEqual(UnloadedItems);
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(VTSItemUnloadResponse left, VTSItemUnloadResponse right) => left.Equals(right);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(VTSItemUnloadResponse left, VTSItemUnloadResponse right) => !left.Equals(right);
}
