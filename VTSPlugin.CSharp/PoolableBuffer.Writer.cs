using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace VTSPlugin;

partial struct PoolableBuffer<T>
{
    /// <summary>
    /// Writer for writing a linear segment to the underlying <see cref="PoolableBuffer{T}"/>.
    /// </summary>
    /// <remarks>
    /// Be careful when using it. Using <see cref="Pop"/> and <see cref="Push(T)"/> modifies the underlying buffer.
    /// This will invalidate a previously retrieved <see cref="Range"/>.
    /// </remarks>
    public ref struct Writer(ref PoolableBuffer<T> buffer, int start, int count, ushort version)
    {
        /// <summary>
        /// <see cref="System.Range"/>, describing a segment, which this <see cref="Writer"/> is operates on.
        /// </summary>
        public readonly Range Range
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => new(Index.FromStart(start), Index.FromStart(count));
        }
        /// <summary>
        /// <see cref="Span{T}"/>, describing a segment, which this <see cref="Writer"/> is operates on.
        /// </summary>
        /// <remarks>
        /// Be aware that writing to the underlying <see cref="PoolableBuffer{T}"/> using order <see cref="Writer"/>s
        ///  or by using <see cref="PoolableBuffer{T}"/> itself invalidates this span.
        ///  Assume that after any external writing operation, this span can point to an unmanaged region or memory,
        /// </remarks>
        public readonly Span<T> Span
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => buffer.array is not null ? buffer.array.AsSpan(start, count) : [];
        }
        /// <summary>
        /// <see cref="Span{T}"/>, describing the entire buffer this <see cref="Writer"/> can access.
        /// </summary>
        public readonly Span<T> FullSpan
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => buffer.array is not null ? buffer.array.AsSpan(start) : [];
        }
        /// <summary>
        /// <see cref="Span{T}"/>, describing a part of the buffer that this <see cref="Writer"/> can access, but is yet to be modified.
        /// </summary>
        /// <remarks>
        /// Remaining <see cref="Span{T}"/> will contain garbage data, unless <see cref="PoolableBuffer{T}.clearOnReturn"/> was set to <see langword="true"/>.
        /// </remarks>
        public readonly Span<T> RemainingSpan
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => buffer.array is not null ? buffer.array.AsSpan(start + count) : [];
        }
        /// <summary>
        /// How many items this <see cref="Writer"/> can add until the underlying <see cref="PoolableBuffer{T}"/> needs to be resized.
        /// </summary>
        public readonly int Capacity
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => int.Max(0, buffer.Capacity - start);
        }
        /// <summary>
        /// Amount of items added to the underlying <see cref="PoolableBuffer{T}"/> by this <see cref="Writer"/>.
        /// </summary>
        public readonly int Count
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => count;
        }
        /// <summary>
        /// Whether this <see cref="Writer"/> has added no items so far.
        /// </summary>
        public readonly bool IsEmpty
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => count == 0;
        }

        /// <summary>
        /// Underlying buffer on which this <see cref="Writer"/> operates.
        /// </summary>
        private readonly ref PoolableBuffer<T> buffer = ref buffer;
        /// <summary>
        /// Amount of items in a current range, owned by this <see cref="Writer"/>
        /// </summary>
        private int count = count;
        /// <summary>
        /// Index in <see cref="PoolableBuffer{T}"/>, at which this <see cref="Writer"/> has been started.
        /// </summary>
        private readonly int start = start;
        /// <summary>
        /// <see cref="PoolableBuffer{T}.version"/>, at which this <see cref="Writer"/> were made.
        /// </summary>
        private readonly ushort version = version;

        /// <summary>
        /// Pushes a given <paramref name="item"/> to the front.
        /// </summary>
        /// <param name="item"><typeparamref name="T"/> item to push.</param>
        public void Push(T item)
        {
            if (buffer.version != version)
                ThrowModified();

            int c = buffer.count;
            buffer.EnsureCapacity(c + 1);
            buffer.array[c] = item;
            buffer.count = c + 1;
            count++;
        }
        /// <summary>
        /// Tries to peek on a last item this <see cref="Writer"/> wrote, if any.
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public readonly bool TryPeek([NotNullWhen(true)] out T? item)
        {
            if (buffer.version != version)
                ThrowModified();

            var array = buffer.array;
            if (array is null || count <= 0)
            {
                item = default;
                return false;
            }

            item = array[start + count - 1]!;
            return true;
        }
        /// <summary>
        /// Peeks on a last item this <see cref="Writer"/> added.
        /// </summary>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException"><see cref="Writer"/> added no items to peek.</exception>
        public readonly T Peek()
        {
            if (buffer.version != version)
                ThrowModified();

            var array = buffer.array;
            if (array is null || count <= 0)
                throw new InvalidOperationException("Writer added no items to peek.");

            return array[start + count - 1];
        }
        /// <summary>
        /// Tries to retrieve and remove the last item in the sequence of items, owned by this <see cref="Writer"/>.
        /// </summary>
        public bool TryPop([NotNullWhen(true)] out T? item)
        {
            if (buffer.version != version)
                ThrowModified();

            var array = buffer.array;
            if (array is not null && count > start)
            {
                count--;
                item = array[--buffer.count]!;
                return true;
            }

            item = default;
            return false;
        }
        /// <summary>
        /// Retrieves and removes the last item in the sequence of items, owned by this <see cref="Writer"/>.
        /// </summary>
        /// <exception cref="ObjectDisposedException">Underlying <see cref="PoolableBuffer{T}"/> were disposed.</exception>
        /// <exception cref="InvalidOperationException">
        /// There is no more items to pop, OR something external has modified the underlying <see cref="PoolableBuffer{T}"/>.
        /// </exception>
        public T Pop()
        {
            if (buffer.version != version)
                ThrowModified();

            var array = buffer.array;
            if (array is not null && count > start)
            {
                count--;
                return array[--buffer.count];
            }

            throw new InvalidOperationException("Nothing more to pop.");
        }
        /// <summary>
        /// Ensures that this <see cref="Writer"/> has at least a specified <paramref name="capacity"/>.
        /// </summary>
        /// <remarks>
        /// Unlike <see cref="PoolableBuffer{T}.EnsureCapacity(int)"/>, this one doesn't account for all the items this <see cref="Writer"/> cannot own.
        /// It only accounts for a total capacity, starting from where this writer started.
        /// </remarks>
        public readonly void EnsureCapacity(int capacity)
        {
            if (buffer.version != version)
                ThrowModified();

            // We exclude a segment before this writer, since it cannot access that segment of the array.
            buffer.EnsureCapacity(capacity + start);
        }

        [DoesNotReturn]
        [MethodImpl(MethodImplOptions.NoInlining)]
        readonly void ThrowModified()
        {
            if (buffer.array is null)
                throw new ObjectDisposedException("Underlying poolable buffer were disposed!");
            throw new InvalidOperationException("Underlying poolable buffer were modified by externally!");
        }
    }
}
