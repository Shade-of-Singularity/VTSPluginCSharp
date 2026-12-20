using System.Buffers;
using System.Runtime.CompilerServices;

namespace VTSPlugin;

/// <summary>
/// Helper extensions for working with <see cref="InputCollection{T}"/>s.
/// </summary>
public static class InputCollectionExtensions
{
    /// <summary>
    /// Constructs collection from stack-only span.
    /// </summary>
    /// <remarks>
    /// An array will not be allocated to store its values, unless <see cref="InputCollection{T}.ToSegment"/> is used.
    /// </remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static InputCollection<T> ToInput<T>(this ReadOnlySpan<T> span) => new(span);

    /// <summary>
    /// Constructs collection from an arbitrary list.
    /// </summary>
    /// <remarks>
    /// This allocates a new array from <see cref="ArrayPool{T}.Shared"/>.
    /// </remarks>
    public static InputCollection<T> ToInput<T>(this List<T> list)
    {
        int total = list.Count;
        var array = ArrayPool<T>.Shared.Rent(total);
        list.CopyTo(array);
        return new(0, total, array);
    }

    /// <summary>
    /// Constructs collection from an arbitrary list.
    /// </summary>
    /// <remarks>
    /// This allocates a new array from <see cref="ArrayPool{T}.Shared"/>.
    /// </remarks>
    public static InputCollection<T> ToInput<T>(this List<T> list, int start)
    {
        int total = list.Count - start;
        if (total < 0)
            throw new ArgumentOutOfRangeException(nameof(start), "Argument is outside of the list bounds.");

        var array = ArrayPool<T>.Shared.Rent(total);
        list.CopyTo(start, array, 0, total);
        return new(start, total, array);
    }

    /// <summary>
    /// Constructs collection from an arbitrary list.
    /// </summary>
    /// <remarks>
    /// This allocates a new array from <see cref="ArrayPool{T}.Shared"/>.
    /// </remarks>
    public static InputCollection<T> ToInput<T>(this List<T> list, int start, int count)
    {
        int total = list.Count - start;
        if (total < count)
            throw new ArgumentOutOfRangeException(nameof(count), "Range is outside of the list bounds.");

        var array = ArrayPool<T>.Shared.Rent(count);
        list.CopyTo(start, array, 0, count);
        return new(start, count, array);
    }

    /// <summary>
    /// Constructs collection from an arbitrary hash set.
    /// </summary>
    /// <remarks>
    /// This allocates a new array from <see cref="ArrayPool{T}.Shared"/>.
    /// </remarks>
    public static InputCollection<T> ToInput<T>(this HashSet<T> set)
    {
        int total = set.Count;
        var array = ArrayPool<T>.Shared.Rent(total);
        set.CopyTo(array);
        return new(0, total, array);
    }

    /// <summary>
    /// Constructs collection from another arbitrary collection (not confusing at all, what do you mean).
    /// </summary>
    /// <remarks>
    /// This allocates a new array from <see cref="ArrayPool{T}.Shared"/>.
    /// </remarks>
    public static InputCollection<T> ToInput<T>(this ICollection<T> collection)
    {
        int total = collection.Count;
        var array = ArrayPool<T>.Shared.Rent(total);
        collection.CopyTo(array, 0);
        return new(0, total, array);
    }
}
