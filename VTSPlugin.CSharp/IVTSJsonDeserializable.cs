using System.Text.Json;

namespace VTSPlugin;

/// <summary>
/// Interface for deserializing data directly into a given instance from a raw <see cref="ReadOnlySpan{T}"/> of UTF8 JSON bytes.
/// </summary>
/// <remarks>
/// Implemented only by <see langword="class"/>-based packets, to reduce allocations.
/// <see langword="struct"/>-based packets should be deserialized on stack instead.
/// </remarks>
public interface IVTSJsonDeserializable
{
    /// <summary>
    /// Deserializes data into this instance from provided json <paramref name="reader"/>.
    /// </summary>
    void Deserialize(scoped ref Utf8JsonReader reader);
}