using System.Text.Json;

namespace VTSPlugin;

/// <summary>
/// Interface for deserializing slim (zero allocation) data packets.
/// </summary>
internal interface IVTSSlimJsonDeserializable
{
    /// <param name="reader">Reader for actually analyzing the JSON.</param>
    /// <param name="utf8Bytes">Raw byte array reference where raw JSON is stored. Should not be modified.</param>
    public void Deserialize(ref Utf8JsonReader reader, byte[] utf8Bytes);
}
