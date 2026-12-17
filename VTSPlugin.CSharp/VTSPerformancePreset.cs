using System.Buffers;
using VTSPlugin.Pooling;

namespace VTSPlugin;

/// <summary>
/// Performance preset for the entire <see cref="VTSPlugin"/> library.
/// </summary>
public enum VTSPerformancePreset
{
    /// <summary>
    /// Optimizes for minimum CPU usage speed.
    /// </summary>
    /// <remarks>
    /// This preset cooperates with <see cref="GC"/>, allowing it to do heavy memory for us.
    /// Systems may use temporary arrays and lists, which are then released to <see cref="GC"/>.
    /// </remarks>
    CPU,
    /// <summary>
    /// Optimizes for minimum memory usage.
    /// </summary>
    /// <remarks>
    /// This preset reuses memory collections are much as possible,
    /// allowing <see cref="GC"/> to only ever collect the excess memory.
    /// Systems rely heavily on <see cref="VTSPool"/>, <see cref="ArrayPool{T}"/> and <see cref="MemoryPool{T}"/>.
    /// </remarks>
    Memory,
}
