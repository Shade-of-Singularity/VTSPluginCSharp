using System.Buffers;
using System.Runtime.CompilerServices;

namespace VTSPlugin;

/// <summary>
/// Collection builder for <see cref="ReadOnlyPoolableSegment{T}"/>.
/// Allows you to use stack-only spans when constructing requests.
/// </summary>
public static class ReadOnlyPoolableSegmentBuilder
{
    /// <summary>
    /// Allocates new <see cref="ReadOnlyPoolableSegment{T}"/> on <see cref="ArrayPool{T}.Shared"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyPoolableSegment<T> Create<T>(ReadOnlySpan<T> values) => PoolableSegment.From(values);
}