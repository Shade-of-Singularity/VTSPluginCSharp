using System.Text.Json;

namespace VTSPlugin;

/// <summary>
/// Interface for serializing instance data into a provided <see cref="Utf8JsonWriter"/>.
/// </summary>
/// <remarks>
/// Implemented by both <see langword="struct"/>-based and <see langword="class"/>-based packets.
/// </remarks>
public interface IVTSJsonSerializable
{
    /// <summary>
    /// Serializes this instance into a <paramref name="writer"/>.
    /// </summary>
    /// <remarks>
    /// Should add <see cref="JsonTokenType.StartObject"/> and <see cref="JsonTokenType.EndObject"/> if it's an object.
    /// Same for <see cref="JsonTokenType.StartArray"/> and <see cref="JsonTokenType.EndArray"/> if it's an array.
    /// </remarks>
    void Serialize(Utf8JsonWriter writer);
}
