using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using VTSPlugin;
using VTSPlugin.Pooling;

namespace VTSPlugin.Requests;

/// <summary>
/// 
/// </summary>
/// <remarks>
/// API guide: https://github.com/DenchiSoft/VTubeStudio#removing-item-from-the-scene
/// </remarks>
public sealed class VTSItemUnloadRequest : VTSPacketData, IEquatable<VTSItemUnloadRequest>, IVTSJsonSerializable, IVTSJsonDeserializable, IVTSPoolable, IDisposable
{
    /// <summary>
    /// 
    /// </summary>
    [JsonPropertyName("unloadAllInScene")]
    public bool UnloadAllInScene { get; set; }

    /// <summary>
    /// 
    /// </summary>
    [JsonPropertyName("unloadAllLoadedByThisPlugin")]
    public bool UnloadAllLoadedByThisPlugin { get; set; }

    /// <summary>
    /// 
    /// </summary>
    [JsonPropertyName("allowUnloadingItemsLoadedByUserOrOtherPlugins")]
    public bool AllowUnloadingItemsLoadedByUserOrOtherPlugins { get; set; }

    /// <summary>
    /// 
    /// </summary>
    [JsonPropertyName("instanceIDs")]
    public List<string?>? InstanceIDs { get; set; }

    /// <summary>
    /// 
    /// </summary>
    [JsonPropertyName("fileNames")]
    public List<string?>? FileNames { get; set; }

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

            if (reader.ValueTextEquals("unloadAllInScene"u8))
            {
                reader.Read();
                UnloadAllInScene = reader.GetBoolean();
            }
            else if (reader.ValueTextEquals("unloadAllLoadedByThisPlugin"u8))
            {
                reader.Read();
                UnloadAllLoadedByThisPlugin = reader.GetBoolean();
            }
            else if (reader.ValueTextEquals("allowUnloadingItemsLoadedByUserOrOtherPlugins"u8))
            {
                reader.Read();
                AllowUnloadingItemsLoadedByUserOrOtherPlugins = reader.GetBoolean();
            }
            else if (reader.ValueTextEquals("instanceIDs"u8))
            {
                // TODO: Buffer writing.
                reader.ReadStringArray(ref w);
                // TODO: Store collection.
                reader.Read();
            }
            else if (reader.ValueTextEquals("fileNames"u8))
            {
                // TODO: Buffer writing.
                reader.ReadStringArray(ref w);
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
    public override string ToString() => this.ToLoggingString();

    /// <inheritdoc/>
    // TODO: Review hash code generation.
    public override int GetHashCode() => HashCode.Combine(UnloadAllInScene, UnloadAllLoadedByThisPlugin, AllowUnloadingItemsLoadedByUserOrOtherPlugins, InstanceIDs, FileNames);

    /// <inheritdoc/>
    public override bool Equals(object? obj) => Equals(obj as VTSItemUnloadRequest);

    /// <inheritdoc/>
    public bool Equals(VTSItemUnloadRequest? other)
    {
        // TODO: Review equality generation.
        return other is not null
            && other.UnloadAllInScene == UnloadAllInScene
            && other.UnloadAllLoadedByThisPlugin == UnloadAllLoadedByThisPlugin
            && other.AllowUnloadingItemsLoadedByUserOrOtherPlugins == AllowUnloadingItemsLoadedByUserOrOtherPlugins
            && other.InstanceIDs.SafeSequenceEqual(InstanceIDs)
            && other.FileNames.SafeSequenceEqual(FileNames);
    }

    /// <inheritdoc/>
    public override void Reset() { }

    /// <inheritdoc/>
    public void Dispose() { }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(VTSItemUnloadRequest left, VTSItemUnloadRequest right) => left.Equals(right);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(VTSItemUnloadRequest left, VTSItemUnloadRequest right) => !left.Equals(right);
}
