using System.Text.Json;

namespace VTSPlugin;

/// <summary>
/// Interface for standardizing struct serialization.
/// </summary>
public interface IVTSJsonSerializable
{
    /// <summary>
    /// Serializes this instance into a <paramref name="writer"/>.
    /// </summary>
    void Serialize(Utf8JsonWriter writer);
}
