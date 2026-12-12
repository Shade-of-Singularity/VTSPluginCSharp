//using System.Runtime.CompilerServices;
//using System.Text.Json;

//namespace VTSPlugin;

///// <summary>
///// Header information for event subscription/unsubscription requests.
///// </summary>
///// <remarks>
///// <see cref="VTSAPI.JsonPropertyNames.APIName"/> and <see cref="VTSAPI.JsonPropertyNames.MessageType"/> always defaults to
///// <see cref="VTSAPI.DefaultAPIName"/> and <see cref="VTSAPI.MessageTypes.EventSubscriptionRequest"/> respectively.
///// </remarks>
//public readonly struct VTSEventRequestHeader : IEquatable<VTSEventRequestHeader>, IVTSJsonSerializableHeader, IDisposable
//{
//    /// <summary>
//    /// Version of the VTube Studio API this packet should support.
//    /// </summary>
//    /// <remarks>
//    /// See also: <see cref="VTSAPI.JsonPropertyNames.APIVersion"/>
//    /// </remarks>
//    public ReadOnlyMemory<byte> APIVersion { get; init; }
//    /// <summary>
//    /// Name of the event to subscribe to, or unsubscribe from.
//    /// If omitted, and <see cref="Subscribe"/> set to <see langword="false"/> - unsubs from all subscribed events.
//    /// </summary>
//    /// <remarks>
//    /// See also: <see cref="VTSAPI.JsonPropertyNames.EventName"/>
//    /// </remarks>
//    public ReadOnlyMemory<byte> EventName { get; init; }
//    /// <summary>
//    /// Request identifier for this request.
//    /// </summary>
//    /// <remarks>
//    /// See also: <see cref="VTSAPI.JsonPropertyNames.RequestID"/>
//    /// </remarks>
//    public RequestID RequestID { get; init; }
//    /// <summary>
//    /// Whether to subscribe or unsubscribe to an event.
//    /// </summary>
//    public bool Subscribe { get; init; }

//    /// <inheritdoc/>
//    public void SerializeStartPacket(Utf8JsonWriter writer, bool hasData)
//    {
//        writer.WriteStartObject();
//        writer.WriteString(VTSAPI.JsonPropertyNames.APINameBytes.Span, VTSAPI.DefaultAPINameBytes.Span);
//        writer.WriteString(VTSAPI.JsonPropertyNames.APIVersionBytes.Span, APIVersion.Span);
//        writer.WriteString(VTSAPI.JsonPropertyNames.MessageTypeBytes.Span, VTSAPI.MessageTypes.EventSubscriptionRequestBytes.Span);
//        writer.WriteRequestID(VTSAPI.JsonPropertyNames.RequestIDBytes.Span, RequestID);
//        writer.WritePropertyName(VTSAPI.JsonPropertyNames.DataBytes.Span);
//        writer.WriteStartObject();
//        writer.WriteString(VTSAPI.JsonPropertyNames.EventNameBytes.Span, EventName.Span);
//        writer.WriteBoolean(VTSAPI.JsonPropertyNames.SubscribeBytes.Span, Subscribe);

//        if (hasData) writer.WritePropertyName(VTSAPI.JsonPropertyNames.DataBytes.Span);
//    }

//    /// <inheritdoc/>
//    public void SerializeEndPacket(Utf8JsonWriter writer, bool hasData)
//    {
//        writer.WriteEndObject();
//        writer.WriteEndObject();
//    }

//    /// <inheritdoc/>
//    public bool Equals(VTSEventRequestHeader other)
//    {
//        return Subscribe == other.Subscribe
//            && RequestID == other.RequestID
//            && EventName.Equals(other.EventName)
//            && APIVersion.Equals(other.APIVersion);
//    }

//    /// <inheritdoc/>
//    public override bool Equals(object? obj) => obj is VTSEventRequestHeader header && Equals(header);

//    /// <inheritdoc/>
//    public override int GetHashCode() => HashCode.Combine(Subscribe, RequestID, EventName, APIVersion);

//    /// <inheritdoc/>
//    [MethodImpl(MethodImplOptions.AggressiveInlining)]
//    public void Dispose() { }

//    /// <inheritdoc/>
//    [MethodImpl(MethodImplOptions.AggressiveInlining)]
//    public static bool operator ==(VTSEventRequestHeader left, VTSEventRequestHeader right) => left.Equals(right);

//    /// <inheritdoc/>
//    [MethodImpl(MethodImplOptions.AggressiveInlining)]
//    public static bool operator !=(VTSEventRequestHeader left, VTSEventRequestHeader right) => !left.Equals(right);

//    /// <summary>
//    /// Constructs <see cref="VTSEventRequestHeader"/> from a <see cref="VTSEventRequest"/> and a <paramref name="requestID"/>.
//    /// </summary>
//    public static VTSEventRequestHeader FromRequest(scoped ref readonly VTSEventRequest request, RequestID requestID) => new()
//    {
//        APIVersion = request.APIVersion,
//        EventName = request.EventName,
//        Subscribe = request.Subscribe,
//        RequestID = requestID,
//    };
//}
