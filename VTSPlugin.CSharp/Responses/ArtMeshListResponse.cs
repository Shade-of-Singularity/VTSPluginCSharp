using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using VTSPlugin.Pooling;

namespace VTSPlugin.Responses;

/// <inheritdoc cref="VTSArtMeshListResponse"/>
public struct VTSStructArtMeshListResponse : IEquatable<VTSStructArtMeshListResponse>, IVTSPreservable<VTSArtMeshListResponse>, IDisposable
{
    /// <inheritdoc cref="VTSArtMeshListResponse.ModelLoaded"/>
    [JsonPropertyName(VTSAPI.JsonPropertyNames.ModelLoaded)]
    public readonly bool ModelLoaded { get; init; }

    /// <inheritdoc cref="VTSArtMeshListResponse.NumberOfArtMeshNames"/>
    [JsonPropertyName(VTSAPI.JsonPropertyNames.NumberOfArtMeshNames)]
    public readonly int NumberOfArtMeshNames { get; init; }

    /// <inheritdoc cref="VTSArtMeshListResponse.NumberOfArtMeshTags"/>
    [JsonPropertyName(VTSAPI.JsonPropertyNames.NumberOfArtMeshTags)]
    public readonly int NumberOfArtMeshTags { get; init; }

    /// <inheritdoc cref="VTSArtMeshListResponse.ArtMeshNames"/>
    [JsonPropertyName(VTSAPI.JsonPropertyNames.ArtMeshNames)]
    public readonly ReadOnlySpan<string?> ArtMeshNames => m_Strings.Span[m_ArtMeshNames];

    /// <inheritdoc cref="VTSArtMeshListResponse.ArtMeshTags"/>
    [JsonPropertyName(VTSAPI.JsonPropertyNames.ArtMeshTags)]
    public readonly ReadOnlySpan<string?> ArtMeshTags => m_Strings.Span[m_ArtMeshTags];

    /// <inheritdoc cref="VTSArtMeshListResponse.NumberOfArtMeshGroups"/>
    [JsonPropertyName(VTSAPI.JsonPropertyNames.NumberOfArtMeshGroups)]
    public readonly int NumberOfArtMeshGroups { get; init; }

    /// <inheritdoc cref="VTSArtMeshListResponse.ArtMeshGroups"/>
    [JsonPropertyName(VTSAPI.JsonPropertyNames.ArtMeshGroups)]
    public readonly ReadOnlySpan<ArtMeshGroup> ArtMeshGroups => m_Groups.Span;

    PoolableBuffer<string> m_Strings;
    Range m_ArtMeshNames, m_ArtMeshTags;
    PoolableBuffer<ArtMeshGroup> m_Groups;
    public VTSStructArtMeshListResponse(ReadOnlySpan<byte> utf8json)
    {
        if (utf8json.Length < VTSAPI.MinimumJSONPacketDataLength) return;

        Utf8JsonReader reader = new(utf8json, VTSAPI.JsonReaderOptions);
        while (reader.Read())
        {
            if (reader.TokenType != JsonTokenType.String)
                continue;

            if (reader.ValueTextEquals(VTSAPI.JsonPropertyNames.ModelLoadedBytes.Span))
            {
                reader.Read();
                ModelLoaded = reader.GetBoolean();
            }
            else if (reader.ValueTextEquals(VTSAPI.JsonPropertyNames.NumberOfArtMeshNamesBytes.Span))
            {
                reader.Read();
                NumberOfArtMeshNames = reader.GetInt32();
            }
            else if (reader.ValueTextEquals(VTSAPI.JsonPropertyNames.NumberOfArtMeshTagsBytes.Span))
            {
                reader.Read();
                NumberOfArtMeshTags = reader.GetInt32();
            }
            else if (reader.ValueTextEquals(VTSAPI.JsonPropertyNames.ArtMeshNamesBytes.Span))
            {
                reader.Read();
                TODO: Buffer writing.
                reader.ReadStringArray(ref w);
                TODO: Store collection.
                reader.Read(); // Skips end array token.
            }
            else if (reader.ValueTextEquals(VTSAPI.JsonPropertyNames.ArtMeshTagsBytes.Span))
            {
                reader.Read();
                TODO: Buffer writing.
                reader.ReadStringArray(ref w);
                TODO: Store collection.
                reader.Read(); // Skips end array token.
            }
            else if (reader.ValueTextEquals(VTSAPI.JsonPropertyNames.NumberOfArtMeshGroupsBytes.Span))
            {
                reader.Read();
                NumberOfArtMeshGroups = reader.GetInt32();
            }
            else if (reader.ValueTextEquals(VTSAPI.JsonPropertyNames.ArtMeshGroupsBytes.Span))
            {
                reader.Read();
                ArrayParsing: while (reader.Read()) // Skips start array token.
                {
                    switch (reader.TokenType)
                    {
                        case JsonTokenType.EndObject: hits.Push(in hit); hit = default; continue;
                        case JsonTokenType.EndArray: break ArrayParsing;
                        case JsonTokenType.PropertyName: break;
                        default: continue;
                    }

                    if (reader.ValueTextEquals(VTSAPI.JsonPropertyNames.GroupIDBytes.Span))
                    {
                        reader.Read();
                        item.GroupID = reader.GetString();
                    }
                    else if (reader.ValueTextEquals(VTSAPI.JsonPropertyNames.GroupNameBytes.Span))
                    {
                        reader.Read();
                        item.GroupName = reader.GetString();
                    }
                    else if (reader.ValueTextEquals(VTSAPI.JsonPropertyNames.NumberOfArtMeshesInGroupBytes.Span))
                    {
                        reader.Read();
                        item.NumberOfArtMeshesInGroup = reader.GetInt32();
                    }
                    else if (reader.ValueTextEquals(VTSAPI.JsonPropertyNames.ArtMeshNamesBytes.Span))
                    {
                        reader.Read();
                        TODO: Buffer writing.
                        reader.ReadStringArray(ref w);
                        TODO: Store collection.
                        reader.Read(); // Skips end array token.
                    }
                }
                TODO: Store collection.
                reader.Read(); // Skips end array token.
            }
        }
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly VTSArtMeshListResponse Rent() => CopyTo(VTSPool.Rent<VTSArtMeshListResponse>());

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly VTSArtMeshListResponse Preserve() => CopyTo(new());

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly VTSArtMeshListResponse CopyTo(VTSArtMeshListResponse value)
    {
        value.ModelLoaded = ModelLoaded;
        value.NumberOfArtMeshNames = NumberOfArtMeshNames;
        value.NumberOfArtMeshTags = NumberOfArtMeshTags;
        TODO: Implement array copying for ArtMeshNames
        TODO: Implement array copying for ArtMeshTags
        value.NumberOfArtMeshGroups = NumberOfArtMeshGroups;
        TODO: Implement array copying for ArtMeshGroups
        return value;
    }

    /// <inheritdoc/>
    public void Dispose() { } // TODO: Release unmanaged resources.

    /// <inheritdoc/>
    public readonly override string ToString() => this.ToLoggingString();

    /// <inheritdoc/>
    public readonly override int GetHashCode()
    {
        TODO: Review hash code generation.
        return HashCode.Combine(ModelLoaded,
            NumberOfArtMeshNames,
            NumberOfArtMeshTags,
            ArtMeshNames,
            ArtMeshTags,
            NumberOfArtMeshGroups,
            ArtMeshGroups);
    }

    /// <inheritdoc/>
    public readonly override bool Equals(object? obj) => obj is VTSStructArtMeshListResponse e && Equals(e);

    /// <inheritdoc/>
    public readonly bool Equals(VTSStructArtMeshListResponse other)
    {
        TODO: Review equality generation.
        return other.ModelLoaded == ModelLoaded
            && other.NumberOfArtMeshNames == NumberOfArtMeshNames
            && other.NumberOfArtMeshTags == NumberOfArtMeshTags
            && other.ArtMeshNames == ArtMeshNames
            && other.ArtMeshTags == ArtMeshTags
            && other.NumberOfArtMeshGroups == NumberOfArtMeshGroups
            && other.ArtMeshGroups == ArtMeshGroups;
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(VTSStructArtMeshListResponse left, VTSStructArtMeshListResponse right) => left.Equals(right);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(VTSStructArtMeshListResponse left, VTSStructArtMeshListResponse right) => !left.Equals(right);
    /// <summary>
    /// 
    /// </summary>
    public struct ArtMeshGroup : IEquatable<ArtMeshGroup>
    {
        [JsonPropertyName(VTSAPI.JsonPropertyNames.GroupID)] public string? GroupID { get; set; }
        [JsonPropertyName(VTSAPI.JsonPropertyNames.GroupName)] public string? GroupName { get; set; }
        [JsonPropertyName(VTSAPI.JsonPropertyNames.NumberOfArtMeshesInGroup)] public int NumberOfArtMeshesInGroup { get; set; }
        [JsonPropertyName(VTSAPI.JsonPropertyNames.ArtMeshNames)] public string[] ArtMeshNames { get; set; }

        /// <inheritdoc/>
        public readonly bool Equals(ArtMeshGroup other)
        {
            return other.GroupID == GroupID
                && other.GroupName == GroupName
                && other.NumberOfArtMeshesInGroup == NumberOfArtMeshesInGroup
                && other.ArtMeshNames == ArtMeshNames;
        }

        /// <inheritdoc/>
        public override readonly string ToString() => this.ToLoggingString();

        /// <inheritdoc/>
        public override readonly int GetHashCode() => HashCode.Combine(GroupID);

        /// <inheritdoc/>
        public override readonly bool Equals(object? obj) => obj is ArtMeshGroup p && Equals(p);

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator ==(ArtMeshGroup left, ArtMeshGroup right) => left.Equals(right);

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator !=(ArtMeshGroup left, ArtMeshGroup right) => !left.Equals(right);
    }
}

/// <summary>
/// TODO
/// </summary>
/// <remarks>
/// API guide: <see href="https://github.com/DenchiSoft/VTubeStudio#requesting-list-of-artmeshes-in-current-model"/>
/// </remarks>
[VTSJsonConstructibleWith(nameof(JsonConstruct))]
public sealed class VTSArtMeshListResponse : VTSPacketData, IEquatable<VTSArtMeshListResponse>
{
    /// <summary>
    /// 
    /// </summary>
    [JsonPropertyName(VTSAPI.JsonPropertyNames.ModelLoaded)]
    public bool ModelLoaded { get; set; }

    /// <summary>
    /// 
    /// </summary>
    [JsonPropertyName(VTSAPI.JsonPropertyNames.NumberOfArtMeshNames)]
    public int NumberOfArtMeshNames { get; set; }

    /// <summary>
    /// 
    /// </summary>
    [JsonPropertyName(VTSAPI.JsonPropertyNames.NumberOfArtMeshTags)]
    public int NumberOfArtMeshTags { get; set; }

    /// <summary>
    /// 
    /// </summary>
    [JsonPropertyName(VTSAPI.JsonPropertyNames.ArtMeshNames)]
    public object?[]? ArtMeshNames { get; set; }

    /// <summary>
    /// 
    /// </summary>
    [JsonPropertyName(VTSAPI.JsonPropertyNames.ArtMeshTags)]
    public object?[]? ArtMeshTags { get; set; }

    /// <summary>
    /// 
    /// </summary>
    [JsonPropertyName(VTSAPI.JsonPropertyNames.NumberOfArtMeshGroups)]
    public int NumberOfArtMeshGroups { get; set; }

    /// <summary>
    /// 
    /// </summary>
    [JsonPropertyName(VTSAPI.JsonPropertyNames.ArtMeshGroups)]
    public object?[]? ArtMeshGroups { get; set; }

    /// <inheritdoc/>
    public override void Reset()
    {
        ModelLoaded = default;
        NumberOfArtMeshNames = default;
        NumberOfArtMeshTags = default;
        TODO: Implement array resetting for ArtMeshNames
        TODO: Implement array resetting for ArtMeshTags
        NumberOfArtMeshGroups = default;
        TODO: Implement array resetting for ArtMeshGroups
    }

    /// <seealso cref="VTSJsonConstructibleWithAttribute"/>
    static object JsonConstruct() => VTSPool.Rent<VTSArtMeshListResponse>();

    /// <inheritdoc/>
    public override string ToString() => this.ToLoggingString();

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        TODO: Review hash code generation.
        return HashCode.Combine(ModelLoaded,
            NumberOfArtMeshNames,
            NumberOfArtMeshTags,
            ArtMeshNames,
            ArtMeshTags,
            NumberOfArtMeshGroups,
            ArtMeshGroups);
    }

    /// <inheritdoc/>
    public override bool Equals(object? obj) => Equals(obj as VTSArtMeshListResponse);

    /// <inheritdoc/>
    public bool Equals(VTSArtMeshListResponse? other)
    {
        TODO: Review equality generation.
        return other is not null
            && other.ModelLoaded == ModelLoaded
            && other.NumberOfArtMeshNames == NumberOfArtMeshNames
            && other.NumberOfArtMeshTags == NumberOfArtMeshTags
            && other.ArtMeshNames == ArtMeshNames
            && other.ArtMeshTags == ArtMeshTags
            && other.NumberOfArtMeshGroups == NumberOfArtMeshGroups
            && other.ArtMeshGroups == ArtMeshGroups;
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(VTSArtMeshListResponse left, VTSArtMeshListResponse right) => left.Equals(right);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(VTSArtMeshListResponse left, VTSArtMeshListResponse right) => !left.Equals(right);

    /// <summary>
    /// 
    /// </summary>
    public struct ArtMeshGroup : IEquatable<ArtMeshGroup>
    {
        [JsonPropertyName(VTSAPI.JsonPropertyNames.GroupID)] public string? GroupID { get; set; }
        [JsonPropertyName(VTSAPI.JsonPropertyNames.GroupName)] public string? GroupName { get; set; }
        [JsonPropertyName(VTSAPI.JsonPropertyNames.NumberOfArtMeshesInGroup)] public int NumberOfArtMeshesInGroup { get; set; }
        [JsonPropertyName(VTSAPI.JsonPropertyNames.ArtMeshNames)] public string[] ArtMeshNames { get; set; }

        /// <inheritdoc/>
        public readonly bool Equals(ArtMeshGroup other)
        {
            return other.GroupID == GroupID
                && other.GroupName == GroupName
                && other.NumberOfArtMeshesInGroup == NumberOfArtMeshesInGroup
                && other.ArtMeshNames == ArtMeshNames;
        }

        /// <inheritdoc/>
        public override readonly string ToString() => this.ToLoggingString();

        /// <inheritdoc/>
        public override readonly int GetHashCode() => HashCode.Combine(GroupID);

        /// <inheritdoc/>
        public override readonly bool Equals(object? obj) => obj is ArtMeshGroup p && Equals(p);

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator ==(ArtMeshGroup left, ArtMeshGroup right) => left.Equals(right);

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator !=(ArtMeshGroup left, ArtMeshGroup right) => !left.Equals(right);
    }
}
