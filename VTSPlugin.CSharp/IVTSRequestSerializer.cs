using VTSPlugin.Pooling;

namespace VTSPlugin;

/// <summary>
/// Interface contract for all possible request handlers for serializing and sending packets.
/// </summary>
public interface IVTSRequestSerializer : IVTSPoolable
{
    /// <summary>
    /// Serializes all the data.
    /// </summary>
    /// <remarks>
    /// Regardless of whether it throws an exception or not, serializer will be released back to pool right after this call.
    /// </remarks>
    void Serialize();
}
