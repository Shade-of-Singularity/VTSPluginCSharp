using Cysharp.Threading.Tasks;
using System.Buffers;
using System.Collections;
using System.Collections.Concurrent;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using VTSPlugin.Parsing;
using VTSPlugin.Pooling;
using VTSPlugin.Responses;

/// Notes:
/// 1. VTSPlugin will use INotifyPropertyChanged in WPF.
/// 2. Default implementation for each target environment should already be either concurrent or not.

namespace VTSPlugin;

//public sealed class EventMapHandlerEqualityComparer : EqualityComparer<EventMapHandler>
//{
//    /// <summary>
//    /// Static instance to be used everywhere.
//    /// </summary>
//    public static readonly EventMapHandlerEqualityComparer Instance = new();
//    /// <remarks>
//    /// .ctor is hidden so <see cref="TypeEqualityComparer"/> cannot be instantiated.
//    /// <see cref="Instance"/> should be used instead.
//    /// </remarks>
//    private EventMapHandlerEqualityComparer() { }

//    /// <inheritdoc/>
//    public override bool Equals(EventMapHandler? x, EventMapHandler? y) => x == y;

//    /// <inheritdoc/>
//    public override int GetHashCode([DisallowNull] EventMapHandler obj) => obj.Type.TypeHandle.Value.GetHashCode();
//}

//public sealed class EventMapHandler(Type type)
//{
//    public readonly Type Type = type;
//    public Delegate? Delegate;
//}

// TODO: Account for Unity and Godot removing the reference to the object.
//  However, account that those environments are also syncronous.
public sealed class ConcurrentEventMap
{
    readonly ConcurrentDictionary<Type, Entry> Map = [with(TypeEqualityComparer.Instance)];
    sealed class Entry
    {
        public Delegate? Delegate;
    }

    public void Add<T>(T handler) where T : Delegate
    {
        Map.AddOrUpdate(typeof(T),
            addValueFactory: (type, handler) => new() { Delegate = handler },
            updateValueFactory: (type, entry, handler) =>
            {
                entry.Delegate = Delegate.Combine(entry.Delegate, handler);
                return entry;
            },
            factoryArgument: handler);
    }

    public void Remove<T>(T handler) where T : Delegate
    {
        Map.AddOrUpdate(typeof(T),
            addValueFactory: (type, handler) => new() { Delegate = handler },
            updateValueFactory: (type, entry, handler) =>
            {
                entry.Delegate = Delegate.Remove(entry.Delegate, handler);
                return entry;
            },
            factoryArgument: handler);
    }

    public T? Get<T>() where T : Delegate
    {
        Map.TryGetValue(typeof(T), out var entry);
        return entry?.Delegate as T;
    }
}

public class Usage
{
    readonly ConcurrentEventMap Map = new();
    delegate void CommonEventHandler(object state);
    public void Examples()
    {
        Map.Add<CommonEventHandler>(HandleState);

        // Imagine those calls are under concurrency.
        Map.Get<CommonEventHandler>()?.Invoke("some state");
        Map.Remove<CommonEventHandler>(HandleState);
    }

    static void HandleState(object state) => Console.WriteLine($"State: {state}");
}

public static class EventMapExamples
{
    sealed class SimplePacket : VTSPacket;
    delegate void SimplePacketHandler(SimplePacket packet);
    public static void Simple()
    {
        OldEventMap map = new();

        map.Add<Action<bool>>(static (state) => { });
        map.Get<Action<bool>>()?.Invoke(true);
        map.RemoveAll<Action<bool>>();

        map.Add<Func<int, float>>(static (state) => state);
        map.Get<Func<int, float>>()?.Invoke(1412);
        map.RemoveAll<Func<int, float>>();

        map.Add<SimplePacketHandler>(static (packet) => { });
        map.Get<SimplePacketHandler>()?.Invoke(new());
        map.RemoveAll<SimplePacketHandler>();
    }
}

/// <summary>
/// Defines contract for <see cref="OldEventMap"/> and <see cref="ConcurrentEventMap"/>
/// </summary>
/// NOTE: Design doesn't support concurrenct invocations! This needs to be fixed.
public abstract class OldAbstractEventMap
{
    public abstract bool Add<T>(T handler) where T : Delegate;
    public abstract bool Remove<T>(T handler) where T : Delegate;
    public abstract bool RemoveAll<T>() where T : Delegate;
    public abstract bool TryGet<T>([NotNullWhen(true)] out T? handler) where T : Delegate;
    public abstract T? Get<T>() where T : Delegate;
    public abstract void Clear();
}

/// <summary>
/// Map, storing specific event handler delegates.
/// </summary>
/// <remarks>
/// Cannot (and should not) be used for iterating over all handlers.
/// </remarks>
//public sealed class ConcurrentEventMap : AbstractEventMap
//{
//    readonly HashSet<EventMapHandler> Map = [with(EventMapHandlerEqualityComparer.Instance)];
//    SpinLock Lock = new();
//}

/// <summary>
/// Syncronous event map, storing specific <see langword="event"/>s.
/// </summary>
/// <remarks>
/// Cannot (and should not) be used for iterating over all handlers - collection is strictly type-safe.
/// </remarks>
public sealed class OldEventMap : OldAbstractEventMap
{
    sealed class Entry
    {
        public Delegate? Delegate;
    }

    readonly Dictionary<Type, Entry> Map = [with(TypeEqualityComparer.Instance)];

    public override bool Add<T>(T handler)
    {
        if (Map.TryGetValue(typeof(T), out var cls))
        {
            var original = cls.Delegate;
            var combined = Delegate.Combine(original, handler);
            cls.Delegate = combined;
            return original != combined;
        }

        Map[typeof(T)] = new()
        {
            Delegate = handler
        };
        return true;
    }

    public override bool Remove<T>(T handler)
    {
        if (Map.TryGetValue(typeof(T), out var cls))
        {
            var original = cls.Delegate;
            var reduced = Delegate.Remove(original, handler);
            cls.Delegate = reduced;
            return original != reduced;
        }

        return false;
    }

    public override bool TryGet<T>([NotNullWhen(true)] out T? handler) where T : class
    {
        if (Map.TryGetValue(typeof(T), out var cls))
        {
            var result = cls.Delegate as T;
            handler = result;
            return result is not null;
        }

        handler = default;
        return false;
    }

    public override T? Get<T>() where T : class
    {
        if (Map.TryGetValue(typeof(T), out var cls))
        {
            return cls.Delegate as T;
        }

        return default;
    }

    public override bool RemoveAll<T>()
    {
        if (Map.TryGetValue(typeof(T), out var cls))
        {
            cls.Delegate = null;
            return true;
        }

        return false;
    }

    public override void Clear()
    {
        foreach (var pair in Map)
            pair.Value.Delegate = null;
    }
}

// P.S.: we will definitely need some tests to ensure that library is reliable.
public static class HandlerUsage
{
    /// TODO: Missing a way to identify delegate-only events.
    /// Note: This might be a fundamental limitation of delegates. TState version was provided to resolve this.
    /// Remark: However, at least a timecode of the request would be nice to have on the caller...? If it worth it.
    /// P.S.: Everything here needs additional benchmarking.
    /// TODO: Add timeouts to API. Infinite by default.
    public static async UniTaskVoid CollectiveRequests()
    {
        PoolableArray<int> array = [20, 32, 40];

        // Normal delegate-based request.
        APIRequest(static (data) =>
        {
            IVTSLogger.Default.LogInfo($"{data}");
            return true;
        }, static (id, message) => IVTSLogger.Default.LogError($"{id}: {message}"));

        // Stateful delegate-based request.
        APIRequest(state: 42, static (state, data) =>
        {
            IVTSLogger.Default.LogInfo($"{data} ({state})");
            return true;
        }, static (state, id, message) => IVTSLogger.Default.LogError($"{id}: {message}"));

        // Scoped to avoid local variable conflicts.
        {
            // Async-based request.
            // Note: We can add a way to turn regular data holder in a local struct.
            // This will allow us to unpack and immediately release the data holder.
            // However, this is a very unreliable optimization. Best case scenario will

            // Note: if you know what you are doing, you can omit the `using` block.
            // If it fails - it will only let GC to eventually collect non-disposed data instance.
            // Program itself will run safely, just sub-optimally for a while.
            using var result = await APIRequestAsync();
            if (result.IsSuccessful(out var data))
            {
                IVTSLogger.Default.LogInfo($"{data}");
            }
            else
            {
                IVTSLogger.Default.LogError($"{result.ErrorID}: {result.ErrorMessage}");
            }
        }

        // Stack-only delegate-based request.
        // Note: we might introduce API to turn use stack-only to fill-in class-based data holders.
        // This will allow storing request results long-term, for better or for worse, or move results around in async context.
        StackAPIRequest(static (ref reader) =>
        {
            TestStackData data = new(ref reader);
            IVTSLogger.Default.LogInfo($"{data.ToString()}");
        }, static (id, ref message) => IVTSLogger.Default.LogError($"{id}: {message.GetString()}"));

        // Stateful stack-only delegate-based request.
        StackAPIRequest(state: 24, static (state, ref reader) =>
        {
            TestStackData data = new(ref reader);
            IVTSLogger.Default.LogInfo($"{data.ToString()} ({state})");
        }, static (state, id, ref message) => IVTSLogger.Default.LogError($"{id}: {message.GetString()}"));

        // Requests with lists:
        InjectParameterDataRequest(true, "set", [new("FaceAngleX", 0, 12.31f), new("MyNewParamName", 0.8f, 0.7f)],
            static () => IVTSLogger.Default.LogInfo($"Success!"),
            static (errorID, errorMessage) => IVTSLogger.Default.LogError($"{errorID}: {errorMessage}"));

        InjectParameterDataRequest(33, true, "set", [new("FaceAngleX", 0, 12.31f), new("MyNewParamName", 0.8f, 0.7f)],
            static (state) => IVTSLogger.Default.LogInfo($"Success! ({state})"),
            static (state, errorID, errorMessage) => IVTSLogger.Default.LogError($"({state}) {errorID}: {errorMessage}"));

        // Scoped to avoid local variable conflicts.
        {
            var result = await InjectParameterDataRequestAsync(true, "set", [new("FaceAngleX", 0, 12.31f), new("MyNewParamName", 0.8f, 0.7f)]);
            if (result.IsSuccessful())
            {
                IVTSLogger.Default.LogInfo($"Success!");
            }
            else
            {
                IVTSLogger.Default.LogError($"{result.ErrorID}: {result.ErrorMessage}");
            }
        }

        StackInjectParameterDataRequest(true, "set", [new("FaceAngleX", 0, 12.31f), new("MyNewParamName", 0.8f, 0.7f)],
            static () => IVTSLogger.Default.LogInfo($"Success!"),
            static (errorID, ref errorMessageReader) => IVTSLogger.Default.LogError($"{errorID}: {errorMessageReader.GetString()}"));

        StackInjectParameterDataRequest(33, true, "set", [new("FaceAngleX", 0, 12.31f), new("MyNewParamName", 0.8f, 0.7f)],
            static (state) => IVTSLogger.Default.LogInfo($"Success! ({state})"),
            static (state, errorID, ref errorMessageReader) => IVTSLogger.Default.LogError($"({state}) {errorID}: {errorMessageReader.GetString()}"));

        // Stream writing.
        {
            FileStream? stream = null;
            Utf8JsonWriter? writer = null;
            try
            {
                stream = File.OpenWrite("F:/Tests/output.json");
                writer = new(stream, new JsonWriterOptions() { Indented = true });
                TestRequest request = TestRequest.Rent();
                JsonSerializer.Serialize(stream, request, VTSAPI.JsonOptions);
            }
            finally
            {
                writer?.Dispose();
                stream?.Dispose();
            }
        }
    }

    // Requests with lists:
    public static void InjectParameterDataRequest(bool faceFound, string mode, scoped ReadOnlySpan<InjectParameterRequestData.ParameterValue> parameterValues,
        VTSSuccessResultEventHandler? onSuccess = null, VTSErrorResultEventHandler? onError = null, TimeSpan timeout = default)
    {
        var data = VTSPool.Rent<InjectParameterRequestData>();
        data.FaceFound = faceFound;
        data.Mode = mode;
        data.ParameterValues.AddRange(parameterValues);

        var hander = VTSPool.Rent<VTSResponseHandler>();
        hander.OnSuccess = onSuccess;
        hander.OnError = onError;
        _ = timeout;
        // Send request somewhere here.
    }

    public static void InjectParameterDataRequest<TState>(TState? state,
        bool faceFound, string mode, scoped ReadOnlySpan<InjectParameterRequestData.ParameterValue> parameterValues,
        VTSStatefulSuccessResultEventHandler<TState>? onSuccess = null, VTSStatefulErrorResultEventHandler<TState>? onError = null, TimeSpan timeout = default)
    {
        var data = VTSPool.Rent<InjectParameterRequestData>();
        data.FaceFound = faceFound;
        data.Mode = mode;
        data.ParameterValues.AddRange(parameterValues);

        var hander = VTSPool.Rent<VTSResponseHandler<TState>>();
        hander.State = state;
        hander.OnSuccess = onSuccess;
        hander.OnError = onError;
        _ = timeout;
        // Send request somewhere here.
    }

    public static UniTask<Response> InjectParameterDataRequestAsync(
        bool faceFound, string mode, scoped ReadOnlySpan<InjectParameterRequestData.ParameterValue> parameterValues)
    {
        var data = VTSPool.Rent<InjectParameterRequestData>();
        data.FaceFound = faceFound;
        data.Mode = mode;
        data.ParameterValues.AddRange(parameterValues);

        var handler = VTSUniTaskAutoResetResponseHandler.Create();
        // Send request somewhere here.
        return handler.Task;
    }

    public static void StackInjectParameterDataRequest(
        bool faceFound, string mode, scoped ReadOnlySpan<InjectParameterRequestData.ParameterValue> parameterValues,
        VTSSuccessResultEventHandler? onSuccess = null, VTSErrorResultEventHandler? onError = null,
        TimeSpan timeout = default)
    {
        var data = VTSPool.Rent<InjectParameterRequestData>();
        data.FaceFound = faceFound;
        data.Mode = mode;
        data.ParameterValues.AddRange(parameterValues);

        var hander = VTSPool.Rent<VTSStackResponseHandler>();
        hander.OnSuccess = onSuccess;
        hander.OnError = onError;
        _ = timeout;
        // Send request somewhere here.
    }

    public static void StackInjectParameterDataRequest<TState>(TState? state,
        bool faceFound, string mode, scoped ReadOnlySpan<InjectParameterRequestData.ParameterValue> parameterValues,
        VTSStatefulSuccessResultEventHandler<TState>? onSuccess = null, VTSStatefulErrorResultEventHandler<TState>? onError = null,
        TimeSpan timeout = default)
    {
        var data = InjectParameterRequestData.Rent();
        data.FaceFound = faceFound;
        data.Mode = mode;
        data.ParameterValues.AddRange(parameterValues);

        var hander = VTSPool.Rent<VTSStatefulStackResultHandler<TState>>();
        hander.OnSuccess = onSuccess;
        hander.OnError = onError;
        hander.State = state;
        _ = timeout;
        // Send request somewhere here.
    }

    [VTSJsonConstructibleWith(nameof(JsonConstruct))]
    public sealed class InjectParameterRequestData : VTSPacketData
    {
        [JsonPropertyName("faceFound")] public bool FaceFound { get; set; }
        [JsonPropertyName("mode")] public string? Mode { get; set; }
        [JsonPropertyName("parameterValues")] public List<ParameterValue> ParameterValues { get; set; } = [];

        public override void Reset()
        {
            base.Reset();
            FaceFound = default;
            Mode = default;
            ParameterValues.ClearTrim(32);
        }

        public readonly struct ParameterValue(string id, float weight = default, float value = default)
        {
            public readonly string id = id;
            public readonly float weight = weight;
            public readonly float value = value;
        }

        /// <seealso cref="VTSJsonConstructibleWithAttribute"/>
        static object JsonConstruct() => Rent();

        /// <summary>
        /// Rents new packet instance from <see cref="VTSPool.Global"/>.
        /// </summary>
        /// <inheritdoc cref="Rent(VTSPool)"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static InjectParameterRequestData Rent() => Rent(VTSPool.Global);

        /// <summary>
        /// Rents new packet instance from <see cref="VTSPool.Global"/>.
        /// </summary>
        /// <remarks>
        /// Rented members require extra care.
        /// See <see cref="VTSRequestManagerExtensions"/> for implementation examples.
        /// </remarks>
        public static InjectParameterRequestData Rent(VTSPool pool) => pool.Rent<InjectParameterRequestData>();
    }

    // 5 basically overloads per request...
    // This is insane.
    // I really hope I can find a way to automate this with Source Generators.
    public static void APIRequest(
        VTSSuccessResultEventHandler<VTSAPIStateResponse>? onSuccess = null,
        VTSErrorResultEventHandler? onError = null,
        TimeSpan timeout = default)
    {
        var handler = VTSPool.Rent<VTSResponseHandler<VTSAPIStateResponse>>();
        handler.OnSuccess = onSuccess;
        handler.OnError = onError;
        _ = timeout;
        // Send request somewhere here.
    }

    public static void APIRequest<TState>(TState? state,
        VTSStatefulSuccessResultEventHandler<TState, VTSAPIStateResponse>? onSuccess = null,
        VTSStatefulErrorResultEventHandler<TState>? onError = null,
        TimeSpan timeout = default)
    {
        var handler = VTSPool.Rent<VTSResultHandler<TState, VTSAPIStateResponse>>();
        handler.State = state;
        handler.OnSuccess = onSuccess;
        handler.OnError = onError;
        _ = timeout;
        // Send request somewhere here.
    }

    public static UniTask<Response<VTSAPIStateResponse>> APIRequestAsync(TimeSpan timeout = default)
    {
        var hander = VTSUniTaskAutoResetResultHandler<VTSAPIStateResponse>.Create();
        _ = timeout;
        // Send request somewhere here.
        return hander.Task;
    }

    public static void StackAPIRequest(
        VTSSuccessResultSpanEventHandler? onSuccess = null,
        VTSErrorResultEventHandler? onError = null,
        TimeSpan timeout = default)
    {
        var handler = VTSPool.Rent<VTSStackResponseHandler>();
        handler.OnSuccess = onSuccess;
        handler.OnError = onError;
        _ = timeout;
        // Send request somewhere here.
    }

    public static void StackAPIRequest<TState>(TState? state,
        VTSStatefulSuccessResultStackEventHandler<TState>? onSuccess = null,
        VTSStatefulErrorResultEventHandler<TState>? onError = null,
        TimeSpan timeout = default)
    {
        var handler = VTSPool.Rent<VTSStatefulStackResultHandler<TState>>();
        handler.State = state;
        handler.OnSuccess = onSuccess;
        handler.OnError = onError;
        _ = timeout;
        // Send request somewhere here.
    }

    public static void DelegateRequests()
    {
        {
            var handler = VTSPool.Rent<VTSResponseHandler>();
            handler.OnSuccess = static () => IVTSLogger.Default.LogInfo($"Success!");
            handler.OnError = static (id, message) => IVTSLogger.Default.LogError($"{id}: {message}");
            VTSPool.Return(handler);
        }
        {
            var handler = VTSPool.Rent<VTSResponseHandler<TestRequestData>>();
            handler.OnSuccess = static (data) =>
            {
                IVTSLogger.Default.LogInfo($"Success! {data}");
                return true;
            };
            handler.OnError = static (id, message) => IVTSLogger.Default.LogError($"{id}: {message}");
            VTSPool.Return(handler);
        }
        {
            var handler = VTSPool.Rent<VTSResponseHandler<int>>();
            handler.State = 42;
            handler.OnSuccess = static (state) => IVTSLogger.Default.LogInfo($"Success ({state})!");
            handler.OnError = static (state, id, message) => IVTSLogger.Default.LogInfo($"({state}) {id}: {message}");
            VTSPool.Return(handler);
        }
        {
            var handler = VTSPool.Rent<VTSResultHandler<int, TestRequestData>>();
            handler.State = 42;
            handler.OnSuccess = static (state, data) =>
            {
                IVTSLogger.Default.LogInfo($"Success ({state})! {data}");
                return true;
            };
            handler.OnError = static (state, id, message) => IVTSLogger.Default.LogInfo($"({state}) {id}: {message}");
            VTSPool.Return(handler);
        }
    }

    public static async UniTaskVoid UniTaskRequests()
    {
        {
            var handler = VTSUniTaskAutoResetResponseHandler.Create();
            var result = await handler.Task;
            if (result.IsSuccessful())
            {
                IVTSLogger.Default.LogInfo($"Success!");
            }
            else
            {
                IVTSLogger.Default.LogError($"{result.ErrorID}: {result.ErrorMessage}");
            }
        }
        {
            var handler = VTSUniTaskAutoResetResultHandler<TestRequestData>.Create();
            var result = await handler.Task;
            if (result.IsSuccessful(out var data))
            {
                IVTSLogger.Default.LogInfo($"Success! {data}");
            }
            else
            {
                IVTSLogger.Default.LogError($"{result.ErrorID}: {result.ErrorMessage}");
            }
            result.Dispose();
        }
    }

    public static void StackOnlyRequests()
    {
        {
            var handler = VTSPool.Rent<VTSStackResponseHandler>();
            handler.OnSuccess = static () => IVTSLogger.Default.LogInfo($"Success!");
            handler.OnError = static (id, message) => IVTSLogger.Default.LogError($"{id}: {message.ToString()}");
            VTSPool.Return(handler);
        }
        {
            var handler = VTSPool.Rent<VTSStackResponseHandler>();
            handler.OnSuccess = static (utf8json) =>
            {
                TestStackData data = new(ref reader);
                IVTSLogger.Default.LogInfo($"Success! {data.ToString()}");
            };
            handler.OnError = static (id, ref message) => IVTSLogger.Default.LogError($"{id}: {message.GetString()}");
            VTSPool.Return(handler);
        }
        {
            var handler = VTSPool.Rent<VTSStatefulStackResultHandler<int>>();
            handler.State = 42;
            handler.OnSuccess = static (state) => IVTSLogger.Default.LogInfo($"Success ({state})!");
            handler.OnError = static (state, id, ref message) => IVTSLogger.Default.LogError($"({state}) {id}: {message.GetString()}");
            VTSPool.Return(handler);
        }
        {
            var handler = VTSPool.Rent<VTSStatefulStackResultHandler<int>>();
            handler.State = 42;
            handler.OnSuccess = static (state, ref reader) =>
            {
                TestStackData data = new(ref reader);
                IVTSLogger.Default.LogInfo($"Success ({state})! {data.ToString()}");
            };
            handler.OnError = static (state, id, ref message) => IVTSLogger.Default.LogError($"({state}) {id}: {message.GetString()}");
            VTSPool.Return(handler);
        }
    }
}

public interface IVTSRequestProcessor : IVTSPacketSender, IVTSPacketReceiver
{
    /// <summary>
    /// Socket to communicate over.
    /// </summary>
    IVTSSocket? Socket { get; set; }
    /// <summary>
    /// Serialized providing implementation for serializing <see cref="VTSPacket"/>s.
    /// </summary>
    IOldVTSPacketSerializer Serializer { get; set; }
}

/// Note: Do NOT reorder values - enum is both jump-table and bit-operations optimized!
public enum VTSSocketState
{
    Disconnected = 0b00,
    Connected = 0b01,
    Connecting = 0b10,
    Disconnecting = 0b11,
}

public delegate void VTSSocketStateEventHandler(VTSSocketState state);
public delegate void VTSJsonPacketEventHandler(PoolableMemory<byte> utf8json);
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
    /// Sends <paramref name="utf8json"/> packet to a remote VTube Studio instance.
    /// </summary>
    void Send(ReadOnlySpan<byte> utf8json);
    /// <summary>
    /// Connects to a provided <paramref name="endPoint"/>.
    /// </summary>
    UniTask Connect(IVTSEndPoint endPoint);
    /// <summary>
    /// Gracefully shuts down any active connection.
    /// </summary>
    void Disconnect();
}

//public delegate void VTSSerializedPacketEventHandler(ReadOnlySpan<byte> utf8json);
public delegate void VTSSerializedPacketEventHandler<TState>(TState stage, ReadOnlySpan<byte> utf8json);
public interface IVTSPacketSerializer
{
    public static IVTSPacketSerializer Default => throw new NotImplementedException();

    void Serialize<TState, TPacket>(TState state, TPacket packet, VTSSerializedPacketEventHandler<TState> handler) where TPacket : VTSPacket;
    TPacket Deserialize<TState, TPacket>(TState state, ReadOnlySpan<byte> utf8json) where TPacket : VTSPacket;
}

/// <summary>
/// Sends and processes requests.
/// </summary>
/// <remarks>
/// Needs call dispatching when accessing from multiple threads!
/// Consider using <see cref="ConcurrentVTSRequestProcessor"/> if it's an issue.
/// </remarks>
public sealed class VTSRequestProcessor : IVTSRequestProcessor
{
    public IOldVTSPacketSerializer Serializer { get; set; } = IOldVTSPacketSerializer.Default;
    public IVTSSocket? Socket
    {
        get;
        set
        {
            if (field != value)
            {
                field?.OnStateChanged -= HandleSocketStateChange;
                field = value;
                value?.OnStateChanged += HandleSocketStateChange;
            }
        }
    }

    readonly Dictionary<long, IVTSResponseHandler> Handlers = [];
    long NextRequestID;

    private void HandleSocketStateChange(VTSSocketState state)
    {
        if (state == VTSSocketState.Disconnected)
        {
            // NextRequestID is left untouched in case some old packets arrive after a reconnect.
            Handlers.Clear();
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Handle(VTSPoolableArray<byte> utf8json) => Handle(utf8json.Span);
    public void Receive(ReadOnlySpan<byte> utf8json)
    {
        // Process.
    }

    // TODO: Use timeout. Potentially with IVTSTickManager
    public ErrorID Send<TPacket>(TPacket packet, IVTSResponseHandler handler, TimeSpan timeout) where TPacket : VTSPacket
    {
        IVTSSocket? socket = Socket;
        if (socket is null || socket.State == VTSSocketState.Disconnected)
        {
            return ErrorID.Disconnected;
        }

        int attempts = 0;
        long requestID;
        const int MaxAttempts = 10_000_000;
        while (true)
        {
            if (attempts++ > MaxAttempts)
                throw new VTSException($"Too many requests! Cannot find a free RequestID within ({MaxAttempts}) of attempts.");

            requestID = Interlocked.Increment(ref NextRequestID);
            if (Handlers.TryAdd(requestID, handler))
                break;
        }

        // TODO: Inject serializer at the request creation time.
        packet.RequestID = Base64.Long(requestID);

        // TODO: Use poolable ArrayBufferWriters instead.
        ArrayBufferWriter<byte> buffer = new(256);
        Utf8JsonWriter writer = new(buffer, VTSAPI.JsonWriterOptions);
        JsonSerializer.Serialize(writer, packet, VTSAPI.JsonOptions);
        socket.Send(utf8json: buffer.WrittenSpan);
        return ErrorID.None;
    }
}

public static class ProcessorUsage
{
    public static void Main()
    {
        VTSRequestProcessor processor = new();
        var packet = TestRequest.Rent();
        var handler = VTSUniTaskAutoResetResponseHandler.Create();
        ErrorID id = processor.Send(packet, handler, Timeout.InfiniteTimeSpan);
        if (id == ErrorID.None)
            ;

        UniTask.Run()

        VTSPool.Return(packet);
    }
}

public sealed class ConcurrentVTSRequestProcessor : IVTSRequestProcessor
{
    sealed class StateHolder() : Pooling.IVTSPoolable
    {
        public ConcurrentVTSRequestProcessor? Processor;
        public VTSPoolableArray<byte> UTF8Json;
        public void Reset()
        {
            UTF8Json.Dispose();
            UTF8Json = default;
            Processor = default;
        }
    }

    public IOldVTSPacketSerializer Serializer { get; set; } = IOldVTSPacketSerializer.Default;
    public IVTSSocket? Socket
    {
        get;
        set
        {
            if (field != value)
            {
                throw new NotImplementedException();
            }
        }
    }

    long NextRequestID;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Receive(ReadOnlySpan<byte> utf8json) => Handle(VTSPoolableArray.From(utf8json));
    public void Handle(VTSPoolableArray<byte> utf8json)
    {
        var state = VTSPool.Rent<StateHolder>();
        state.Processor = this;
        state.UTF8Json = utf8json;
        UniTask.Run(static (s) =>
        {
            StateHolder state = (StateHolder)s;
            var processor = state.Processor!;

            VTSStackResponseHeader header = new(state.UTF8Json.Span);
            if (processor.TryGetRequestHandler(Base64.ToULong(header.RequestID), out var handler))
            {
                if (header.MessageType.SequenceEqual(VTSAPI.MessageTypes.APIErrorBytes))
                {
                    // It's an API error.
                    VTSStackErrorData error = new(header.Data);
                    handler.SetError(error.ErrorID, error.Message ?? string.Empty);
                }
                else
                {
                    // It's a regular packet.
                    handler.SetSuccess(header.Data);
                }
            }
            else if (header.MessageType.EndsWith(VTSAPI.MessageTypes.EventSuffixBytes))
            {
                // It's an event.
                VTSStackResponseHandler
            }

            VTSPool.Return(state); // Also releases byte buffer back to pool.
        }, state);
    }

    bool TryGetRequestHandler(ulong requestID, [NotNullWhen(true)] out IVTSResponseHandler handler)
    {
        // TODO: Implement.
        handler = default!;
        return true;
    }

    public ErrorID Send(VTSPacket packet, IVTSResponseHandler handler, TimeSpan timeout)
    {
        Interlocked.Increment(ref NextRequestID);
        throw new NotImplementedException();
    }
}

public static class EventHandlingExamples
{
    static IVTSPacketSender Sender = default!;
    public static void Main()
    {

    }

    // Note: We expect that most of the time, no temporary or stack-only arrays will be used to pass-by the strings.
    public void SubscribeToItemEvent(bool subscribe, ReadOnlySpan<string> itemInstanceIDs, ReadOnlySpan<string> itemFileNames)
    {
        var config = VTSPool.Rent<TestVTSECItemEvent>();
        config.EventName = "ItemEvent";
        config.Config.ItemInstanceIDs.AddRange(itemInstanceIDs);
        config.Config.ItemFileNames.AddRange(itemFileNames);
    }
}

public sealed class TestVTSECItemEvent : Pooling.IVTSPoolable
{
    [JsonPropertyName("eventName")] public string EventName { get; set; } = "ItemEvent";
    [JsonPropertyName("config")] public Configuration Config { get; set; } = new();

    public void Reset()
    {
        EventName = string.Empty;
        Config.ItemInstanceIDs.ClearTrim(64);
        Config.ItemFileNames.ClearTrim(64);
    }

    public readonly struct Configuration()
    {
        [JsonPropertyName("itemInstanceIDs")] public List<string> ItemInstanceIDs { get; } = [];
        [JsonPropertyName("itemFileNames")] public List<string> ItemFileNames { get; } = [];
    }
}

public interface IVTSPacketSender
{
    /// <summary>
    /// Sends a <paramref name="data"/> to the remote end-point.
    /// </summary>
    /// <remarks>
    /// Overwrites <see cref="VTSPacket.RequestID"/> with its own internal ID.
    /// </remarks>
    public abstract ErrorID Send<TData>(TData data, IVTSResponseHandler handler, TimeSpan timeout) where TData : VTSPacketData;
}

public interface IVTSPacketReceiver
{
    /// <summary>
    /// Receives UTF8 JSON packet as a span of raw bytes.
    /// </summary>
    /// <remarks>
    /// Concurrent/multi-threaded handlers might copy contents to a poolable array.
    /// Consider using <see cref="Handle(VTSPoolableArray)"/> instead if you use poolable arrays.
    /// </remarks>
    public abstract void Receive(ReadOnlySpan<byte> utf8json);
}

public static class VTSPacketHandlerExtensions
{
    /// <summary>
    /// Receives UTF8 JSON packet as a poolable packet.
    /// </summary>
    /// <remarks>
    /// Concurrent/multi-threaded handlers will copy this struct and process it in a background.
    /// For this reason, make sure <paramref name="utf8json"/> doesn't contain any buffers which might mutate overtime.
    /// </remarks>
    public static void Receive(IVTSPacketReceiver receiver, ReadOnlyPoolableMemory<byte> utf8json)
    {
        try { receiver.Receive(utf8json.Memory.Span); }
        finally { utf8json.Dispose(); }
    }
}

// TODO: Use also in discovery system.
public readonly ref struct VTSStackResponseHeader
{
    public ReadOnlySpan<byte> APIName { get; }
    public ReadOnlySpan<byte> APIVersion { get; }
    public ReadOnlySpan<byte> Timestamp { get; }
    public ReadOnlySpan<byte> RequestID { get; }
    public ReadOnlySpan<byte> MessageType { get; }
    public ReadOnlySpan<byte> Data { get; }

    public VTSStackResponseHeader(
        ReadOnlySpan<byte> apiName, ReadOnlySpan<byte> apiVersion, ReadOnlySpan<byte> timestamp,
        ReadOnlySpan<byte> requestID, ReadOnlySpan<byte> messageType, ReadOnlySpan<byte> data)
    {
        APIName = apiName;
        APIVersion = apiVersion;
        Timestamp = timestamp;
        RequestID = requestID;
        MessageType = messageType;
        Data = data;
    }

    public VTSStackResponseHeader(ReadOnlySpan<byte> span)
    {
        if (span.IsEmpty) return;

        Utf8JsonReader reader = new(span, VTSAPI.JsonReaderOptions);
        while (reader.Read())
        {
            if (reader.TokenType == JsonTokenType.PropertyName)
            {
                var name = reader.ValueSpan;
                if (name.SequenceEqual(VTSAPI.JsonPropertyNames.APINameBytes))
                {
                    reader.Read();
                    APIName = reader.ValueSpan;
                }
                else if (name.SequenceEqual(VTSAPI.JsonPropertyNames.APIVersionBytes))
                {
                    reader.Read();
                    APIVersion = reader.ValueSpan;
                }
                else if (name.SequenceEqual(VTSAPI.JsonPropertyNames.TimestampBytes))
                {
                    reader.Read();
                    Timestamp = reader.ValueSpan;
                }
                else if (name.SequenceEqual(VTSAPI.JsonPropertyNames.RequestIDBytes))
                {
                    reader.Read();
                    RequestID = reader.ValueSpan;
                }
                else if (name.SequenceEqual(VTSAPI.JsonPropertyNames.MessageTypeBytes))
                {
                    reader.Read();
                    MessageType = reader.ValueSpan;
                }
                else if (name.SequenceEqual(VTSAPI.JsonPropertyNames.DataBytes))
                {
                    reader.Read();
                    Data = reader.ValueSpan;
                }
            }
        }
    }
}

/// Notes:
/// 1. Serialization/Deserialization is assumed to be happening in a background thread, always.
/// 2. Deserialized data can be preserved. Otherwise automatically disposed after the callback call.
///    - This can be implemented via stack-only structs and poolable lists.
public static class HeaderSerializationExamples
{
    static readonly byte[] TestMessageTypeBytes = VTSAPI.Encoding.GetBytes("MyMessageType");
    static readonly byte[] TestATypeBytes = VTSAPI.Encoding.GetBytes("TestA");
    static readonly byte[] TestBTypeBytes = VTSAPI.Encoding.GetBytes("TestB");
    static readonly byte[] TestCTypeBytes = VTSAPI.Encoding.GetBytes("TestC");

    [VTSJsonConstructibleWith(nameof(JsonConstruct))]
    sealed class TestData : Pooling.IVTSPoolable
    {
        public void Reset() { }
        static object JsonConstruct() => Rent();
        public static TestData Rent() => VTSPool.Rent<TestData>();
    }

    sealed class Sender : ISender
    {
        public void Send<T>(T packet) where T : Pooling.IVTSPoolable
        {

        }
    }

    interface ISender
    {
        void Send<T>(T packet) where T : Pooling.IVTSPoolable;
    }


    public static void Main()
    {

    }

    sealed class VTSItemRequestData() : Pooling.IVTSPoolable
    {
        [JsonPropertyName("fullInfo")] public bool Verbose { get; set; }
        [JsonPropertyName("itemIDs")] public List<string> ItemIDs { get; set; } = [];
        public void Reset()
        {
            Verbose = default;
            ItemIDs.ClearTrim(64);
        }
    }

    sealed class VTSItemResponseData() : VTSPacketData, Pooling.IVTSPoolable
    {
        public struct ItemInfo
        {
            [JsonPropertyName("name")] public string Name { get; set; }
            [JsonPropertyName("positionX")] public float PositionX { get; set; }
            [JsonPropertyName("positionY")] public float PositionY { get; set; }
            [JsonPropertyName("details")] public bool Details { get; set; }
        }

        [JsonPropertyName("verbose")] public bool Verbose { get; set; }
        [JsonPropertyName("items")] public List<ItemInfo> Items { get; set; } = [];

        public override void Reset()
        {
            Verbose = default;
            Items.ClearTrim(64);
        }
    }

    static UniTask<Response<VTSItemResponseData>> ItemRequest(ReadOnlySpan<string> itemIDs)
    {
        var data = VTSPool.Rent<VTSItemRequestData>();
        data.Verbose = true;
        data.ItemIDs.AddRange(itemIDs);

        var handler = VTSUniTaskAutoResetResultHandler<VTSItemResponseData>.Create();
        SendRequest(data, TestMessageTypeBytes, handler, Timeout.InfiniteTimeSpan, preserve: false);
        return handler.Task;
    }

    /// <remarks>
    /// If you want to reuse <paramref name="data"/> in other requests - use <paramref name="preserve"/>.
    /// </remarks>
    /// <param name="preserve">Preseriving will prevent <paramref name="data"/> from being returned to <see cref="VTSPool.Global"/>.</param>
    static void SendRequest<TData>(
        TData data, ReadOnlyMemory<byte> messageType,
        IVTSResponseHandler handler, TimeSpan timeout, bool preserve = false) where TData : Pooling.IVTSPoolable
    {
        var state = VTSPool.Rent<SerializationState<TData>>();
        state.RequestID = RegisterRequest(handler, timeout);
        state.MessageTypeUTF8 = messageType;
        state.PreserveData = preserve;
        state.Data = data;

        // Note: Maybe introduce scheduler in v2.0 or v3.0?
        UniTask.Run(static state => ((PacketState)state).SerializeAndSend(), state);
    }

    static ulong RegisterRequest(IVTSResponseHandler handler, TimeSpan timeout) => (ulong)new Random().Next();
    abstract class PacketState
    {
        public ulong RequestID { get; set; }
        public ReadOnlyMemory<byte> MessageTypeUTF8 { get; set; }
        public bool PreserveData { get; set; }
        public abstract void SerializeAndSend();
    }
    sealed class SerializationState<TData>() : PacketState, Pooling.IVTSPoolable where TData : Pooling.IVTSPoolable
    {
        public TData? Data { get; set; }
        public void Reset()
        {
            RequestID = default;
            MessageTypeUTF8 = default;
            if (Data is not null && !PreserveData)
                VTSPool.Return(Data);
            Data = default;
            PreserveData = default;
        }
        public override void SerializeAndSend()
        {
            ArrayBufferWriter<byte> buffer = new(256);
            Utf8JsonWriter writer = new(buffer, VTSAPI.JsonWriterOptions);

            // Encodes only as requests.
            // You are never expected to be able to forge your own responses.
            // For Unit testing, you can create your own abstract as a regular class - performance is not a consideration with Unit tests.
            writer.WriteStartObject();

            // Encode the header first.
            writer.WriteString(VTSAPI.JsonPropertyNames.APINameBytes, VTSAPI.DefaultAPINameBytes);
            writer.WriteString(VTSAPI.JsonPropertyNames.APIVersionBytes, VTSAPI.DefaultAPIVersionBytes);
            Span<char> span = stackalloc char[Base64.MaxSpanLength];
            Base64.ULong(RequestID, span, out int writtenLength);
            writer.WriteString(VTSAPI.JsonPropertyNames.RequestIDBytes, span[..writtenLength]);
            writer.WriteString(VTSAPI.JsonPropertyNames.MessageTypeBytes, MessageTypeUTF8.Span);

            writer.Flush();
            if (Data is not null)
            {
                writer.WritePropertyName(VTSAPI.JsonPropertyNames.DataBytes);
                JsonSerializer.Serialize(writer, Data, VTSAPI.JsonOptions);
            }

            writer.WriteEndObject();
            writer.Flush();

            Consume(buffer.WrittenSpan);
            VTSPool.Return(this);
        }
    }
    static void Consume(ReadOnlySpan<byte> utf8json)
    {
        IVTSSocket socket = null!;
        socket.Send(utf8json);
    }
}