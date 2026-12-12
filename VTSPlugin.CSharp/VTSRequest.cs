using System.Runtime.CompilerServices;
using System.Text.Json;

namespace VTSPlugin;

/// <summary>
/// Header for a generic request.
/// Contains everything you can change about a request.
/// <para>
/// Constructed using <seealso cref="FromMessageType"/>.
/// </para>
/// </summary>
/// <remarks>
/// API Docs: <see href="https://github.com/DenchiSoft/VTubeStudio"/>
/// <para>
/// <see cref="VTSAPI.JsonPropertyNames.APIName"/> always defaults to <see cref="VTSAPI.DefaultAPIName"/>.
/// </para>
/// </remarks>
public readonly struct VTSRequest : IEquatable<VTSRequest>, IVTSJsonSerializableHeader, IDisposable
{
    /// <summary>
    /// Version of the VTube Studio API this packet should support.
    /// </summary>
    /// <remarks>
    /// See also: <see cref="VTSAPI.JsonPropertyNames.APIVersion"/>
    /// </remarks>
    public ReadOnlyMemory<byte> APIVersion { get; init; }
    /// <summary>
    /// <see cref="VTSAPI.JsonPropertyNames.MessageType"/> of this request.
    /// </summary>
    /// <remarks>
    /// Message types define which data a request needs.
    /// You can learn more in the API guide: <see href="https://github.com/DenchiSoft/VTubeStudio"/>
    /// </remarks>
    public ReadOnlyMemory<byte> MessageType { get; init; }
    /// <summary>
    /// Request identifier for this request.
    /// </summary>
    /// <remarks>
    /// See also: <see cref="VTSAPI.JsonPropertyNames.RequestID"/>
    /// </remarks>
    public RequestID RequestID { get; init; }

    /// <summary>
    /// Creates <see cref="VTSRequest"/> with <see cref="VTSAPI.DefaultAPIVersion"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static VTSRequest FromMessageType(ReadOnlyMemory<byte> messageType) => new()
    {
        APIVersion = VTSAPI.DefaultAPIVersionBytes,
        RequestID = RequestID.Next(),
        MessageType = messageType,
    };

    /// <inheritdoc/>
    public void SerializeStartPacket(Utf8JsonWriter writer, bool hasData)
    {
        writer.WriteStartObject();
        writer.WriteString(VTSAPI.JsonPropertyNames.APINameBytes.Span, VTSAPI.DefaultAPINameBytes.Span);
        writer.WriteString(VTSAPI.JsonPropertyNames.APIVersionBytes.Span, APIVersion.Span);
        writer.WriteString(VTSAPI.JsonPropertyNames.MessageTypeBytes.Span, MessageType.Span);
        writer.WriteRequestID(VTSAPI.JsonPropertyNames.RequestIDBytes.Span, RequestID);

        if (hasData) writer.WritePropertyName(VTSAPI.JsonPropertyNames.DataBytes.Span);
    }

    /// <inheritdoc/>
    public void SerializeEndPacket(Utf8JsonWriter writer, bool hasData)
    {
        writer.WriteEndObject();
    }

    /// <inheritdoc/>
    public bool Equals(VTSRequest other)
    {
        return RequestID == other.RequestID
            && MessageType.Equals(other.MessageType)
            && APIVersion.Equals(other.APIVersion);
    }

    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is VTSRequest header && Equals(header);

    /// <inheritdoc/>
    public override int GetHashCode() => HashCode.Combine(RequestID, MessageType, APIVersion);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Dispose() { }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(VTSRequest left, VTSRequest right) => left.Equals(right);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(VTSRequest left, VTSRequest right) => !left.Equals(right);
}
