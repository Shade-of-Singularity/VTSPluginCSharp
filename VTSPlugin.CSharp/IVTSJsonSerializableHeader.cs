using System.Text.Json;

namespace VTSPlugin;

/// <summary>
/// Interface for serializable packet headers.
/// </summary>
public interface IVTSJsonSerializableHeader
{
    /// <summary>
    /// Request ID, associated with this header.
    /// </summary>
    /// <remarks>
    /// Should be unique in the entire application.
    /// Use <see cref="RequestID.Next"/> or <see cref="RequestIDGenerator.GetNext"/> to obtain one.
    /// </remarks>
    public RequestID RequestID { get; set; }
    /// <summary>
    /// Serializes a beginning of the packet, before a data field is written.
    /// </summary>
    /// <remarks>
    /// If <paramref name="hasData"/> is set - should also write a data/event field.
    /// Data is expected to be <see cref="IVTSJsonSerializable"/>.
    /// </remarks>
    /// <param name="hasData">Whether request has any data field. In Events - this is config field instead.</param>
    public void SerializeStartPacket(Utf8JsonWriter writer, bool hasData);
    /// <summary>
    /// Serializes a packet end, closing everything data-delated.
    /// </summary>
    /// <remarks>
    /// Usually all it does is writing <see cref="JsonTokenType.EndObject"/> tokens to close the packet payload.
    /// See also: <see cref="VTSRequestHeader"/>.
    /// </remarks>
    /// <param name="hasData">Whether request has any data field. In Events - this is config field instead.</param>
    public void SerializeEndPacket(Utf8JsonWriter writer, bool hasData);
}
