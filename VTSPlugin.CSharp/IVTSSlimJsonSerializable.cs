using System.Text.Json;

namespace VTSPlugin;

/// <summary>
/// Interface for serializing slim (zero allocation) data packets.
/// </summary>
internal interface IVTSSlimJsonSerializable
{
    /// <param name="writer">Writer to write your stuff into.</param>
    public void Serialize(Utf8JsonWriter writer);
}
