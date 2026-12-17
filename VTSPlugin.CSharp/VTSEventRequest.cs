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
        writer.WriteStartObject(); // Starts object.
        writer.WriteString("apiName"u8, VTSAPI.DefaultAPINameBytes.Span);
        writer.WriteString("apiVersion"u8, APIVersion.Span);
        writer.WriteRequestID("requestID"u8, RequestID);
        writer.WriteString("messageType"u8, "EventSubscriptionRequest"u8);

        // Starts data field by itself. This will require an extra end object token.
        writer.WriteStartObject("data"u8);
        writer.WriteString("eventName"u8, EventName.Span);
        writer.WriteBoolean("subscribe"u8, Subscribe);

        // Writes only property name, as per API demand.
        if (hasData) writer.WritePropertyName("config"u8);
    }

    /// <inheritdoc/>
    public void SerializeEndPacket(Utf8JsonWriter writer, bool hasData)
    {
        writer.WriteEndObject(); // Closes data entry.
        writer.WriteEndObject(); // Closes object.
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
    public override int GetHashCode() => RequestID.GetHashCode();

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
