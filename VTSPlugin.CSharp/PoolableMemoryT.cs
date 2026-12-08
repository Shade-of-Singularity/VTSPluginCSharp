using System.Buffers;
using System.Collections;
using System.Runtime.CompilerServices;

namespace VTSPlugin;

/// <summary>
/// Wrapper around <see cref="IMemoryOwner{T}"/>, allowing to provide a specific memory range.
/// </summary>
/// <remarks>
/// If <typeparamref name="T"/> is a reference type - <see cref="Memory"/> will be cleared as well.
/// </remarks>
[CollectionBuilder(typeof(PoolableMemoryBuilder), nameof(PoolableMemoryBuilder.Create))]
public readonly struct PoolableMemory<T> : IEnumerable<T>, IDisposable
{
    public static readonly PoolableMemory<T> Empty = default;
    static readonly bool ClearArrayOnReturn = !typeof(T).IsValueType;
    public bool IsEmpty => count == 0;
    public Memory<T> Memory => count > 0 ? owner!.Memory[start..count] : Memory<T>.Empty;
    private readonly IMemoryOwner<T>? owner;
    private readonly int start;
    private readonly int count;

    public PoolableMemory(IMemoryOwner<T> owner, int start, int count)
    {
        if (owner is null)
            throw new ArgumentNullException(nameof(owner));

        if (owner.Memory.Length < start + count)
            throw new ArgumentException($"{nameof(start)} + {nameof(count)} is outside of the {nameof(owner)}'s memory length!");

        this.owner = owner;
        this.start = start;
        this.count = count;
    }

    internal PoolableMemory(int start, int count, IMemoryOwner<T>? uncheckedOwner)
    {
        owner = uncheckedOwner;
        this.start = start;
        this.count = count;
    }

    public void Dispose()
    {
        if (owner is not null)
        {
            if (ClearArrayOnReturn)
                owner.Memory[start..count].Span.Clear();
            owner.Dispose();
        }
    }

    public override string ToString() => $"{typeof(PoolableMemory<T>).FullName} [{count}]";
    public Span<T>.Enumerator GetEnumerator() => Memory.Span.GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => ((IEnumerable<T>)this).GetEnumerator();
    IEnumerator<T> IEnumerable<T>.GetEnumerator()
    {
        foreach (var item in Memory.Span)
            yield return item;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void CopyTo(T[] array) => CopyTo(array, 0);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void CopyTo(T[] array, int start)
    {
        if (array.Length < start + count)
            throw new ArgumentException($"Array cannot contain all the items at this position");

        Memory.Span.CopyTo(array.AsSpan(start, count));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void CopyTo(List<T> list) => list.AddRange(Memory.Span);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void CopyTo(HashSet<T> set)
    {
        foreach (T item in Memory.Span)
            set.Add(item);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void CopyTo(ICollection<T> collection)
    {
        foreach (T item in Memory.Span)
            collection.Add(item);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void CopyTo<Y>(Y collection) where Y : struct, ICollection<T> // Allows struct collections.
    {
        foreach (T item in Memory.Span)
            collection.Add(item);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static PoolableMemory<T> UnsafeFrom(IMemoryOwner<T> uncheckedOwner, int start, int count) => new(start, count, uncheckedOwner);
    public static implicit operator ReadOnlyPoolableMemory<T>(PoolableMemory<T> memory) => new(memory.start, memory.count, memory.owner);
}
