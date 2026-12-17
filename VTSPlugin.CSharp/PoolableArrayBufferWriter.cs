using System.Buffers;
using System.Runtime.CompilerServices;

namespace VTSPlugin;

/// <summary>
/// Buffer writer, analogous to <see cref="ArrayBufferWriter{T}"/>, based on arrays from <see cref="ArrayPool{T}"/>.
/// </summary>
/// <remarks>
/// This type "revives" after disposal. Make sure to dispose it after usage ASAP,
///  so <see cref="ArrayPool{T}"/> gets back their "hot" array instances.
/// </remarks>
public sealed class PoolableArrayBufferWriter<T> : IBufferWriter<T>, IDisposable
{
    static readonly bool ClearOnReturn = RuntimeHelpers.IsReferenceOrContainsReferences<T>();
    public ReadOnlySpan<T> WrittenSpan => Array.AsSpan(0, Count);
    public int WrittenCount => Count;
    public int Capacity => Array is null ? 0 : Array.Length;
    public int FreeCapacity => Array is null ? 0 : (Array.Length - Count);

    private T[]? Array;
    private int Count;

    public void ResetWrittenCount() => Count = 0;
    public void Clear()
    {
        if (Array is not null && ClearOnReturn)
        {
            System.Array.Clear(Array, 0, Count);
        }
        Count = 0;
    }

    public void Advance(int count)
    {
        if (count < 0)
            throw new ArgumentOutOfRangeException(nameof(count));

        if (Array is null)
            throw new InvalidOperationException($"Advancing {nameof(PoolableArrayBufferWriter<>)} without retrieving a span first is not allowed!");

        if (Array.Length - Count < count)
            throw new InvalidOperationException($"Advanced too far.");

        Count += count;
    }

    public Span<T> GetSpan(int sizeHint = 0)
    {
        if (Array is null)
        {
            Array = ArrayPool<T>.Shared.Rent(sizeHint);
            return Array.AsSpan(0, sizeHint);
        }

        int free = Array.Length - Count;
        if (free > sizeHint)
        {
            return Array.AsSpan(Count, sizeHint);
        }

        if (sizeHint == 0)
        {
            if (free == 0) // Give a size bump if there is no more space.
                EnsureCapacity(Count + 16);
            return Array.AsSpan(Count);
        }

        EnsureCapacity(Count + sizeHint);
        return Array.AsSpan(Count, sizeHint);
    }

    public Memory<T> GetMemory(int sizeHint = 0)
    {
        if (Array is null)
        {
            Array = ArrayPool<T>.Shared.Rent(sizeHint);
            return Array.AsMemory(0, sizeHint);
        }

        int free = Array.Length - Count;
        if (free > sizeHint)
        {
            return Array.AsMemory(Count, sizeHint);
        }

        if (sizeHint == 0)
        {
            if (free == 0) // Give a size bump if there is no more space.
                EnsureCapacity(Count + 16);
            return Array.AsMemory(Count);
        }

        EnsureCapacity(Count + sizeHint);
        return Array.AsMemory(Count, sizeHint);
    }

    void EnsureCapacity(int capacity)
    {
        if (Array is null)
        {
            Array = ArrayPool<T>.Shared.Rent(capacity);
            return;
        }

        if (capacity > Array.Length)
        {
            var temp = ArrayPool<T>.Shared.Rent(capacity);
            System.Array.Copy(Array, 0, temp, 0, Count);
            ArrayPool<T>.Shared.Return(Array, ClearOnReturn);
            Array = temp;
        }
    }

    public void Dispose()
    {
        if (Array is not null)
        {
            ArrayPool<T>.Shared.Return(Array, ClearOnReturn);
            Array = null;
            Count = 0;
        }
    }
}
