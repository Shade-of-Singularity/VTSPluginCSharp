using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using VTSPlugin.Pooling;

namespace VTSPlugin.Responses;

/// <inheritdoc cref="VTSAPIStateResponse"/>
public readonly struct VTSStructAPIStateResponse : IEquatable<VTSStructAPIStateResponse>, IVTSPreservable<VTSAPIStateResponse>, IDisposable
{
    /// <inheritdoc cref="VTSAPIStateResponse.Active"/>
    [JsonPropertyName(VTSAPI.JsonPropertyNames.Active)] public bool Active { get; init; }

    /// <inheritdoc cref="VTSAPIStateResponse.VTubeStudioVersion"/>
    [JsonPropertyName(VTSAPI.JsonPropertyNames.VTubeStudioVersion)] public string? VTubeStudioVersion { get; init; }

    /// <inheritdoc cref="VTSAPIStateResponse.CurrentSessionAuthenticated"/>
    [JsonPropertyName(VTSAPI.JsonPropertyNames.CurrentSessionAuthenticated)] public bool CurrentSessionAuthenticated { get; init; }

    public VTSStructAPIStateResponse(ReadOnlySpan<byte> utf8json)
    {
        if (utf8json.Length < VTSAPI.MinimumJSONPacketDataLength) return;

        Utf8JsonReader reader = new(utf8json, VTSAPI.JsonReaderOptions);
        while (reader.Read())
        {
            if (reader.TokenType != JsonTokenType.String)
                continue;

            if (reader.ValueTextEquals(VTSAPI.JsonPropertyNames.ActiveBytes.Span))
            {
                reader.Read();
                Active = reader.GetBoolean();
            }
            else if (reader.ValueTextEquals(VTSAPI.JsonPropertyNames.VTubeStudioVersionBytes.Span))
            {
                reader.Read();
                VTubeStudioVersion = reader.GetString();
            }
            else if (reader.ValueTextEquals(VTSAPI.JsonPropertyNames.CurrentSessionAuthenticatedBytes.Span))
            {
                reader.Read();
                CurrentSessionAuthenticated = reader.GetBoolean();
            }
        }
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public VTSAPIStateResponse Rent() => CopyTo(VTSPool.Rent<VTSAPIStateResponse>());

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public VTSAPIStateResponse Preserve() => CopyTo(new());

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public VTSAPIStateResponse CopyTo(VTSAPIStateResponse value)
    {
        value.Active = Active;
        value.VTubeStudioVersion = VTubeStudioVersion;
        value.CurrentSessionAuthenticated = CurrentSessionAuthenticated;
        return value;
    }

    /// <inheritdoc/>
    public void Dispose() { }

    /// <inheritdoc/>
    public override string ToString() => this.ToLoggingString();

    /// <inheritdoc/>
    public override int GetHashCode() => HashCode.Combine(Active, VTubeStudioVersion, CurrentSessionAuthenticated);

    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is VTSStructAPIStateResponse e && Equals(e);

    /// <inheritdoc/>
    public bool Equals(VTSStructAPIStateResponse other)
    {
        return other.Active == Active
            && other.CurrentSessionAuthenticated == CurrentSessionAuthenticated
            && other.VTubeStudioVersion == VTubeStudioVersion;
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(VTSStructAPIStateResponse left, VTSStructAPIStateResponse right) => left.Equals(right);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(VTSStructAPIStateResponse left, VTSStructAPIStateResponse right) => !left.Equals(right);
}

/// <summary>
/// Describes a state of a currently connected VTube Studio app.
/// </summary>
/// <remarks>
/// API guide: <see href="https://github.com/DenchiSoft/VTubeStudio#api-details"/>
/// </remarks>
[VTSJsonConstructibleWith(nameof(JsonConstruct))]
public sealed class VTSAPIStateResponse : VTSPacketData, IEquatable<VTSAPIStateResponse>
{
    [JsonPropertyName(VTSAPI.JsonPropertyNames.Active)] public bool Active { get; set; }
    [JsonPropertyName(VTSAPI.JsonPropertyNames.VTubeStudioVersion)] public string? VTubeStudioVersion { get; set; }
    [JsonPropertyName(VTSAPI.JsonPropertyNames.CurrentSessionAuthenticated)] public bool CurrentSessionAuthenticated { get; set; }

    /// <inheritdoc/>
    public override void Reset()
    {
        Active = default;
        VTubeStudioVersion = default;
        CurrentSessionAuthenticated = default;
    }

    /// <seealso cref="VTSJsonConstructibleWithAttribute"/>
    static object JsonConstruct() => VTSPool.Rent<VTSAPIStateResponse>();

    /// <inheritdoc/>
    public override string ToString() => this.ToLoggingString();

    /// <inheritdoc/>
    public override int GetHashCode() => HashCode.Combine(Active, CurrentSessionAuthenticated, VTubeStudioVersion);

    /// <inheritdoc/>
    public override bool Equals(object? obj) => Equals(obj as VTSAPIStateResponse);

    /// <inheritdoc/>
    public bool Equals(VTSAPIStateResponse? other)
    {
        return other is not null
            && other.Active == Active
            && other.CurrentSessionAuthenticated == CurrentSessionAuthenticated
            && other.VTubeStudioVersion == VTubeStudioVersion;
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(VTSAPIStateResponse left, VTSAPIStateResponse right) => left.Equals(right);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(VTSAPIStateResponse left, VTSAPIStateResponse right) => !left.Equals(right);
}
