using System.Buffers;
using System.Runtime.CompilerServices;

namespace VTSPlugin;

/// <summary>
/// Helper methods for creating <see cref="PoolableBuffer{T}"/>s.
/// </summary>
[method: Obsolete("Non-generic type only provides helpers and it is invalid to use it! Use generic struct instead.", true)]
public readonly ref struct PoolableBuffer()
{
    /// <summary>
    /// Rents an array and wraps a <see cref="PoolableBuffer{T}"/> around it.
    /// </summary>
    /// <param name="clearOnReturn">Whether to clear values on return.</param>
    /// <param name="minimumLength">Minimum length the buffer should have initially.</param>
    /// <returns>Newly initialized <see cref="PoolableBuffer{T}"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static PoolableBuffer<T> Rent<T>(bool clearOnReturn, int minimumLength)
    {
        var array = ArrayPool<T>.Shared.Rent(minimumLength);
        return new(clearOnReturn, array);
    }
}
