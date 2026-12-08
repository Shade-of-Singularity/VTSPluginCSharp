using System.Buffers;
using System.Runtime.CompilerServices;

namespace VTSPlugin;

/// <summary>
/// Collection builder for <see cref="ReadOnlyPoolableMemory{T}"/>.
/// Allows you to use stack-only spans when constructing requests.
/// </summary>
public static class ReadOnlyPoolableMemoryBuilder
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyPoolableMemory<T> Create<T>(ReadOnlySpan<T> values) => PoolableMemory.From(values, MemoryPool<T>.Shared);
}