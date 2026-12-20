using System.Text.Json;
using VTSPlugin.Pooling;

namespace VTSPlugin;

/// <summary>
/// Base class for all preserved data entries in all packets.
/// </summary>
/// <remarks>
/// See also: <see cref="IVTSPreservable{T}"/>
/// </remarks>
public abstract class VTSPacketData : IVTSJsonSerializable, IVTSJsonDeserializable, IVTSPoolable
{
    /// <remarks>
    /// By default, serializes the packet using <see cref="JsonSerializer"/> with <see cref="VTSAPI.JsonLoggingOptions"/>.
    /// (Behaviour might be re-implemented via <see cref="Utf8JsonWriter"/> and manual serialization)
    /// </remarks>
    /// <inheritdoc/>
    public override string ToString() => this.ToLoggingString();

    /// <inheritdoc/>
    public abstract void Return();

    /// <inheritdoc/>
    public abstract void Reset();

    /// <inheritdoc/>
    public abstract void Serialize(Utf8JsonWriter writer);

    /// <inheritdoc/>
    public abstract void Deserialize(scoped ref Utf8JsonReader reader);
}