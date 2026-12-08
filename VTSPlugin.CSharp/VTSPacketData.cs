using System.Text.Json;
using VTSPlugin.Pooling;

namespace VTSPlugin;

/// <summary>
/// Base class for all data entries in all packets.
/// </summary>
public abstract class VTSPacketData : Pooling.IVTSPoolable
{
    /// <remarks>
    /// By default, serializes the packet using <see cref="JsonSerializer"/> with <see cref="VTSAPI.JsonLoggingOptions"/>.
    /// (Behaviour might be re-implemented via <see cref="Utf8JsonWriter"/> and manual serialization)
    /// </remarks>
    /// <inheritdoc/>
    public override string ToString() => this.ToLoggingString();

    /// <inheritdoc/>
    public abstract void Reset();
}