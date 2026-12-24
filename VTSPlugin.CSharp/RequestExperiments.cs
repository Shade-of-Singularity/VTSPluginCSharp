//using Cysharp.Threading.Tasks;
//using VTSPlugin.Requests;

//namespace VTSPlugin;

//public static class RequestExperiments
//{
//    static readonly string[] StringsA = ["a", "a", "a"];
//    static readonly string[] StringsB = ["a", "a", "a"];
//    public static void Main()
//    {
//        // Note: ultimately, I don't need this API, since request methods will input PoolableMemory or PoolableArrays instead.
//        //  But I'm definitely surprised I managed to condense a very memory-optimized structure just like this.
//        //  Wow.
//        VTSStructItemUnloadRequest request = new()
//        {
//            UnloadAllInScene = true,
//            UnloadAllLoadedByThisPlugin = true,
//            AllowUnloadingItemsLoadedByUserOrOtherPlugins = true,
//            InstanceIDs = StringsA,
//            FileNames = StringsB,
//        };
//    }
//}

////public sealed class EventMapHandlerEqualityComparer : EqualityComparer<EventMapHandler>
////{
////    /// <summary>
////    /// Static instance to be used everywhere.
////    /// </summary>
////    public static readonly EventMapHandlerEqualityComparer Instance = new();
////    /// <remarks>
////    /// .ctor is hidden so <see cref="TypeEqualityComparer"/> cannot be instantiated.
////    /// <see cref="Instance"/> should be used instead.
////    /// </remarks>
////    private EventMapHandlerEqualityComparer() { }

////    /// <inheritdoc/>
////    public override bool Equals(EventMapHandler? x, EventMapHandler? y) => x == y;

////    /// <inheritdoc/>
////    public override int GetHashCode([DisallowNull] EventMapHandler obj) => obj.Type.TypeHandle.Value.GetHashCode();
////}

////public sealed class EventMapHandler(Type type)
////{
////    public readonly Type Type = type;
////    public Delegate? Delegate;
////}

//// TODO: Account for Unity and Godot removing the reference to the object.
////  However, account that those environments are also syncronous.
////public sealed class ConcurrentEventMap
////{
////    readonly ConcurrentDictionary<Type, Entry> Map = [with(TypeEqualityComparer.Instance)];
////    sealed class Entry
////    {
////        public Delegate? Delegate;
////    }

////    public void Add<T>(T handler) where T : Delegate
////    {
////        Map.AddOrUpdate(typeof(T),
////            addValueFactory: (type, handler) => new() { Delegate = handler },
////            updateValueFactory: (type, entry, handler) =>
////            {
////                entry.Delegate = Delegate.Combine(entry.Delegate, handler);
////                return entry;
////            },
////            factoryArgument: handler);
////    }

////    public void Remove<T>(T handler) where T : Delegate
////    {
////        Map.AddOrUpdate(typeof(T),
////            addValueFactory: (type, handler) => new() { Delegate = handler },
////            updateValueFactory: (type, entry, handler) =>
////            {
////                entry.Delegate = Delegate.Remove(entry.Delegate, handler);
////                return entry;
////            },
////            factoryArgument: handler);
////    }

////    public T? Get<T>() where T : Delegate
////    {
////        Map.TryGetValue(typeof(T), out var entry);
////        return entry?.Delegate as T;
////    }
////}

////public class Usage
////{
////    readonly ConcurrentEventMap Map = new();
////    delegate void CommonEventHandler(object state);
////    public void Examples()
////    {
////        Map.Add<CommonEventHandler>(HandleState);

////        // Imagine those calls are under concurrency.
////        Map.Get<CommonEventHandler>()?.Invoke("some state");
////        Map.Remove<CommonEventHandler>(HandleState);
////    }

////    static void HandleState(object state) => Console.WriteLine($"State: {state}");
////}

////public static class EventMapExamples
////{
////    sealed class SimplePacket : VTSPacket;
////    delegate void SimplePacketHandler(SimplePacket packet);
////    public static void Simple()
////    {
////        OldEventMap map = new();

////        map.Add<Action<bool>>(static (state) => { });
////        map.Get<Action<bool>>()?.Invoke(true);
////        map.RemoveAll<Action<bool>>();

////        map.Add<Func<int, float>>(static (state) => state);
////        map.Get<Func<int, float>>()?.Invoke(1412);
////        map.RemoveAll<Func<int, float>>();

////        map.Add<SimplePacketHandler>(static (packet) => { });
////        map.Get<SimplePacketHandler>()?.Invoke(new());
////        map.RemoveAll<SimplePacketHandler>();
////    }
////}

/////// <summary>
/////// Defines contract for <see cref="OldEventMap"/> and <see cref="ConcurrentEventMap"/>
/////// </summary>
/////// NOTE: Design doesn't support concurrenct invocations! This needs to be fixed.
////public abstract class OldAbstractEventMap
////{
////    public abstract bool Add<T>(T handler) where T : Delegate;
////    public abstract bool Remove<T>(T handler) where T : Delegate;
////    public abstract bool RemoveAll<T>() where T : Delegate;
////    public abstract bool TryGet<T>([NotNullWhen(true)] out T? handler) where T : Delegate;
////    public abstract T? Get<T>() where T : Delegate;
////    public abstract void Clear();
////}

/////// <summary>
/////// Map, storing specific event handler delegates.
/////// </summary>
/////// <remarks>
/////// Cannot (and should not) be used for iterating over all handlers.
/////// </remarks>
//////public sealed class ConcurrentEventMap : AbstractEventMap
//////{
//////    readonly HashSet<EventMapHandler> Map = [with(EventMapHandlerEqualityComparer.Instance)];
//////    SpinLock Lock = new();
//////}

/////// <summary>
/////// Syncronous event map, storing specific <see langword="event"/>s.
/////// </summary>
/////// <remarks>
/////// Cannot (and should not) be used for iterating over all handlers - collection is strictly type-safe.
/////// </remarks>
////public sealed class OldEventMap : OldAbstractEventMap
////{
////    sealed class Entry
////    {
////        public Delegate? Delegate;
////    }

////    readonly Dictionary<Type, Entry> Map = [with(TypeEqualityComparer.Instance)];

////    public override bool Add<T>(T handler)
////    {
////        if (Map.TryGetValue(typeof(T), out var cls))
////        {
////            var original = cls.Delegate;
////            var combined = Delegate.Combine(original, handler);
////            cls.Delegate = combined;
////            return original != combined;
////        }

////        Map[typeof(T)] = new()
////        {
////            Delegate = handler
////        };
////        return true;
////    }

////    public override bool Remove<T>(T handler)
////    {
////        if (Map.TryGetValue(typeof(T), out var cls))
////        {
////            var original = cls.Delegate;
////            var reduced = Delegate.Remove(original, handler);
////            cls.Delegate = reduced;
////            return original != reduced;
////        }

////        return false;
////    }

////    public override bool TryGet<T>([NotNullWhen(true)] out T? handler) where T : class
////    {
////        if (Map.TryGetValue(typeof(T), out var cls))
////        {
////            var result = cls.Delegate as T;
////            handler = result;
////            return result is not null;
////        }

////        handler = default;
////        return false;
////    }

////    public override T? Get<T>() where T : class
////    {
////        if (Map.TryGetValue(typeof(T), out var cls))
////        {
////            return cls.Delegate as T;
////        }

////        return default;
////    }

////    public override bool RemoveAll<T>()
////    {
////        if (Map.TryGetValue(typeof(T), out var cls))
////        {
////            cls.Delegate = null;
////            return true;
////        }

////        return false;
////    }

////    public override void Clear()
////    {
////        foreach (var pair in Map)
////            pair.Value.Delegate = null;
////    }
////}

using Cysharp.Threading.Tasks;

namespace VTSPlugin;

///// Note: Do NOT reorder values - enum is both jump-table and bit-operations optimized!
public enum VTSSocketState
{
    Disconnected = 0b00,
    Connected = 0b01,
    Connecting = 0b10,
    Disconnecting = 0b11,
}

public delegate void VTSSocketStateEventHandler(VTSSocketState state);
public delegate void VTSJsonPacketEventHandler(PoolableSegment<byte> utf8Json);
public interface IVTSSocket
#if NOTIFY_CHANGES
// Note: Removed intentionally.
//  Consider adding property changed notifications only to objects, commonly exposed to UI frameworks instead.
//  Everything else can be exposed indirectly, via a View instead.
//: INotifyPropertyChanged
#endif
{
    /// <summary>
    /// Invoked when <see cref="State"/> changes.
    /// </summary>
    event VTSSocketStateEventHandler? OnStateChanged;
    /// <summary>
    /// Invoked whenever new packet was received.
    /// </summary>
    event VTSJsonPacketEventHandler? OnPacketReceived;
    /// <summary>
    /// Current state of the socket.
    /// </summary>
    VTSSocketState State { get; }
    /// <summary>
    /// Sends <paramref name="utf8Json"/> packet to a remote VTube Studio instance.
    /// </summary>
    void Send(ReadOnlySpan<byte> utf8Json);
    /// <summary>
    /// Connects to a provided <paramref name="endPoint"/>.
    /// </summary>
    UniTask Connect(IVTSEndPoint endPoint);
    /// <summary>
    /// Gracefully shuts down any active connection.
    /// </summary>
    void Disconnect();
}