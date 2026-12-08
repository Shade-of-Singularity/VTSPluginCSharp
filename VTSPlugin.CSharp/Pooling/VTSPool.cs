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
/// </remarks>
public static class VTSPool
{
    /// <summary>
    /// Default capacity (per item type) for the pool to have.
    /// </summary>
    static readonly int DefaultCapacity = Environment.ProcessorCount * 2 + 1;
    /// <summary>
    /// Gets pool capacity for a specific type of item.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int GetPoolCapacity<T>() where T : IVTSPoolable => Pool<T>.Capacity;
    /// <summary>
    /// Sets capacity for a specific type of item.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void SetPoolCapacity<T>(int capacity) where T : IVTSPoolable => Pool<T>.Capacity = capacity;
    /// <summary>
    /// Rents an instance of <typeparamref name="T"/> from a pool, or constructs a new one using default .ctor.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static T Rent<T>() where T : IVTSPoolable, new() => Pool<T>.Rent<T>();
    /// <summary>
    /// Rents an instance of <typeparamref name="T"/> from a pool, or constructs a new one using <paramref name="ctor"/> function.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static T Rent<T>(Func<T> ctor) where T : IVTSPoolable => Pool<T>.Rent(ctor);
    /// <summary>
    /// Returns <typeparamref name="T"/> to the pool.
    /// Automatically resets instance using <see cref="IVTSPoolable.Reset"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Return<T>(T packet) where T : IVTSPoolable => Pool<T>.Return(packet);

    /// TODO: Might use implementation from: https://github.com/dotnet/dotnet/blob/main/src/aspnetcore/src/ObjectPool/src/DefaultObjectPool.cs
    /// Or: https://github.com/dotnet/dotnet/blob/b0f34d51fccc69fd334253924abd8d6853fad7aa/src/runtime/src/libraries/System.Collections.Concurrent/src/System/Collections/Concurrent/ConcurrentStack.cs
    /// Or whatever is ArrayPool uses underneath - I heard it uses <see cref="ThreadStaticAttribute"/>s there.
    static class Pool<T> where T : IVTSPoolable
    {
        public static int Capacity
        {
            get
            {
                int result;
                bool taken = false;
                Lock.Enter(ref taken);
                result = field;
                if (taken) Lock.Exit(true);
                return result;
            }
            set
            {
                value = Math.Max(0, value);
                // Changing capacity is expensive, but infrequent.
                // Momentary spinning should cause issues.
                bool taken = false;
                Lock.Enter(ref taken);
                if (field != value)
                {
                    // Truncates the stack.
                    int count = Stack.Count;
                    if (count > value)
                    {
                        do
                        {
                            Stack.Pop();
                            count--; // Avoids re-fetching via Count property.
                        }
                        while (count > value);
                        Stack.TrimExcess();
                    }
                    field = value;
                }
                if (taken) Lock.Exit(true);
            }
        } = DefaultCapacity;

        static readonly Stack<T> Stack = new(DefaultCapacity);
        static SpinLock Lock = new(); // Should not be readonly.
        public static Y Rent<Y>() where Y : T, new()
        {
            bool taken = false;
            Lock.Enter(ref taken);

            if (Stack.TryPop(out T? result))
                goto CastAndReturn; // Cast outside of a lock.

            if (taken) Lock.Exit(true);
            return new();

            CastAndReturn:
            return (Y)result;
        }

        public static T Rent(Func<T> ctor)
        {
            bool taken = false;
            Lock.Enter(ref taken);

            if (Stack.TryPop(out T? result))
                goto CastAndReturn; // Cast outside of a lock.

            if (taken) Lock.Exit(true);
            return ctor();

            CastAndReturn:
            return result;
        }

        public static void Return(T instance)
        {
            if (instance is null) // Should only take 4 instructions with good branch prediction.
                throw new ArgumentNullException(nameof(instance));

            // Note: most memory performant solution will be to reset values after checking if stack has space for the item.
            //  This way, GC will be able to collect the reference with all the fields, without us needing to do extra work.
            //  But doing so requires us resetting the item in the lock scope, which will consume shared resources.
            //  No benchmarking was done on this method, so decision whether to leave it out of the score was made arbitrarily,
            instance.Reset();
            bool taken = false;
            Lock.Enter(ref taken);

            if (Stack.Count < Capacity)
                Stack.Push(instance);

            if (taken) Lock.Exit(true);
        }
    }
}