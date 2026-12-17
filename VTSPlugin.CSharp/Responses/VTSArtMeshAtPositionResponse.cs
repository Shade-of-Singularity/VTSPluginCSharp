using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using VTSPlugin.Pooling;

namespace VTSPlugin.Responses;

/// <inheritdoc cref="VTSArtMeshAtPositionResponse"/>
public struct VTSStructArtMeshAtPositionResponse : IEquatable<VTSStructArtMeshAtPositionResponse>, IVTSPreservable<VTSArtMeshAtPositionResponse>, IDisposable
{
    /// <inheritdoc cref="VTSArtMeshAtPositionResponse.ModelLoaded"/>
    [JsonPropertyName(VTSAPI.JsonPropertyNames.ModelLoaded)]
    public readonly bool ModelLoaded { get; init; }

    /// <inheritdoc cref="VTSArtMeshAtPositionResponse.LoadedModelID"/>
    [JsonPropertyName(VTSAPI.JsonPropertyNames.LoadedModelID)]
    public readonly string? LoadedModelID { get; init; }

    /// <inheritdoc cref="VTSArtMeshAtPositionResponse.LoadedModelName"/>
    [JsonPropertyName(VTSAPI.JsonPropertyNames.LoadedModelName)]
    public readonly string? LoadedModelName { get; init; }

    /// <inheritdoc cref="VTSArtMeshAtPositionResponse.ModelWasHit"/>
    [JsonPropertyName(VTSAPI.JsonPropertyNames.ModelWasHit)]
    public readonly bool ModelWasHit { get; init; }

    /// <inheritdoc cref="VTSArtMeshAtPositionResponse.CheckedPosition"/>
    [JsonPropertyName(VTSAPI.JsonPropertyNames.CheckedPosition)]
    public readonly VTSArtMeshAtPositionResponse.Position CheckedPosition { get; init; }

    /// <inheritdoc cref="VTSArtMeshAtPositionResponse.WindowSize"/>
    [JsonPropertyName(VTSAPI.JsonPropertyNames.WindowSize)]
    public readonly VTSArtMeshAtPositionResponse.Position WindowSize { get; init; }

    /// <inheritdoc cref="VTSArtMeshAtPositionResponse.ArtMeshHitCount"/>
    [JsonPropertyName(VTSAPI.JsonPropertyNames.ArtMeshHitCount)]
    public readonly int ArtMeshHitCount { get; init; }

    /// <inheritdoc cref="VTSArtMeshAtPositionResponse.ArtMeshHits"/>
    [JsonPropertyName(VTSAPI.JsonPropertyNames.ArtMeshHits)]
    public readonly ReadOnlySpan<VTSArtMeshAtPositionResponse.ArtMeshHit> ArtMeshHits => m_ArtMeshHits.Span;

    PoolableBuffer<VTSArtMeshAtPositionResponse.ArtMeshHit> m_ArtMeshHits;
    public VTSStructArtMeshAtPositionResponse(ReadOnlySpan<byte> utf8json)
    {
        if (utf8json.Length < VTSAPI.MinimumJSONPacketDataLength) return;

        VTSArtMeshAtPositionResponse.ArtMeshHit hit;
        VTSArtMeshAtPositionResponse.Position position;
        VTSArtMeshAtPositionResponse.ArtMeshHit.Info info;
        PoolableBuffer<VTSArtMeshAtPositionResponse.ArtMeshHit> hits = new(true);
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
            else if (reader.ValueTextEquals(VTSAPI.JsonPropertyNames.LoadedModelIDBytes.Span))
            {
                reader.Read();
                LoadedModelID = reader.GetString();
            }
            else if (reader.ValueTextEquals(VTSAPI.JsonPropertyNames.LoadedModelNameBytes.Span))
            {
                reader.Read();
                LoadedModelName = reader.GetString();
            }
            else if (reader.ValueTextEquals(VTSAPI.JsonPropertyNames.ModelWasHitBytes.Span))
            {
                reader.Read();
                ModelWasHit = reader.GetBoolean();
            }
            else if (reader.ValueTextEquals(VTSAPI.JsonPropertyNames.CheckedPositionBytes.Span))
            {
                reader.Read();
                position = default;
                ObjectParsing: while (reader.Read()) // Skips start object token.
                {
                    switch (reader.TokenType)
                    {
                        case JsonTokenType.EndObject: break ObjectParsing;
                        case JsonTokenType.PropertyName: break;
                        default: continue;
                    }

                    if (reader.ValueTextEquals(VTSAPI.JsonPropertyNames.XBytes.Span))
                    {
                        reader.Read();
                        position.X = reader.GetSingle();
                    }
                    else if (reader.ValueTextEquals(VTSAPI.JsonPropertyNames.YBytes.Span))
                    {
                        reader.Read();
                        position.Y = reader.GetSingle();
                    }
                }
                CheckedPosition = position;
                reader.Read(); // Skips end object token.
            }
            else if (reader.ValueTextEquals(VTSAPI.JsonPropertyNames.WindowSizeBytes.Span))
            {
                reader.Read();
                position = default;
                ObjectParsing: while (reader.Read()) // Skips start object token.
                {
                    switch (reader.TokenType)
                    {
                        case JsonTokenType.EndObject: break ObjectParsing;
                        case JsonTokenType.PropertyName: break;
                        default: continue;
                    }

                    if (reader.ValueTextEquals(VTSAPI.JsonPropertyNames.XBytes.Span))
                    {
                        reader.Read();
                        position.X = reader.GetSingle();
                    }
                    else if (reader.ValueTextEquals(VTSAPI.JsonPropertyNames.YBytes.Span))
                    {
                        reader.Read();
                        position.Y = reader.GetSingle();
                    }
                }
                WindowSize = position;
                reader.Read(); // Skips end object token.
            }
            else if (reader.ValueTextEquals(VTSAPI.JsonPropertyNames.ArtMeshHitCountBytes.Span))
            {
                reader.Read();
                ArtMeshHitCount = reader.GetInt32();
                hits.EnsureCapacity(ArtMeshHitCount);
            }
            else if (reader.ValueTextEquals(VTSAPI.JsonPropertyNames.ArtMeshHitsBytes.Span))
            {
                reader.Read();
                hit = default;
                ArrayParsing: while (reader.Read()) // Skips start array token.
                {
                    switch (reader.TokenType)
                    {
                        case JsonTokenType.EndObject: hits.Push(in hit); hit = default; continue;
                        case JsonTokenType.EndArray: break ArrayParsing;
                        case JsonTokenType.PropertyName: break;
                        default: continue;
                    }

                    if (reader.ValueTextEquals(VTSAPI.JsonPropertyNames.ArtMeshOrderBytes.Span))
                    {
                        reader.Read();
                        hit.ArtMeshOrder = reader.GetInt32();
                    }
                    else if (reader.ValueTextEquals(VTSAPI.JsonPropertyNames.IsMaskedBytes.Span))
                    {
                        reader.Read();
                        hit.IsMasked = reader.GetBoolean();
                    }
                    else if (reader.ValueTextEquals(VTSAPI.JsonPropertyNames.HitInfoBytes.Span))
                    {
                        reader.Read();
                        info = default;
                        while (reader.Read()) // Skips start object token.
                        {
                            switch (reader.TokenType)
                            {
                                case JsonTokenType.EndObject: break ArrayParsing;
                                case JsonTokenType.PropertyName: break;
                                default: continue;
                            }

                            if (reader.ValueTextEquals(VTSAPI.JsonPropertyNames.ModelIDBytes.Span))
                            {
                                reader.Read();
                                info.ModelID = reader.GetString();
                            }
                            else if (reader.ValueTextEquals(VTSAPI.JsonPropertyNames.ArtMeshIDBytes.Span))
                            {
                                reader.Read();
                                info.ArtMeshID = reader.GetString();
                            }
                            else if (reader.ValueTextEquals(VTSAPI.JsonPropertyNames.AngleBytes.Span))
                            {
                                reader.Read();
                                info.Angle = reader.GetSingle();
                            }
                            else if (reader.ValueTextEquals(VTSAPI.JsonPropertyNames.SizeBytes.Span))
                            {
                                reader.Read();
                                info.Size = reader.GetSingle();
                            }
                            else if (reader.ValueTextEquals(VTSAPI.JsonPropertyNames.VertexID1Bytes.Span))
                            {
                                reader.Read();
                                info.VertexID1 = reader.GetInt32();
                            }
                            else if (reader.ValueTextEquals(VTSAPI.JsonPropertyNames.VertexID2Bytes.Span))
                            {
                                reader.Read();
                                info.VertexID2 = reader.GetInt32();
                            }
                            else if (reader.ValueTextEquals(VTSAPI.JsonPropertyNames.VertexID3Bytes.Span))
                            {
                                reader.Read();
                                info.VertexID3 = reader.GetInt32();
                            }
                            else if (reader.ValueTextEquals(VTSAPI.JsonPropertyNames.VertexWeight1Bytes.Span))
                            {
                                reader.Read();
                                info.VertexWeight1 = reader.GetSingle();
                            }
                            else if (reader.ValueTextEquals(VTSAPI.JsonPropertyNames.VertexWeight2Bytes.Span))
                            {
                                reader.Read();
                                info.VertexWeight2 = reader.GetSingle();
                            }
                            else if (reader.ValueTextEquals(VTSAPI.JsonPropertyNames.VertexWeight3Bytes.Span))
                            {
                                reader.Read();
                                info.VertexWeight3 = reader.GetSingle();
                            }
                        }
                        hit.HitInfo = info;
                        reader.Read(); // Skips end object token.
                    }
                }
                reader.Read(); // Skips end array token.
            }
        }
        m_ArtMeshHits = hits;
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly VTSArtMeshAtPositionResponse Rent() => CopyTo(VTSPool.Rent<VTSArtMeshAtPositionResponse>());

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly VTSArtMeshAtPositionResponse Preserve() => CopyTo(new());

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly VTSArtMeshAtPositionResponse CopyTo(VTSArtMeshAtPositionResponse value)
    {
        value.ModelLoaded = ModelLoaded;
        value.LoadedModelID = LoadedModelID;
        value.LoadedModelName = LoadedModelName;
        value.ModelWasHit = ModelWasHit;
        value.CheckedPosition = CheckedPosition;
        value.WindowSize = WindowSize;
        value.ArtMeshHitCount = ArtMeshHitCount;
        value.ArtMeshHits ??= [];
        value.ArtMeshHits.AddRange(ArtMeshHits);
        return value;
    }

    /// <inheritdoc/>
    public void Dispose() => m_ArtMeshHits.Dispose();

    /// <inheritdoc/>
    public readonly override string ToString() => this.ToLoggingString();

    /// <inheritdoc/>
    public readonly override int GetHashCode() => HashCode.Combine(LoadedModelID);

    /// <inheritdoc/>
    public readonly override bool Equals(object? obj) => obj is VTSStructArtMeshAtPositionResponse e && Equals(e);

    /// <inheritdoc/>
    public readonly bool Equals(VTSStructArtMeshAtPositionResponse other)
    {
        return other.ModelLoaded == ModelLoaded
            && other.ModelWasHit == ModelWasHit
            && other.ArtMeshHitCount == ArtMeshHitCount
            && other.LoadedModelID == LoadedModelID
            && other.LoadedModelName == LoadedModelName
            && other.CheckedPosition == CheckedPosition
            && other.WindowSize == WindowSize
            && other.ArtMeshHits.SequenceEqual(ArtMeshHits);
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(VTSStructArtMeshAtPositionResponse left, VTSStructArtMeshAtPositionResponse right) => left.Equals(right);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(VTSStructArtMeshAtPositionResponse left, VTSStructArtMeshAtPositionResponse right) => !left.Equals(right);
}

/// <summary>
/// TODO
/// </summary>
/// <remarks>
/// <para><b>[BETA]!</b> Currently only available in a public beta branch of VTube Studio</para>
/// API guide: <see href="https://github.com/DenchiSoft/VTubeStudio#requesting-list-of-artmeshes-at-position"/>
/// </remarks>
[VTSJsonConstructibleWith(nameof(JsonConstruct))]
public sealed class VTSArtMeshAtPositionResponse : VTSPacketData, IEquatable<VTSArtMeshAtPositionResponse>
{
    [JsonPropertyName(VTSAPI.JsonPropertyNames.ModelLoaded)] public bool ModelLoaded { get; set; }
    [JsonPropertyName(VTSAPI.JsonPropertyNames.LoadedModelID)] public string? LoadedModelID { get; set; }
    [JsonPropertyName(VTSAPI.JsonPropertyNames.LoadedModelName)] public string? LoadedModelName { get; set; }
    [JsonPropertyName(VTSAPI.JsonPropertyNames.ModelWasHit)] public bool ModelWasHit { get; set; }
    [JsonPropertyName(VTSAPI.JsonPropertyNames.CheckedPosition)] public Position CheckedPosition { get; set; }
    [JsonPropertyName(VTSAPI.JsonPropertyNames.WindowSize)] public Position WindowSize { get; set; }
    [JsonPropertyName(VTSAPI.JsonPropertyNames.ArtMeshHitCount)] public int ArtMeshHitCount { get; set; }
    [JsonPropertyName(VTSAPI.JsonPropertyNames.ArtMeshHits)] public List<ArtMeshHit>? ArtMeshHits { get; set; }

    /// <inheritdoc/>
    public override void Reset()
    {
        ModelLoaded = default;
        LoadedModelID = default;
        LoadedModelName = default;
        ModelWasHit = default;
        CheckedPosition = default;
        WindowSize = default;
        ArtMeshHitCount = default;
        ArtMeshHits?.ClearTrim(256);
    }

    /// <seealso cref="VTSJsonConstructibleWithAttribute"/>
    static object JsonConstruct() => VTSPool.Rent<VTSArtMeshAtPositionResponse>();

    /// <inheritdoc/>
    public override string ToString() => this.ToLoggingString();

    /// <inheritdoc/>
    public override int GetHashCode() => HashCode.Combine(LoadedModelID);

    /// <inheritdoc/>
    public override bool Equals(object? obj) => Equals(obj as VTSArtMeshAtPositionResponse);

    /// <inheritdoc/>
    public bool Equals(VTSArtMeshAtPositionResponse? other)
    {
        return other is not null
            && other.ModelLoaded == ModelLoaded
            && other.ModelWasHit == ModelWasHit
            && other.ArtMeshHitCount == ArtMeshHitCount
            && other.LoadedModelID == LoadedModelID
            && other.LoadedModelName == LoadedModelName
            && other.CheckedPosition == CheckedPosition
            && other.WindowSize == WindowSize
            && other.ArtMeshHits == ArtMeshHits;
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(VTSArtMeshAtPositionResponse left, VTSArtMeshAtPositionResponse right) => left.Equals(right);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(VTSArtMeshAtPositionResponse left, VTSArtMeshAtPositionResponse right) => !left.Equals(right);

    /// <summary>
    /// 
    /// </summary>
    public struct Position : IEquatable<Position>
    {
        [JsonPropertyName(VTSAPI.JsonPropertyNames.X)] public float X { get; set; }
        [JsonPropertyName(VTSAPI.JsonPropertyNames.Y)] public float Y { get; set; }

        /// <inheritdoc/>
        public readonly bool Equals(Position other) => X == X && Y == Y;

        /// <inheritdoc/>
        public override readonly string ToString() => this.ToLoggingString();

        /// <inheritdoc/>
        public override readonly int GetHashCode() => HashCode.Combine(X, Y);

        /// <inheritdoc/>
        public override readonly bool Equals(object? obj) => obj is Position p && Equals(p);

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator ==(Position left, Position right) => left.Equals(right);

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator !=(Position left, Position right) => !left.Equals(right);
    }

    /// <summary>
    /// 
    /// </summary>
    public struct ArtMeshHit : IEquatable<ArtMeshHit>
    {
        [JsonPropertyName(VTSAPI.JsonPropertyNames.ArtMeshOrder)] public int ArtMeshOrder { get; set; }
        [JsonPropertyName(VTSAPI.JsonPropertyNames.IsMasked)] public bool IsMasked { get; set; }
        [JsonPropertyName(VTSAPI.JsonPropertyNames.HitInfo)] public Info HitInfo { get; set; }

        /// <inheritdoc/>
        public readonly bool Equals(ArtMeshHit other) => other.ArtMeshOrder == ArtMeshOrder && other.IsMasked == IsMasked;

        /// <inheritdoc/>
        public override readonly string ToString() => this.ToLoggingString();

        /// <inheritdoc/>
        public override readonly int GetHashCode() => HashCode.Combine(ArtMeshOrder, IsMasked, HitInfo);

        /// <inheritdoc/>
        public override readonly bool Equals(object? obj) => obj is ArtMeshHit p && Equals(p);

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator ==(ArtMeshHit left, ArtMeshHit right) => left.Equals(right);

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator !=(ArtMeshHit left, ArtMeshHit right) => !left.Equals(right);

        /// <summary>
        /// 
        /// </summary>
        public struct Info : IEquatable<Info>
        {
            [JsonPropertyName(VTSAPI.JsonPropertyNames.ModelID)] public string? ModelID { get; set; }
            [JsonPropertyName(VTSAPI.JsonPropertyNames.ArtMeshID)] public string? ArtMeshID { get; set; }
            [JsonPropertyName(VTSAPI.JsonPropertyNames.Angle)] public float Angle { get; set; }
            [JsonPropertyName(VTSAPI.JsonPropertyNames.Size)] public float Size { get; set; }
            [JsonPropertyName(VTSAPI.JsonPropertyNames.VertexID1)] public int VertexID1 { get; set; }
            [JsonPropertyName(VTSAPI.JsonPropertyNames.VertexID2)] public int VertexID2 { get; set; }
            [JsonPropertyName(VTSAPI.JsonPropertyNames.VertexID3)] public int VertexID3 { get; set; }
            [JsonPropertyName(VTSAPI.JsonPropertyNames.VertexWeight1)] public float VertexWeight1 { get; set; }
            [JsonPropertyName(VTSAPI.JsonPropertyNames.VertexWeight2)] public float VertexWeight2 { get; set; }
            [JsonPropertyName(VTSAPI.JsonPropertyNames.VertexWeight3)] public float VertexWeight3 { get; set; }

            /// <inheritdoc/>
            public readonly bool Equals(Info other)
            {
                return other.ModelID == ModelID
                    && other.ArtMeshID == ArtMeshID
                    && other.Angle == Angle
                    && other.Size == Size
                    && other.VertexID1 == VertexID1
                    && other.VertexID2 == VertexID2
                    && other.VertexID3 == VertexID3
                    && other.VertexWeight1 == VertexWeight1
                    && other.VertexWeight2 == VertexWeight2
                    && other.VertexWeight3 == VertexWeight3;
            }

            /// <inheritdoc/>
            public override readonly string ToString() => this.ToLoggingString();

            /// <inheritdoc/>
            public override readonly int GetHashCode() => HashCode.Combine(ModelID, ArtMeshID);

            /// <inheritdoc/>
            public override readonly bool Equals(object? obj) => obj is Info p && Equals(p);

            /// <inheritdoc/>
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public static bool operator ==(Info left, Info right) => left.Equals(right);

            /// <inheritdoc/>
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public static bool operator !=(Info left, Info right) => !left.Equals(right);
        }
    }
}
