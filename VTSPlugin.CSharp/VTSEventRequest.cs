using System.Runtime.CompilerServices;
using System.Text.Json;

namespace VTSPlugin;

/// <summary>
/// Header for an event subscription request.
/// Contains everything you can change about an event subscription request.
/// <para>
/// Constructed using <seealso cref="FromEventName"/> or <seealso cref="FromUnsubscribe"/>.
/// </para>
/// </summary>
/// <remarks>
/// API Docs: <see href="https://github.com/DenchiSoft/VTubeStudio/tree/master/Events#subscribing-and-unsubscribing"/>
/// <para>
/// <see cref="VTSAPI.JsonPropertyNames.APIName"/> and <see cref="VTSAPI.JsonPropertyNames.MessageType"/> always defaults to
/// <see cref="VTSAPI.DefaultAPIName"/> and <see cref="VTSAPI.MessageTypes.EventSubscriptionRequest"/> respectively.
/// </para>
/// </remarks>
public readonly struct VTSEventRequest : IEquatable<VTSEventRequest>, IVTSJsonSerializableHeader, IDisposable
{
    /// <summary>
    /// Version of the VTube Studio API this packet should support, encoded with <see cref="VTSAPI.Encoding"/>.
    /// </summary>
    /// <remarks>
    /// See also: <see cref="VTSAPI.JsonPropertyNames.APIVersion"/>.
    /// </remarks>
    public readonly ReadOnlyMemory<byte> APIVersion { get; init; }
    /// <summary>
    /// Name of the event to subscribe to, encoded with <see cref="VTSAPI.Encoding"/>.
    /// If omitted, and <see cref="Subscribe"/> set to <see langword="false"/> - unsubs from all subscribed events.
    /// </summary>
    /// <remarks>
    /// See also: <see cref="VTSAPI.JsonPropertyNames.EventName"/>
    /// </remarks>
    public readonly ReadOnlyMemory<byte> EventName { get; init; }
    /// <summary>
    /// Request identifier for this request.
    /// </summary>
    /// <remarks>
    /// See also: <see cref="VTSAPI.JsonPropertyNames.RequestID"/>
    /// </remarks>
    public RequestID RequestID { get; init; }
    /// <summary>
    /// Whether to subscribe to, or unsubscribe from the event.
    /// </summary>
    public readonly bool Subscribe { get; init; }

    /// <summary>
    /// Creates <see cref="VTSEventRequest"/> for unsubscribing from all events with <see cref="VTSAPI.DefaultAPIVersion"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static VTSEventRequest FromUnsubscribe() => new()
    {
        APIVersion = VTSAPI.DefaultAPIVersionBytes,
        RequestID = RequestID.Next(),
    };

    /// <summary>
    /// Creates <see cref="VTSEventRequest"/> with <see cref="VTSAPI.DefaultAPIVersion"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static VTSEventRequest FromEventName(ReadOnlyMemory<byte> eventName, bool subscribe) => new()
    {
        APIVersion = VTSAPI.DefaultAPIVersionBytes,
        EventName = eventName,
        RequestID = RequestID.Next(),
        Subscribe = subscribe,
    };

    /// <inheritdoc/>
    public void SerializeStartPacket(Utf8JsonWriter writer, bool hasData)
    {
        writer.WriteStartObject();
        writer.WriteString(VTSAPI.JsonPropertyNames.APINameBytes.Span, VTSAPI.DefaultAPINameBytes.Span);
        writer.WriteString(VTSAPI.JsonPropertyNames.APIVersionBytes.Span, APIVersion.Span);
        writer.WriteString(VTSAPI.JsonPropertyNames.MessageTypeBytes.Span, VTSAPI.MessageTypes.EventSubscriptionRequestBytes.Span);
        writer.WriteRequestID(VTSAPI.JsonPropertyNames.RequestIDBytes.Span, RequestID);
        writer.WritePropertyName(VTSAPI.JsonPropertyNames.DataBytes.Span);
        writer.WriteStartObject(); // Starts data field by itself. This will require an extra end object token.
        writer.WriteString(VTSAPI.JsonPropertyNames.EventNameBytes.Span, EventName.Span);
        writer.WriteBoolean(VTSAPI.JsonPropertyNames.SubscribeBytes.Span, Subscribe);

        if (hasData) writer.WritePropertyName(VTSAPI.JsonPropertyNames.ConfigBytes.Span);
    }

    /// <inheritdoc/>
    public void SerializeEndPacket(Utf8JsonWriter writer, bool hasData)
    {
        writer.WriteEndObject(); // Sand extra end object token.
        writer.WriteEndObject();
    }

    /// <inheritdoc/>
    public bool Equals(VTSEventRequest other)
    {
        return Subscribe == other.Subscribe
            && RequestID == other.RequestID
            && EventName.Equals(other.EventName)
            && APIVersion.Equals(other.APIVersion);
    }

    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is VTSEventRequest header && Equals(header);

    /// <inheritdoc/>
    public override int GetHashCode() => HashCode.Combine(Subscribe, RequestID, EventName, APIVersion);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Dispose() { }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(VTSEventRequest left, VTSEventRequest right) => left.Equals(right);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(VTSEventRequest left, VTSEventRequest right) => !left.Equals(right);
}
