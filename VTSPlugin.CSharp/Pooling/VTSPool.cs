// Keeps around one reference to a most recently used instance per thread.
// Note: were removed, because it might lead to memory leaks with IVTSPacketSerializers,
//  where they might remain dormant on background thread's field and never used again.
// #define THREAD_STATIC
using System.Buffers;
using System.Collections.Concurrent;
using System.Runtime.CompilerServices;

namespace VTSPlugin.Pooling;

/// <summary>
/// Special pool, designed specifically for <see cref="VTSPlugin"/> needs.
/// </summary>
/// <remarks>
/// During development, were made into a <see langword="static"/> <see langword="class"/>,
///  because <see cref="VTSJsonConstructibleWithAttribute"/> required a global static pool instance.
/// If you want to suggest a change to <see cref="VTSPool"/> - let us know! There's always room for improvement
/// (here in particular, with <see cref="ThreadStaticAttribute"/>s).
/// Note: since Json and pooling compatbility is now retired - we can consider making the pool local again.
/// </remarks>
public static class VTSPool
{
    /// <summary>
    /// Default capacity (per item type) for the pool to have.
    /// </summary>
    static readonly int DefaultCapacity = Math.Max(4, Environment.ProcessorCount * 4);
    /// <summary>
    /// Some minimum capacity is needed, because calls to capacity are not thread-safe,
    /// and actual amount of stored items is within range: [capacity : capacity + processor count - 1].
    /// </summary>
    static readonly int MinimumCapacity = Math.Max(1, Environment.ProcessorCount);
    /// <summary>
    /// Gets pool capacity for a specific type of item.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int GetPoolCapacity<T>() where T : class, IVTSPoolable => Pool<T>.Capacity;
    /// <summary>
    /// Sets capacity for a specific type of item.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void SetPoolCapacity<T>(int capacity) where T : class, IVTSPoolable => Pool<T>.Capacity = capacity;
    /// <summary>
    /// Rents an instance of <typeparamref name="T"/> from a pool, or constructs a new one using default .ctor.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static T Rent<T>() where T : class, IVTSPoolable, new() => Pool<T>.Rent<T>();
    /// <summary>
    /// Rents an instance of <typeparamref name="T"/> from a pool, or constructs a new one using <paramref name="ctor"/> function.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static T Rent<T>(Func<T> ctor) where T : class, IVTSPoolable => Pool<T>.Rent(ctor);
    /// <summary>
    /// Returns <typeparamref name="T"/> to the pool.
    /// Automatically resets instance using <see cref="IVTSPoolable.Reset"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Return<T>(T item) where T : class, IVTSPoolable => Pool<T>.Return(item);

    /// TODO: Might use implementation from: https://github.com/dotnet/dotnet/blob/main/src/aspnetcore/src/ObjectPool/src/DefaultObjectPool.cs
    /// Or: https://github.com/dotnet/dotnet/blob/b0f34d51fccc69fd334253924abd8d6853fad7aa/src/runtime/src/libraries/System.Collections.Concurrent/src/System/Collections/Concurrent/ConcurrentStack.cs
    /// Or whatever is ArrayPool uses underneath - I heard it uses <see cref="ThreadStaticAttribute"/>s there.
    /// P.S.: Thread-static implementation is what <see cref="ArrayPool{T}.Shared"/> uses under the hood.
    ///  But, even though it's powerful - in our case <see cref="VTSPool"/> moves instances between threads.
    ///  As a result, thread-local instances are drained, and allocated to other threads instead,
    ///  diminishing benefits from having thread-local instances.
    ///  In short - performance becomes the same as not using them.
    ///  Arguably even worse, since it leaves a few instances just randomly lingering around unused.
    static class Pool<T> where T : class, IVTSPoolable
    {
        public static int Capacity
        {
            get;
            set
            {
                value = Math.Max(MinimumCapacity, value);
                field = value;
                while (value > Stack.Count)
                    Stack.TryPop(out _);
            }
        } = DefaultCapacity;

#if THREAD_STATIC
        [ThreadStatic] static T? ThreadInstance;
#endif
        static readonly ConcurrentStack<T> Stack = new();
        public static Y Rent<Y>() where Y : T, new()
        {
#if THREAD_STATIC
            if (ThreadInstance is not null)
            {
                Y result = (Y)ThreadInstance;
                ThreadInstance = default;
                return result;
            }
            else
#endif
            {
                if (Stack.TryPop(out var result))
                {
                    return (Y)result;
                }
                else return new Y();
            }
        }

        public static T Rent(Func<T> ctor)
        {
#if THREAD_STATIC
            if (ThreadInstance is not null)
            {
                T result = ThreadInstance;
                ThreadInstance = default;
                return result;
            }
            else
#endif
            {
                if (Stack.TryPop(out var result))
                {
                    return result;
                }
                else
                {
                    if (ctor is null) // Should only take 4 instructions with good branch prediction.
                        throw new ArgumentNullException(nameof(ctor));
                    return ctor();
                }
            }
        }

        public static void Return(T item)
        {
            if (item is null) // Should only take 4 instructions with good branch prediction.
                throw new ArgumentNullException(nameof(item));

            item.Reset();
#if THREAD_STATIC
            if (ThreadInstance is null) ThreadInstance = item;
            else
            {
                // Prioritize storing most recent instance in a Thread-static field.
                (ThreadInstance, item) = (item, ThreadInstance);

                if (Stack.Count < Capacity)
                    Stack.Push(item);
            }
#else
            if (Stack.Count < Capacity)
                Stack.Push(item);
#endif
        }
    }
}