//using System.Runtime.CompilerServices;
//using System.Text.Json;

//namespace VTSPlugin;

///// <summary>
///// Header information for regular requests.
///// </summary>
///// <remarks>
///// <see cref="VTSAPI.JsonPropertyNames.APIName"/> and <see cref="VTSAPI.JsonPropertyNames.MessageType"/> always defaults to
///// <see cref="VTSAPI.DefaultAPIName"/> and <see cref="VTSAPI.MessageTypes.EventSubscriptionRequest"/> respectively.
///// </remarks>
//public readonly struct VTSRequestHeader : IEquatable<VTSRequestHeader>, IVTSJsonSerializableHeader, IDisposable
//{
//    /// <summary>
//    /// Version of the VTube Studio API this packet should support.
//    /// </summary>
//    /// <remarks>
//    /// See also: <see cref="VTSAPI.JsonPropertyNames.APIVersion"/>
//    /// </remarks>
//    public ReadOnlyMemory<byte> APIVersion { get; init; }
//    /// <summary>
//    /// <see cref="VTSAPI.JsonPropertyNames.MessageType"/> of this request.
//    /// </summary>
//    /// <remarks>
//    /// Message types define which data a request needs.
//    /// You can learn more in the API guide: <see href="https://github.com/DenchiSoft/VTubeStudio"/>
//    /// </remarks>
//    public ReadOnlyMemory<byte> MessageType { get; init; }
//    /// <summary>
//    /// Request identifier for this request.
//    /// </summary>
//    /// <remarks>
//    /// See also: <see cref="VTSAPI.JsonPropertyNames.RequestID"/>
//    /// </remarks>
//    public RequestID RequestID { get; init; }

//    /// <inheritdoc/>
//    public void SerializeStartPacket(Utf8JsonWriter writer, bool hasData)
//    {
//        writer.WriteStartObject();
//        writer.WriteString(VTSAPI.JsonPropertyNames.APINameBytes.Span, VTSAPI.DefaultAPINameBytes.Span);
//        writer.WriteString(VTSAPI.JsonPropertyNames.APIVersionBytes.Span, APIVersion.Span);
//        writer.WriteString(VTSAPI.JsonPropertyNames.MessageTypeBytes.Span, MessageType.Span);
//        writer.WriteRequestID(VTSAPI.JsonPropertyNames.RequestIDBytes.Span, RequestID);

//        if (hasData) writer.WritePropertyName(VTSAPI.JsonPropertyNames.DataBytes.Span);
//    }

//    /// <inheritdoc/>
//    public void SerializeEndPacket(Utf8JsonWriter writer, bool hasData)
//    {
//        writer.WriteEndObject();
//    }

//    /// <inheritdoc/>
//    public bool Equals(VTSRequestHeader other)
//    {
//        return RequestID == other.RequestID
//            && MessageType.Equals(other.MessageType)
//            && APIVersion.Equals(other.APIVersion);
//    }

//    /// <inheritdoc/>
//    public override bool Equals(object? obj) => obj is VTSRequestHeader header && Equals(header);

//    /// <inheritdoc/>
//    public override int GetHashCode() => HashCode.Combine(RequestID, MessageType, APIVersion);

//    /// <inheritdoc/>
//    [MethodImpl(MethodImplOptions.AggressiveInlining)]
//    public void Dispose() { }

//    /// <inheritdoc/>
//    [MethodImpl(MethodImplOptions.AggressiveInlining)]
//    public static bool operator ==(VTSRequestHeader left, VTSRequestHeader right) => left.Equals(right);

//    /// <inheritdoc/>
//    [MethodImpl(MethodImplOptions.AggressiveInlining)]
//    public static bool operator !=(VTSRequestHeader left, VTSRequestHeader right) => !left.Equals(right);
//}
