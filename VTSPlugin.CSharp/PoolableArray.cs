namespace VTSPlugin;

//internal readonly struct PoolableArray<T>
//{
//    public bool IsEmpty => Length <= 0;
//    public T[] Array { get; }
//    public int Start { get; }
//    public int Length { get; }
//    public PoolableArray(T[] array, int start, int length)
//    {
//        if (array is null)
//            throw new ArgumentNullException(nameof(array));
//        if (array.Length < start + length)
//            throw new ArgumentException($"{nameof(array)} is too small to contain a given range!");

//        Array = array;
//        Start = start;
//        Length = length;
//    }
//    public PoolableArray(int start, int length, T[] uncheckedArray)
//    {
//        Array = uncheckedArray;
//        Start = start;
//        Length = length;
//    }

//    public Memory<T> Memory => Length > 0 ? Array.AsMemory(Start, Length) : Memory<T>.Empty;
//    public Span<T> Span => Length > 0 ? Array.AsSpan(Start, Length) : [];
//    public static PoolableArray<T> Rent(int minimumLength)
//    {
//        return new(0, minimumLength, ArrayPool<T>.Shared.Rent(minimumLength));
//    }
//}
