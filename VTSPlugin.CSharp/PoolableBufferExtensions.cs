using System.Runtime.CompilerServices;

namespace VTSPlugin;

/// <summary>
/// Extensions for working with <see cref="PoolableBuffer{T}"/>s.
/// </summary>
public static class PoolableBufferExtensions
{
    /// <summary>
    /// Creates new <see cref="Writer"/> at the current position.
    /// </summary>
    /// <remarks>
    /// Invalidates all other <see cref="Writer"/>s.
    /// </remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static PoolableBuffer<T>.Writer GetWriter<T>(this ref PoolableBuffer<T> buffer) => new(ref buffer, buffer.count, 0, buffer.version);
}