using System.Buffers;
using System.Runtime.CompilerServices;

namespace VTSPlugin;

/// <summary>
/// Collection builder for <see cref="PoolableMemory{T}"/>.
/// Allows you to use stack-only spans when constructing requests.
/// </summary>
public static class PoolableMemoryBuilder
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static PoolableMemory<T> Create<T>(ReadOnlySpan<T> values) => PoolableMemory.From(values, MemoryPool<T>.Shared);
}
