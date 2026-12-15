using System.Buffers;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace VTSPlugin;

/// <summary>
/// Stack-based buffer writer for arbitrary data.
/// Functions similarly to a list, but is backed by an array retrieved from <see cref="ArrayPool{T}.Shared"/>.
/// </summary>
/// <remarks>
/// Creates <see cref="PoolableBuffer{T}"/> using a provided <paramref name="poolableArray"/> to start with.
/// Automatically clears elements if <see cref="RuntimeHelpers.IsReferenceOrContainsReferences{T}"/> returns <see langword="true"/>.
/// </remarks>
/// <param name="poolableArray">Array, previously pooled from <see cref="ArrayPool{T}.Shared"/>.</param>
[StructLayout(LayoutKind.Explicit)]
public partial struct PoolableBuffer<T>(T[]? poolableArray) : IDisposable
{
    /// <summary>
    /// Whether underlying array should be cleared whenever returned back to the pool.
    /// </summary>
    static readonly bool ClearOnReturn = RuntimeHelpers.IsReferenceOrContainsReferences<T>();
    /// <summary>
    /// <see cref="System.Range"/>, describing a everything written to the buffer by all writers.
    /// </summary>
    public readonly Range Range
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => new(Index.FromStart(0), Index.FromStart(count));
    }
    /// <summary>
    /// <see cref="Span{T}"/>, describing all written <typeparamref name="T"/> items.
    /// </summary>
    public readonly Span<T> Span
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => array is not null ? array.AsSpan(0, count) : [];
    }
    /// <summary>
    /// <see cref="Span{T}"/>, describing the entire underlying array.
    /// </summary>
    public readonly Span<T> FullSpan
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => array is not null ? array.AsSpan() : [];
    }
    /// <summary>
    /// <see cref="Span{T}"/>, describing all unused array cells.
    /// </summary>
    /// <remarks>
    /// Remaining <see cref="Span{T}"/> will contain garbage data, unless <see cref="clearOnReturn"/> was set to <see langword="true"/>.
    /// </remarks>
    public readonly Span<T> RemainingSpan
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => array is not null ? array.AsSpan(count) : [];
    }
    /// <summary>
    /// Capacity of the underlying buffer.
    /// </summary>
    public readonly int Capacity
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => array is not null ? array.Length : 0;
    }
    /// <summary>
    /// Amount of items, written to the buffer.
    /// </summary>
    public readonly int Count
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => count;
    }
    /// <summary>
    /// Whether the <see cref="PoolableBuffer{T}"/> is empty or not.
    /// </summary>
    public readonly bool IsEmpty
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => count == 0;
    }

    /// <summary>
    /// Pooled array on which this <see cref="PoolableBuffer{T}"/> operates.
    /// </summary>
    [FieldOffset(0)] internal T[]? array = poolableArray;
    /// <summary>
    /// Total amount of items, stored in the <see cref="array"/> so far.
    /// </summary>
    /// <remarks>
    /// <see cref="Writer"/>s also update this value.
    /// </remarks>
    [FieldOffset(8)] internal int count;
    /// <summary>
    /// Current version of the buffer.
    /// It's modified on all changes made directly to the <see cref="PoolableBuffer{T}"/>, and on <see cref="Writer"/> creation.
    /// </summary>
    [FieldOffset(12)] internal ushort version;

    /// <inheritdoc/>
    public void Dispose()
    {
        if (array is not null)
        {
            version++;
            ArrayPool<T>.Shared.Return(array, ClearOnReturn);
            array = null;
        }
    }

    /// <summary>
    /// Adds new item to the end of the buffer.
    /// </summary>
    /// <remarks>
    /// Invalidates all active <see cref="Writer"/>s.
    /// </remarks>
    public void Push(scoped in T item)
    {
        EnsureCapacity(count + 1);
        version++;
        array[count] = item;
        count++;
    }

    /// <summary>
    /// Tries to peek a last added item, if there is any.
    /// </summary>
    public readonly bool TryPeek([NotNullWhen(true)] out T? item)
    {
        if (array is null || count <= 0)
        {
            item = default;
            return false;
        }

        item = array[count - 1]!;
        return true;
    }

    /// <summary>
    /// Peeks a last added item.
    /// </summary>
    /// <exception cref="InvalidOperationException"><see cref="PoolableBuffer{T}"/> stores no items.</exception>
    public readonly T Peek()
    {
        if (array is null || count <= 0)
            throw new InvalidOperationException("No items to peek.");

        return array[count - 1];
    }

    /// <summary>
    /// Tries to retrieve and remove the last item from the buffer.
    /// </summary>
    /// <remarks>
    /// On success, invalidates all active <see cref="Writer"/>s.
    /// </remarks>
    public bool TryPop([NotNullWhen(true)] out T? item)
    {
        if (array is null || count <= 0)
        {
            item = default;
            return false;
        }

        version++;
        count--; // Subtract prematurely, to make count into the index.
        item = array[count]!;
        return true;
    }
    /// <summary>
    /// Retrieves and removes the last item from a buffer.
    /// </summary>
    /// <remarks>
    /// Invalidates all active <see cref="Writer"/>s.
    /// </remarks>
    public T Pop()
    {
        if (array is null || count <= 0)
            throw new InvalidOperationException("Nothing more to pop.");

        version++;
        count--; // Subtract prematurely, to make count into the index.
        return array[count];
    }
    /// <summary>
    /// Ensures that <see cref="PoolableBuffer{T}"/> has at least a given <paramref name="capacity"/>.
    /// </summary>
    /// <remarks>
    /// On success, invalidates all active <see cref="Writer"/>s.
    /// </remarks>
    /// <param name="capacity">Amount of items to ensure this <see cref="PoolableBuffer{T}"/> can hold.</param>
    /// <returns>
    /// <see langword="true"/> - if underlying buffer were resized.
    /// <see langword="false"/> - otherwise.
    /// </returns>
    [MemberNotNull(nameof(array))]
    public bool EnsureCapacity(int capacity)
    {
        if (array is null)
        {
            version++;
            array = ArrayPool<T>.Shared.Rent(BitwiseHelpers.RoundUpToPoT(capacity));
            return true;
        }

        if (capacity > array.Length)
        {
            var tmp = ArrayPool<T>.Shared.Rent(minimumLength: BitwiseHelpers.RoundUpToPoT(capacity));
            Array.Copy(array, 0, tmp, 0, count);
            version++;
            array = tmp;
            ArrayPool<T>.Shared.Return(array, ClearOnReturn);
            return true;
        }

        return false;
    }
    /// <summary>
    /// Same as <see cref="EnsureCapacity(int)"/>, but doesn't advance a version if <see cref="array"/> has changed.
    /// </summary>
    /// <param name="capacity">Amount of items to ensure this <see cref="PoolableBuffer{T}"/> can hold.</param>
    [MemberNotNull(nameof(array))]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    void EnsureCapacityWithoutVersioning(int capacity)
    {
        if (array is null)
        {
            array = ArrayPool<T>.Shared.Rent(minimumLength: BitwiseHelpers.RoundUpToPoT(capacity));
            return;
        }

        if (capacity > array.Length)
        {
            var tmp = ArrayPool<T>.Shared.Rent(minimumLength: BitwiseHelpers.RoundUpToPoT(capacity));
            Array.Copy(array, 0, tmp, 0, count);
            array = tmp;
            ArrayPool<T>.Shared.Return(array, ClearOnReturn);
        }
    }
}
