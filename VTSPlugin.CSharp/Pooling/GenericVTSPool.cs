using System.Runtime.CompilerServices;

namespace VTSPlugin.Pooling;

/// <summary>
/// Default implementation for <see cref="VTSPool.Global"/> based on C#'s generics.
/// </summary>
/// <remarks>
/// Uses C#'s application memory mapping directly (a.k.a. generics).
/// Class cannot not be instantiated more than once. Use <see cref="Instance"/> directly.
/// </remarks>
public sealed class GenericVTSPool : VTSPool
{
    /// <summary>
    /// Global <see cref="GenericVTSPool"/> implementation to be reused everywhere.
    /// </summary>
    public static readonly GenericVTSPool Instance = new();

    /// TODO: Might use implementation from: https://github.com/dotnet/dotnet/blob/main/src/aspnetcore/src/ObjectPool/src/DefaultObjectPool.cs
    /// Or: https://github.com/dotnet/dotnet/blob/b0f34d51fccc69fd334253924abd8d6853fad7aa/src/runtime/src/libraries/System.Collections.Concurrent/src/System/Collections/Concurrent/ConcurrentStack.cs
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
                bool taken = false;
                try
                {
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
                }
                finally { if (taken) Lock.Exit(true); }
            }
        } = DefaultCapacity;

        static readonly Stack<T> Stack = new(DefaultCapacity);
        static SpinLock Lock = new(); // Should not be readonly.
        public static Y Rent<Y>() where Y : T, new()
        {
            T? result;
            bool taken = false;
            try
            {
                Lock.Enter(ref taken);
                if (Stack.TryPop(out result))
                    goto CastAndReturn; // Cast outside of a lock.
            }
            finally { if (taken) Lock.Exit(true); }
            return new();

            CastAndReturn:
            return (Y)result;
        }

        public static T Rent(Func<T> ctor)
        {
            T? result;
            bool taken = false;
            try
            {
                Lock.Enter(ref taken);
                if (Stack.TryPop(out result))
                    goto CastAndReturn; // Cast outside of a lock.
            }
            finally { if (taken) Lock.Exit(true); }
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
            try
            {
                Lock.Enter(ref taken);
                if (Stack.Count < Capacity)
                    Stack.Push(instance);
            }
            finally { if (taken) Lock.Exit(true); }
        }
    }

    /// <summary>
    /// .ctor is made private so you can never instantiate <see cref="GenericVTSPool"/> twice.
    /// </summary>
    private GenericVTSPool() { }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override int GetPoolCapacity<T>() => Pool<T>.Capacity;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override void SetPoolCapacity<T>(int capacity) => Pool<T>.Capacity = capacity;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override T Rent<T>() => Pool<T>.Rent<T>();

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override T Rent<T>(Func<T> ctor) => Pool<T>.Rent(ctor);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override void Return<T>(T packet) => Pool<T>.Return(packet);
}