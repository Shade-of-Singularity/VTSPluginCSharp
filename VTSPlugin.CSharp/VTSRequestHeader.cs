using System.Runtime.CompilerServices;
using System.Text.Json;

namespace VTSPlugin;

/// <summary>
/// Header information for regular requests.
/// </summary>
public readonly struct VTSRequestHeader : IEquatable<VTSRequestHeader>, IVTSJsonSerializableHeader, IDisposable
{
    public ReadOnlyMemory<byte> APIVersion { get; init; }
    public ReadOnlyMemory<byte> MessageType { get; init; }
    public RequestID RequestID { get; init; }

    /// <inheritdoc/>
    public void SerializeStartPacket(Utf8JsonWriter writer)
    {
        writer.WriteStartObject();
        writer.WriteString(VTSAPI.JsonPropertyNames.APINameBytes.Span, VTSAPI.DefaultAPINameBytes.Span);
        writer.WriteString(VTSAPI.JsonPropertyNames.APIVersionBytes.Span, APIVersion.Span);
        writer.WriteString(VTSAPI.JsonPropertyNames.MessageTypeBytes.Span, MessageType.Span);
        writer.WriteRequestID(VTSAPI.JsonPropertyNames.RequestIDBytes.Span, RequestID);
    }

    /// <inheritdoc/>
    public void SerializeEndPacket(Utf8JsonWriter writer) => writer.WriteEndObject();

    /// <inheritdoc/>
    public bool Equals(VTSRequestHeader other)
    {
        return RequestID == other.RequestID
            && MessageType.Equals(other.MessageType)
            && APIVersion.Equals(other.APIVersion);
    }

    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is VTSRequestHeader header && Equals(header);

    /// <inheritdoc/>
    public override int GetHashCode() => HashCode.Combine(RequestID, MessageType, APIVersion);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Dispose() { }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(VTSRequestHeader left, VTSRequestHeader right) => left.Equals(right);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(VTSRequestHeader left, VTSRequestHeader right) => !left.Equals(right);
}
