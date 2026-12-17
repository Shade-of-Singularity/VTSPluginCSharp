using System.Buffers;
using System.Runtime.CompilerServices;

namespace VTSPlugin;

/// <summary>
/// Collection builder for <see cref="PoolableSegment{T}"/>.
/// Allows you to use stack-only spans when constructing requests.
/// </summary>
public static class PoolableSegmentBuilder
{
    /// <summary>
    /// Allocates new <see cref="PoolableSegment{T}"/> on <see cref="ArrayPool{T}.Shared"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static PoolableSegment<T> Create<T>(ReadOnlySpan<T> values) => PoolableSegment.From(values);
}
