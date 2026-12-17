using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using VTSPlugin.Pooling;

namespace VTSPlugin.Requests;

/// <inheritdoc cref="VTSItemUnloadRequest"/>
public struct VTSStructItemUnloadRequest : IEquatable<VTSStructItemUnloadRequest>, IVTSPreservable<VTSItemUnloadRequest>, IVTSJsonSerializable, IDisposable
{
    /// <inheritdoc cref="VTSItemUnloadRequest.UnloadAllInScene"/>
    [JsonPropertyName("unloadAllInScene")] public bool UnloadAllInScene { get; set; }

    /// <inheritdoc cref="VTSItemUnloadRequest.UnloadAllLoadedByThisPlugin"/>
    [JsonPropertyName("unloadAllLoadedByThisPlugin")] public bool UnloadAllLoadedByThisPlugin { get; set; }

    /// <inheritdoc cref="VTSItemUnloadRequest.AllowUnloadingItemsLoadedByUserOrOtherPlugins"/>
    [JsonPropertyName("allowUnloadingItemsLoadedByUserOrOtherPlugins")] public bool AllowUnloadingItemsLoadedByUserOrOtherPlugins { get; set; }

    /// <inheritdoc cref="VTSItemUnloadRequest.InstanceIDs"/>
    [JsonPropertyName("instanceIDs")]
    public ReadOnlySpan<string?> InstanceIDs
    {
        readonly get => Strings.AsSpan(InstanceIDsRange);
        set
        {
            int delta = Strings.Swap(InstanceIDsRange, value);
            // Updates ranges that happens to be after this range.
            if (InstanceIDsRange.Start < FileNamesRange.Start)
                FileNamesRange = new(FileNamesRange.Start + delta, FileNamesRange.Length);
            InstanceIDsRange = new(InstanceIDsRange.Start, InstanceIDsRange.Length + delta);
        }
    }

    /// <inheritdoc cref="VTSItemUnloadRequest.FileNames"/>
    [JsonPropertyName("fileNames")]
    public ReadOnlySpan<string?> FileNames
    {
        readonly get => Strings.AsSpan(FileNamesRange);
        set
        {
            int delta = Strings.Swap(InstanceIDsRange, value);
            // Updates ranges that happens to be after this range.
            if (FileNamesRange.Start < InstanceIDsRange.Start)
                InstanceIDsRange = new(InstanceIDsRange.Start + delta, InstanceIDsRange.Length);
            FileNamesRange = new(FileNamesRange.Start, FileNamesRange.Length + delta);
        }
    }

    PoolableBuffer<string?> Strings;
    LengthRange InstanceIDsRange, FileNamesRange;
    /// <summary>
    /// Constructor for deserializing VTSStructItemUnloadRequest from raw <paramref name="utf8json"/> bytes.
    /// </summary>
    public VTSStructItemUnloadRequest(ReadOnlySpan<byte> utf8json)
    {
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
                Strings.Track();
                Strings.ReadStringArray(ref reader);
                InstanceIDsRange = Strings.TrackedRange;
            }
            else if (reader.ValueTextEquals("fileNames"u8))
            {
                Strings.Track();
                Strings.ReadStringArray(ref reader);
                FileNamesRange = Strings.TrackedRange;
            }
        }
    }

    /// <inheritdoc/>
    public void Serialize(Utf8JsonWriter writer)
    {
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly VTSItemUnloadRequest Rent() => CopyTo(VTSPool.Rent<VTSItemUnloadRequest>());

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly VTSItemUnloadRequest Preserve() => CopyTo(new());

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly VTSItemUnloadRequest CopyTo(VTSItemUnloadRequest value)
    {
        value.UnloadAllInScene = UnloadAllInScene;
        value.UnloadAllLoadedByThisPlugin = UnloadAllLoadedByThisPlugin;
        value.AllowUnloadingItemsLoadedByUserOrOtherPlugins = AllowUnloadingItemsLoadedByUserOrOtherPlugins;
        value.InstanceIDs ??= [];
        value.InstanceIDs.AddRange(InstanceIDs);
        value.FileNames ??= [];
        value.FileNames.AddRange(FileNames);
        return value;
    }

    /// <inheritdoc/>
    public readonly override string ToString() => this.ToLoggingString();

    /// <inheritdoc/>
    public readonly override int GetHashCode() => 0;

    /// <inheritdoc/>
    public readonly override bool Equals(object? obj) => obj is VTSStructItemUnloadRequest e && Equals(e);

    /// <inheritdoc/>
    public readonly bool Equals(VTSStructItemUnloadRequest other)
    {
        return other.UnloadAllInScene == UnloadAllInScene
            && other.UnloadAllLoadedByThisPlugin == UnloadAllLoadedByThisPlugin
            && other.AllowUnloadingItemsLoadedByUserOrOtherPlugins == AllowUnloadingItemsLoadedByUserOrOtherPlugins
            && other.Strings.Count == other.Strings.Count
            && other.Strings.Span.SequenceEqual(Strings.Span);
    }

    /// <inheritdoc/>
    public void Dispose()
    {
        Strings.Dispose();
        Strings = default;
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(VTSStructItemUnloadRequest left, VTSStructItemUnloadRequest right) => left.Equals(right);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(VTSStructItemUnloadRequest left, VTSStructItemUnloadRequest right) => !left.Equals(right);
}
