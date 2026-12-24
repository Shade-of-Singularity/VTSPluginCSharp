using System.Runtime.CompilerServices;

namespace VTSPlugin;

/// <summary>
/// Some extensions for working with <see cref="List{T}"/>s.
/// </summary>
public static class ListExtensions
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void ClearTrim<T>(this List<T> list, int capacity)
    {
        list.Clear();
        if (list.Capacity > capacity)
            list.Capacity = capacity;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Trim<T>(this List<T> list, int capacity)
    {
        for (int index = list.Count - 1; index >= capacity; index--)
            list.RemoveAt(index);

        if (list.Capacity > capacity)
            list.Capacity = capacity;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void TrimExcess<T>(this List<T> list, int capacity)
    {
        capacity = Math.Max(list.Count, capacity);
        if (list.Capacity > capacity)
            list.Capacity = capacity;
    }

#if !NET6_0_OR_GREATER
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void EnsureCapacity<T>(this List<T> list, int capacity)
    {
        if (list.Capacity < capacity)
            list.Capacity = BitwiseHelpers.RoundUpToPoT(capacity);
    }
#endif

#if !NET6_0_OR_GREATER
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void AddRange<T>(this List<T> list, params ReadOnlySpan<T> span)
    {
        foreach (var item in span)
            list.Add(item);
    }
#endif

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void AddRange<T>(this List<T> list, T[] array, int start)
    {
        int count = array.Length - start;
        for (int i = start; i < count; i++)
            list.AddRange(array[i]);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void AddRange<T>(this List<T> list, T[] array, int start, int count)
    {
        count += start;
        for (int i = start; i < count; i++)
            list.Add(array[i]);
    }

    public static bool SafeSequenceEqual<T>(this List<T>? left, List<T>? right)
    {
        if (left is null)
        {
            return right is null;
        }
        else if (right is null)
        {
            return left.Count == 0;
        }

        // Note: this LINQ call, in regular C#, uses zero-allocation approach if two collections are ICollection<T>.
        //  This is true for WPF and Console.
        //  But not guaranteed for Godot (they use mono?).
        //  And not guaranteed for Unity, since they use an older mono version.
        return left.SequenceEqual(right);
    }
}
