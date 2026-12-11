using System.Runtime.CompilerServices;
using System.Text.Json;

namespace VTSPlugin;

/// <summary>
/// Header information for event requests.
/// </summary>
public readonly struct VTSEventRequestHeader : IEquatable<VTSEventRequestHeader>, IVTSJsonSerializableHeader, IDisposable
{
    public ReadOnlyMemory<byte> APIVersion { get; init; }
    public ReadOnlyMemory<byte> EventName { get; init; }
    public RequestID RequestID { get; init; }
    public bool Subscribe { get; init; }

    /// <inheritdoc/>
    public void SerializeStartPacket(Utf8JsonWriter writer)
    {
        writer.WriteStartObject();
        writer.WriteString(VTSAPI.JsonPropertyNames.APINameBytes.Span, VTSAPI.DefaultAPINameBytes.Span);
        writer.WriteString(VTSAPI.JsonPropertyNames.APIVersionBytes.Span, APIVersion.Span);
        writer.WriteString(VTSAPI.JsonPropertyNames.MessageTypeBytes.Span, VTSAPI.MessageTypes.EventSubscriptionRequestBytes.Span);
        writer.WriteRequestID(VTSAPI.JsonPropertyNames.RequestIDBytes.Span, RequestID);
        writer.WriteStartObject();
        writer.WriteString(VTSAPI.JsonPropertyNames.EventNameBytes.Span, EventName.Span);
        writer.WriteBoolean(VTSAPI.JsonPropertyNames.SubscribeBytes.Span, Subscribe);
    }

    /// <inheritdoc/>
    public void SerializeEndPacket(Utf8JsonWriter writer)
    {
        writer.WriteEndObject();
        writer.WriteEndObject();
    }

    /// <inheritdoc/>
    public bool Equals(VTSEventRequestHeader other)
    {
        return Subscribe == other.Subscribe
            && RequestID == other.RequestID
            && EventName.Equals(other.EventName)
            && APIVersion.Equals(other.APIVersion);
    }

    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is VTSEventRequestHeader header && Equals(header);

    /// <inheritdoc/>
    public override int GetHashCode() => HashCode.Combine(Subscribe, RequestID, EventName, APIVersion);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Dispose() { }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(VTSEventRequestHeader left, VTSEventRequestHeader right) => left.Equals(right);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(VTSEventRequestHeader left, VTSEventRequestHeader right) => !left.Equals(right);
}
