using System.Buffers;
using System.Text.Json;

namespace VTSPlugin;

/// <summary>
/// Options (as flags) for <see cref="MemoryBufferWriter{T}"/>.
/// </summary>
[Flags]
public enum MemoryBufferWriterOptions : uint
{
    /// <summary>
    /// No options provided.
    /// </summary>
    None = 0,
    /// <summary>
    /// Whether to reset the underlying <see cref="IMemoryOwner{T}"/> when returning it back to the pool.
    /// </summary>
    ClearOnReturn = 0b01,
    /// <summary>
    /// Whether to clear currently owned <see cref="IMemoryOwner{T}"/>'s <see cref="Memory{T}"/> on <see cref="MemoryBufferWriter{T}.Clear"/>.
    /// </summary>
    /// <remarks>
    /// It's important because <see cref="Utf8JsonWriter.Reset()"/> calls <see cref="MemoryBufferWriter{T}.Clear"/> internally.
    /// </remarks>
    ClearOnClear = 0b10,
    /// <summary>
    /// Clear in all circumstances.
    /// </summary>
    ClearAlways = ClearOnReturn | ClearOnClear,
}

/// <summary>
/// Buffer writer, analogous to <see cref="ArrayBufferWriter{T}"/>, based on <see cref="MemoryPool{T}"/>'s memory segments.
/// </summary>
/// <remarks>
/// Requires additional testing.
/// </remarks>
public sealed class MemoryBufferWriter<T> : IBufferWriter<T>, IDisposable
{
    public ReadOnlyMemory<T> WrittenMemory => Memory[..HeadIndex];
    public ReadOnlySpan<T> WrittenSpan => Memory.Span[..HeadIndex];
    public int WrittenCount => HeadIndex;
    public int Capacity => Memory.Length;
    public int FreeCapacity => Memory.Length - HeadIndex;

    IMemoryOwner<T>? Owner;
    Memory<T> Memory;
    int HeadIndex;
    readonly MemoryBufferWriterOptions Options;

    public MemoryBufferWriter(MemoryBufferWriterOptions options, int initialCapacity = 256)
    {
        if (!typeof(T).IsValueType)
            Options = MemoryBufferWriterOptions.ClearAlways;
        else
            Options = options;
        Owner = MemoryPool<T>.Shared.Rent(Math.Max(16, initialCapacity));
        Memory = Owner.Memory;
    }

    public void ResetWrittenCount() => HeadIndex = 0;
    public void Clear()
    {
        if ((Options & MemoryBufferWriterOptions.ClearOnClear) != default)
            Memory.Span.Clear();
        HeadIndex = 0;
    }

    public void Advance(int count)
    {
        if (count < 0)
            throw new ArgumentOutOfRangeException(nameof(count));

        if (Memory.Length - HeadIndex < count)
            throw new InvalidOperationException($"Advanced too far.");

        HeadIndex += count;
    }

    public Span<T> GetSpan(int sizeHint = 0) => GetMemory(sizeHint).Span;
    public Memory<T> GetMemory(int sizeHint = 0)
    {
        int free = Memory.Length - HeadIndex;
        if (free > sizeHint)
        {
            return Memory.Slice(HeadIndex, sizeHint);
        }

        if (sizeHint == 0 && free == 0)
        {
            Grow(HeadIndex + 16);
            return Memory[HeadIndex..];
        }

        Grow(HeadIndex + sizeHint);
        return Memory.Slice(HeadIndex, sizeHint);
    }

    void Grow(int minimum)
    {
        if (Owner is null)
            throw new ObjectDisposedException(nameof(MemoryBufferWriter<>));

        int capacity = BitwiseHelpers.RoundUpToPoT(minimum);
        var span = Memory.Span[..HeadIndex];
        var pooled = MemoryPool<T>.Shared.Rent(capacity);
        var mem = pooled.Memory;
        span.CopyTo(mem.Span);

        if ((Options & MemoryBufferWriterOptions.ClearOnReturn) != default)
            span.Clear();

        Owner.Dispose();
        Owner = pooled;
        Memory = mem;
    }

    public void Dispose()
    {
        if (Owner is not null)
        {
            HeadIndex = 0;
            if ((Options & MemoryBufferWriterOptions.ClearOnReturn) != default)
                Memory.Span.Clear();

            Memory = default;
            Owner.Dispose();
            Owner = null!;
        }
    }
}
