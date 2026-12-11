using System.Text.Json;

namespace VTSPlugin;

public interface IVTSJsonSerializableHeader
{
    /// <summary>
    /// Serializes a beginning of the packet, before a data field is written.
    /// </summary>
    /// <remarks>
    /// This method should NOT provide a "data" field!
    /// Data field is provided automatically, if packet has any data.
    /// </remarks>
    public void SerializeStartPacket(Utf8JsonWriter writer);
    /// <summary>
    /// Serializes a packet end, closing everything data-delated.
    /// </summary>
    /// <remarks>
    /// Usually all it does is writing one or two last <see cref="JsonTokenType.EndObject"/> tokens.
    /// </remarks>
    public void SerializeEndPacket(Utf8JsonWriter writer);
}
