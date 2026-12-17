//using System.Runtime.CompilerServices;

//namespace VTSPlugin.Pooling;

///// <summary>
///// Special kind of <see cref="VTSPool"/>, where some instances can be released to GC under high concurrency.
///// </summary>
///// <remarks>
///// A few ns faster than <see cref="VTSPool"/>, but much more cooperative with GC.
///// Will be tweaked in the future for even better performance, including per-thread instancing.
///// </remarks>
//public static class VTSLake
//{
//    static readonly int MinimumPoolSize = Math.Min(Math.Max(2, Environment.ProcessorCount * 2), 8);
//    static readonly int DefaultMaximumPoolSize = Math.Max(16, Environment.ProcessorCount * 8);
//    static class Pool<T> where T : IVTSResponseHandler, new()
//    {
//        static T[] Array = new T[MinimumPoolSize];
//        static int Capacity;
//        static int Reserve;
//        static int Count;
//        static int Lock;
//        public static void SetCapacity(int capacity)
//        {
//            if (capacity < 0)
//                throw new ArgumentOutOfRangeException(nameof(capacity), "Value cannot be negative.");
//            capacity = Math.Max(MinimumPoolSize, capacity);
//            int reserve = BitwiseHelpers.RoundUpToPoT(capacity);

//            if (Interlocked.CompareExchange(ref Lock, 1, 0) == 0)
//            {
//                if (Reserve != reserve && reserve < Array.Length)
//                {
//                    // Resizes down if needed.
//                    System.Array.Resize(ref Array, reserve);
//                }
//                Capacity = capacity;
//                Reserve = reserve;
//                Volatile.Write(ref Lock, 0);
//            }
//        }
//        public static int GetCapacity() => Capacity;
//        public static void Rent()
//    }

//    /// <summary>
//    /// Sets maximum capacity of the underlying pool for items <typeparamref name="T"/>.
//    /// </summary>
//    [MethodImpl(MethodImplOptions.AggressiveInlining)]
//    public static void SetCapacity<T>(int capacity) where T : IVTSResponseHandler, new() => Pool<T>.SetCapacity(capacity);

//    /// <summary>
//    /// Retrieves maximum capacity of items for the underlying pool of items <typeparamref name="T"/>.
//    /// </summary>
//    [MethodImpl(MethodImplOptions.AggressiveInlining)]
//    public static int GetCapacity<T>(int capacity) where T : IVTSResponseHandler, new() => Pool<T>.GetCapacity();

//    /// <summary>
//    /// Rends a given <typeparamref name="T"/> item from the underlying pool, or creates a new item.
//    /// </summary>
//    [MethodImpl(MethodImplOptions.AggressiveInlining)]
//    public static T Rent<T>() where T : IVTSResponseHandler, new() => Pool<T>.Rent();

//    /// <summary>
//    /// Returns <typeparamref name="T"/> to the pool if there is still enough capacity.
//    /// </summary>
//    /// <remarks>
//    /// Under high concurrency, some <typeparamref name="T"/> instances are released to <see cref="GC"/>.
//    /// </remarks>
//    /// <typeparam name="T"></typeparam>
//    /// <param name="item"></param>
//    [MethodImpl(MethodImplOptions.AggressiveInlining)]
//    public static void Rent<T>(T item) where T : IVTSResponseHandler, new() => Pool<T>.Return(item);
//}
