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

#if NETSTANDARD
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void EnsureCapacity<T>(this List<T> list, int capacity)
    {
        if (list.Capacity < capacity)
            list.Capacity = BitwiseHelpers.RoundToPoT(capacity);
    }
#endif

    public static void AddRange<T>(this List<T> list, ReadOnlySpan<T> span)
    {
        // Makes sure there is enough space from a get-go.
        int count = list.Count + span.Length;
        int capacity = list.Capacity;
        while (count > capacity)
            capacity = checked(capacity << 1); // Multiplication by 2.

        // Appends to the list.
        list.Capacity = capacity;
        foreach (var item in span)
            list.Add(item);
    }
}
