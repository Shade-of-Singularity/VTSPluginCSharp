using System.Buffers;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using VTSPlugin.Reflections;

namespace VTSPlugin;

/// <summary>
/// <see langword="struct"/>-based, <see cref="ArrayPool{T}.Shared"/>-based temporary list writer.
/// </summary>
/// <remarks>
/// Should be disposed after usage, to return underlying array back to <see cref="ArrayPool{T}.Shared"/>.
/// </remarks>
/// <typeparam name="T">Type of the collection.</typeparam>
public struct RentStack<T> : IDisposable
{
    /// <summary>
    /// Whether the stack is empty.
    /// </summary>
    public readonly bool IsEmpty
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => count == 0;
    }
    /// <summary>
    /// How many items were already pushed to the stack.
    /// </summary>
    public readonly int Count
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => count;
    }

    /// <summary>
    /// Underlying array from <see cref="ArrayPool{T}.Shared"/>.
    /// </summary>
    private T[] array;
    /// <inheritdoc cref="Count"/>
    private int count;

    /// <summary>
    /// Use <see cref="Get(int)"/> instead.
    /// </summary>
    private RentStack(T[] array) => this.array = array;

    /// <summary>
    /// Rents an array from <see cref="ArrayPool{T}.Shared"/> to use as a temporary storage.
    /// </summary>
    public static RentStack<T> Get(int minimumLength = 16) => new(ArrayPool<T>.Shared.Rent(minimumLength));

    /// <summary>
    /// Pushes an <paramref name="item"/> onto the stack.
    /// </summary>
    /// <exception cref="ObjectDisposedException">Already disposed.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Push(T item)
    {
        if (array is null)
            ThrowDisposed();
        if (count >= array.Length)
            GrowUnchecked(ref array);
        array[count++] = item;
    }

    /// <summary>
    /// Pushes an <paramref name="item"/> onto the stack.
    /// </summary>
    /// <exception cref="ObjectDisposedException">Already disposed.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Push(ref readonly T item)
    {
        if (array is null)
            ThrowDisposed();
        if (count >= array.Length)
            GrowUnchecked(ref array);
        array[count++] = item;
    }

    /// <summary>
    /// Peeks onto the last added item on the stack.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly T Peek()
    {
        if (array is null)
            ThrowDisposed();
        if (count <= 0)
            ThrowNothingToPeek();
        return array[count - 1];
    }

    /// <summary>
    /// Tries to peen onto the last added item on the stack.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly bool TryPeek([MaybeNullWhen(false)] out T item)
    {
        if (array is null)
            ThrowDisposed();
        if (count <= 0)
        {
            item = default;
            return false;
        }
        else
        {
            item = array[count - 1];
            return true;
        }
    }

    /// <summary>
    /// Pops last item from the stack.
    /// </summary>
    /// <exception cref="ObjectDisposedException">Already disposed.</exception>
    /// <exception cref="InvalidOperationException">Nothing to pop.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public T Pop()
    {
        if (array is null)
            ThrowDisposed();
        if (count <= 0)
            ThrowNothingToPop();
        return array[--count];
    }

    /// <summary>
    /// Tries to pop the last item from the stack.
    /// </summary>
    /// <exception cref="ObjectDisposedException">Already disposed.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TryPop([MaybeNullWhen(false)] out T item)
    {
        if (array is null)
            ThrowDisposed();
        if (count <= 0)
        {
            item = default;
            return false;
        }
        else
        {
            item = array[count--];
            return true;
        }
    }

    /// <remarks>
    /// Semi-intentionally no explicit inlining, because it's a big method.
    /// </remarks>
    static void GrowUnchecked(ref T[] array)
    {
        var input = array;
        var temp = ArrayPool<T>.Shared.Rent(input.Length + 1);
        Array.Copy(input, temp, input.Length);
        array = temp;
        ArrayPool<T>.Shared.Return(input, IsReferenceOrContainsReferences<T>.Result);
    }

    /// <summary>
    /// Translates written <see cref="RentStack{T}"/> segment into a span.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly ReadOnlySpan<T> AsSpan() => new(array, 0, count);

    /// <summary>
    /// Turns a written part of the stack into an array of <typeparamref name="T"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly T[] ToArray()
    {
        if (array is null)
            ThrowDisposed();
        if (count == 0)
            return [];
        T[] values = new T[count];
        Array.Copy(array, values, count);
        return values;
    }

    /// <summary>
    /// Turns a written part of the stack into an array of <typeparamref name="T"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly T[] ToArray(int count)
    {
        if (array is null)
            ThrowDisposed();
        if (count == 0)
            return [];
        if (this.count < count)
            ThrowCountLargerThanStack();
        T[] values = new T[count];
        Array.Copy(array, values, count);
        return values;
    }

    /// <summary>
    /// Turns a written part of the stack into a list of <typeparamref name="T"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly List<T> ToList()
    {
        if (array is null)
            ThrowDisposed();
        List<T> list = [];
#if NETSTANDARD2_0
        for (int i = 0; i < count; i++)
            list.Add(array[i]);
#else
        list.AddRange(array, 0, count);
#endif
        return list;
    }

    /// <summary>
    /// Turns a written part of the stack into a list of <typeparamref name="T"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly List<T> ToList(int count)
    {
        if (array is null)
            ThrowDisposed();
        if (this.count < count)
            ThrowCountLargerThanStack();
        List<T> list = [];
#if NETSTANDARD2_0
        for (int i = 0; i < count; i++)
            list.Add(array[i]);
#else
        list.AddRange(array, 0, count);
#endif
        return list;
    }

    /// <summary>
    /// Turns a written part of the stack into a hash set of <typeparamref name="T"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly HashSet<T> ToHashSet()
    {
        if (array is null)
            ThrowDisposed();
        HashSet<T> set = [];
        for (int i = 0; i < count; i++)
            set.Add(array[i]);
        return set;
    }

    /// <summary>
    /// Turns a written part of the stack into a hash set of <typeparamref name="T"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly HashSet<T> ToHashSet(int count)
    {
        if (array is null)
            ThrowDisposed();
        if (this.count < count)
            ThrowCountLargerThanStack();
        HashSet<T> set = [];
        for (int i = 0; i < count; i++)
            set.Add(array[i]);
        return set;
    }

    /// <summary>
    /// Clears a written portion of the list.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Clear()
    {
        if (array is null)
            ThrowDisposed();
        if (IsReferenceOrContainsReferences<T>.Result)
            Array.Clear(array, 0, count);
        count = 0;
    }

    /// <summary>
    /// Releases underlying array back to the pool.
    /// </summary>
    public void Dispose()
    {
        Clear();
        if (array is not null)
        {
            ArrayPool<T>.Shared.Return(array, false);
            array = null!;
        }
    }

    /// <summary>
    /// Retrieves an enumerator to enumerate over the underlying collection.
    /// </summary>
    public readonly ReadOnlySpan<T>.Enumerator GetEnumerator() => new ReadOnlySpan<T>(array, 0, count).GetEnumerator();

    [DoesNotReturn]
    [MethodImpl(MethodImplOptions.NoInlining)]
    static void ThrowDisposed() => throw new ObjectDisposedException($"{typeof(RentStack<T>).Name} is already disposed.");

    [DoesNotReturn]
    [MethodImpl(MethodImplOptions.NoInlining)]
    static void ThrowNothingToPop() => throw new InvalidOperationException("There is no items to pop.");

    [DoesNotReturn]
    [MethodImpl(MethodImplOptions.NoInlining)]
    static void ThrowNothingToPeek() => throw new InvalidOperationException("There is no items to peek.");

    [DoesNotReturn]
    [MethodImpl(MethodImplOptions.NoInlining)]
    static void ThrowCountLargerThanStack() => throw new InvalidOperationException("count is larger than the stack size.");
}
