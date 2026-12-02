using Cysharp.Threading.Tasks;
using System.Buffers;
using System.Collections;
using System.Collections.Concurrent;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks.Sources;
using VTSPlugin.Packing;
using VTSPlugin.Pooling;
using VTSPlugin.Requests;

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

[VTSPrecomputable]
[VTSJsonConstructibleWith(nameof(JsonConstruct))]
public sealed class TestRequest() : VTSRequest<TestRequestData>
{
    /// <seealso cref="VTSJsonConstructibleWithAttribute"/>
    static object JsonConstruct() => Rent();

    /// <summary>
    /// Rents new packet instance from <see cref="VTSPool.Global"/>.
    /// </summary>
    /// <inheritdoc cref="Rent(VTSPool)"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static TestRequest Rent() => Rent(VTSPool.Global); // TODO: Add a way to overwrite the pool (?).

    /// <summary>
    /// Rents new packet instance from <see cref="VTSPool.Global"/>.
    /// </summary>
    /// <remarks>
    /// Rented members require extra care.
    /// See <see cref="VTSRequestManagerExtensions"/> for implementation examples.
    /// </remarks>
    public static TestRequest Rent(VTSPool pool) => pool.Rent<TestRequest>(static () => new() { Data = new() });
}

[VTSPrecomputable]
[VTSJsonConstructibleWith(nameof(JsonConstruct))]
public sealed class TestRequestData() : VTSRequestData
{
    /// <seealso cref="VTSJsonConstructibleWithAttribute"/>
    static object JsonConstruct() => Rent();

    /// <summary>
    /// Rents new packet instance from <see cref="VTSPool.Global"/>.
    /// </summary>
    /// <inheritdoc cref="Rent(VTSPool)"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static TestRequestData Rent() => Rent(VTSPool.Global);

    /// <summary>
    /// Rents new packet instance from <see cref="VTSPool.Global"/>.
    /// </summary>
    /// <remarks>
    /// Rented members require extra care.
    /// See <see cref="VTSRequestManagerExtensions"/> for implementation examples.
    /// </remarks>
    public static TestRequestData Rent(VTSPool pool) => pool.Rent<TestRequestData>();
}

[StackOnlyJsonType]
public readonly ref partial struct TestStackData : IEquatable<TestStackData>
{
    readonly byte raw;
    public override string ToString() => nameof(TestStackData);
    public override int GetHashCode() => 0;
    public override bool Equals([NotNullWhen(true)] object? obj) => false;
    public bool Equals(TestStackData other) => raw == other.raw;
    public static bool operator ==(TestStackData a, TestStackData b) => a.raw == b.raw;
    public static bool operator !=(TestStackData a, TestStackData b) => a.raw != b.raw;
}

// Support targets:
// 1. Arrays.
// 2. Lists.
// 3. Enumerators in general.
// 4. Spans and ReadOnlySpans.
// 5. General workflow for any other abstract.
[CollectionBuilder(typeof(PooledArrayBuilder), nameof(PooledArrayBuilder.Create))]
public readonly struct PoolableArray<T> : IEnumerable<T>, IDisposable
{
    static readonly bool ClearArrayOnReturn = !typeof(T).IsValueType;
    public Span<T> Span => array.AsSpan(0, count);
    public int Count => count;
    public T this[int index]
    {
        get
        {
            if (index >= count)
                throw new IndexOutOfRangeException();

            return array[index];
        }
    }

    private readonly int count;
    private readonly T[] array;
    public PoolableArray(T[] array, int count)
    {
        this.array = array;
        this.count = count;
    }
    public PoolableArray(ReadOnlySpan<T> span)
    {
        count = span.Length;
        array = ArrayPool<T>.Shared.Rent(span.Length);
        span.CopyTo(array.AsSpan(0, span.Length));
    }

    public readonly void Dispose() => ArrayPool<T>.Shared.Return(array, ClearArrayOnReturn);
    public ArrayEnumerator<T> GetEnumerator() => new(array, count);
    IEnumerator IEnumerable.GetEnumerator() => ((IEnumerable<T>)this).GetEnumerator();
    IEnumerator<T> IEnumerable<T>.GetEnumerator()
    {
        for (int i = 0; i < count; i++)
            yield return array[i];
    }
}

/// <summary>
/// Simple <see cref="IEnumerator{T}"/> implementation without bounds checks!
/// </summary>
/// <remarks>
/// Introduced to conquer C# bug, where <see cref="PooledArrayBuilder"/> will estimate
/// collection type from <see cref="PoolableArray{T}.GetEnumerator"/>'s generic parameter,
/// ignoring implicit <see cref="IEnumerable{T}.GetEnumerator"/> declarations,
/// and instead of using <see cref="PoolableArray{T}"/>'s generic parameter directly.
/// <para>
/// Related error:
/// <see href="https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/compiler-messages/array-declaration-errors#invalid-collection-builder">
/// CS9188
/// </see>
/// </para>
/// </remarks>
/// <typeparam name="T">Type of the <paramref name="array"/>.</typeparam>
/// <param name="array">Array to iterate over.</param>
/// <param name="count">Amount of items it iterate over. No bounds checks!</param>
/// <param name="index">Starting index. Positioned before first element until <see cref="MoveNext"/> is called. No bounds checks!</param>
public struct ArrayEnumerator<T>(T[] array, int count, int index = -1) : IEnumerator<T>
{
    readonly T[] array = array;
    readonly int count = count;
    int index = index;
    public readonly T Current => array[index];
    readonly object? IEnumerator.Current => Current;
    public readonly void Dispose() { }
    public bool MoveNext() => ++index < count;
    public void Reset() => index = -1;
}

public static class PooledArrayBuilder
{
    public static PoolableArray<T> Create<T>(ReadOnlySpan<T> values) => new(values);
}

internal static class ListExtensions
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
            capacity = checked(capacity * 2);

        // Appends to the list.
        list.Capacity = capacity;
        foreach (var item in span)
            list.Add(item);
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
        var data = VTSPool.Global.Rent<InjectParameterRequestData>();
        data.FaceFound = faceFound;
        data.Mode = mode;
        data.ParameterValues.AddRange(parameterValues);

        var hander = VTSPool.Global.Rent<VTSResultHandler>();
        hander.OnSuccess = onSuccess;
        hander.OnError = onError;
        _ = timeout;
        // Send request somewhere here.
    }

    public static void InjectParameterDataRequest<TState>(TState? state,
        bool faceFound, string mode, scoped ReadOnlySpan<InjectParameterRequestData.ParameterValue> parameterValues,
        VTSStatefulSuccessResultEventHandler<TState>? onSuccess = null, VTSStatefulErrorResultEventHandler<TState>? onError = null, TimeSpan timeout = default)
    {
        var data = VTSPool.Global.Rent<InjectParameterRequestData>();
        data.FaceFound = faceFound;
        data.Mode = mode;
        data.ParameterValues.AddRange(parameterValues);

        var hander = VTSPool.Global.Rent<VTSStatefulResultHandler<TState>>();
        hander.State = state;
        hander.OnSuccess = onSuccess;
        hander.OnError = onError;
        _ = timeout;
        // Send request somewhere here.
    }

    public static UniTask<NewResult> InjectParameterDataRequestAsync(
        bool faceFound, string mode, scoped ReadOnlySpan<InjectParameterRequestData.ParameterValue> parameterValues)
    {
        var data = VTSPool.Global.Rent<InjectParameterRequestData>();
        data.FaceFound = faceFound;
        data.Mode = mode;
        data.ParameterValues.AddRange(parameterValues);

        var handler = VTSUniTaskAutoResetResultHandler.Create();
        // Send request somewhere here.
        return handler.Task;
    }

    public static void StackInjectParameterDataRequest(
        bool faceFound, string mode, scoped ReadOnlySpan<InjectParameterRequestData.ParameterValue> parameterValues,
        VTSSuccessResultEventHandler? onSuccess = null, VTSErrorResultEventHandler? onError = null,
        TimeSpan timeout = default)
    {
        var data = VTSPool.Global.Rent<InjectParameterRequestData>();
        data.FaceFound = faceFound;
        data.Mode = mode;
        data.ParameterValues.AddRange(parameterValues);

        var hander = VTSPool.Global.Rent<VTSStackResultHandler>();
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

        var hander = VTSPool.Global.Rent<VTSStatefulStackResultHandler<TState>>();
        hander.OnSuccess = onSuccess;
        hander.OnError = onError;
        hander.State = state;
        _ = timeout;
        // Send request somewhere here.
    }

    [VTSJsonConstructibleWith(nameof(JsonConstruct))]
    public sealed class InjectParameterRequestData : VTSResponseData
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
        VTSSuccessResultEventHandler<VTSAPIStateResponseData>? onSuccess = null,
        VTSErrorResultEventHandler? onError = null,
        TimeSpan timeout = default)
    {
        var handler = VTSPool.Global.Rent<VTSResultHandler<VTSAPIStateResponseData>>();
        handler.OnSuccess = onSuccess;
        handler.OnError = onError;
        _ = timeout;
        // Send request somewhere here.
    }

    public static void APIRequest<TState>(TState? state,
        VTSStatefulSuccessResultEventHandler<TState, VTSAPIStateResponseData>? onSuccess = null,
        VTSStatefulErrorResultEventHandler<TState>? onError = null,
        TimeSpan timeout = default)
    {
        var handler = VTSPool.Global.Rent<VTSStatefulResultHandler<TState, VTSAPIStateResponseData>>();
        handler.State = state;
        handler.OnSuccess = onSuccess;
        handler.OnError = onError;
        _ = timeout;
        // Send request somewhere here.
    }

    public static UniTask<NewResult<VTSAPIStateResponseData>> APIRequestAsync(TimeSpan timeout = default)
    {
        var hander = VTSUniTaskAutoResetResultHandler<VTSAPIStateResponseData>.Create();
        _ = timeout;
        // Send request somewhere here.
        return hander.Task;
    }

    public static void StackAPIRequest(
        VTSSuccessResultSpanEventHandler? onSuccess = null,
        VTSErrorResultEventHandler? onError = null,
        TimeSpan timeout = default)
    {
        var handler = VTSPool.Global.Rent<VTSStackResultHandler>();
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
        var handler = VTSPool.Global.Rent<VTSStatefulStackResultHandler<TState>>();
        handler.State = state;
        handler.OnSuccess = onSuccess;
        handler.OnError = onError;
        _ = timeout;
        // Send request somewhere here.
    }

    public static void DelegateRequests()
    {
        {
            var handler = VTSPool.Global.Rent<VTSResultHandler>();
            handler.OnSuccess = static () => IVTSLogger.Default.LogInfo($"Success!");
            handler.OnError = static (id, message) => IVTSLogger.Default.LogError($"{id}: {message}");
            VTSPool.Global.Return(handler);
        }
        {
            var handler = VTSPool.Global.Rent<VTSResultHandler<TestRequestData>>();
            handler.OnSuccess = static (data) =>
            {
                IVTSLogger.Default.LogInfo($"Success! {data}");
                return true;
            };
            handler.OnError = static (id, message) => IVTSLogger.Default.LogError($"{id}: {message}");
            VTSPool.Global.Return(handler);
        }
        {
            var handler = VTSPool.Global.Rent<VTSStatefulResultHandler<int>>();
            handler.State = 42;
            handler.OnSuccess = static (state) => IVTSLogger.Default.LogInfo($"Success ({state})!");
            handler.OnError = static (state, id, message) => IVTSLogger.Default.LogInfo($"({state}) {id}: {message}");
            VTSPool.Global.Return(handler);
        }
        {
            var handler = VTSPool.Global.Rent<VTSStatefulResultHandler<int, TestRequestData>>();
            handler.State = 42;
            handler.OnSuccess = static (state, data) =>
            {
                IVTSLogger.Default.LogInfo($"Success ({state})! {data}");
                return true;
            };
            handler.OnError = static (state, id, message) => IVTSLogger.Default.LogInfo($"({state}) {id}: {message}");
            VTSPool.Global.Return(handler);
        }
    }

    public static async UniTaskVoid UniTaskRequests()
    {
        {
            var handler = VTSUniTaskAutoResetResultHandler.Create();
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
            var handler = VTSPool.Global.Rent<VTSStackResultHandler>();
            handler.OnSuccess = static () => IVTSLogger.Default.LogInfo($"Success!");
            handler.OnError = static (id, message) => IVTSLogger.Default.LogError($"{id}: {message.ToString()}");
            VTSPool.Global.Return(handler);
        }
        {
            var handler = VTSPool.Global.Rent<VTSStackResultHandler>();
            handler.OnSuccess = static (utf8json) =>
            {
                TestStackData data = new(ref reader);
                IVTSLogger.Default.LogInfo($"Success! {data.ToString()}");
            };
            handler.OnError = static (id, ref message) => IVTSLogger.Default.LogError($"{id}: {message.GetString()}");
            VTSPool.Global.Return(handler);
        }
        {
            var handler = VTSPool.Global.Rent<VTSStatefulStackResultHandler<int>>();
            handler.State = 42;
            handler.OnSuccess = static (state) => IVTSLogger.Default.LogInfo($"Success ({state})!");
            handler.OnError = static (state, id, ref message) => IVTSLogger.Default.LogError($"({state}) {id}: {message.GetString()}");
            VTSPool.Global.Return(handler);
        }
        {
            var handler = VTSPool.Global.Rent<VTSStatefulStackResultHandler<int>>();
            handler.State = 42;
            handler.OnSuccess = static (state, ref reader) =>
            {
                TestStackData data = new(ref reader);
                IVTSLogger.Default.LogInfo($"Success ({state})! {data.ToString()}");
            };
            handler.OnError = static (state, id, ref message) => IVTSLogger.Default.LogError($"({state}) {id}: {message.GetString()}");
            VTSPool.Global.Return(handler);
        }
    }
}



/// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===<![CDATA[
/// .
/// .                                              Handler Delegates
/// .
/// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===]]>
// Dataless:
public delegate void VTSSuccessResultEventHandler();
public delegate void VTSStatefulSuccessResultEventHandler<TState>(TState? state);

// Dataful:
/// TODO: Remove requirement in returning true or false if possible.
/// <returns>
/// <see langword="true"/> - if <typeparamref name="TData"/> should be returned to <see cref="VTSPool"/> from which it came.
/// <see langword="false"/> - if you want to store <typeparamref name="TData"/> somewhere else, and don't want it to be returned.
/// </returns>
public delegate bool VTSSuccessResultEventHandler<TData>(TData data);
public delegate void VTSSuccessResultSpanEventHandler(ReadOnlySpan<byte> utf8json);
/// <returns>
/// <see langword="true"/> - if <typeparamref name="TData"/> should be returned to <see cref="VTSPool"/> from which it came.
/// <see langword="false"/> - if you want to store <typeparamref name="TData"/> somewhere else, and don't want it to be returned.
/// </returns>
public delegate bool VTSStatefulSuccessResultEventHandler<TState, TData>(TState? state, TData data);
public delegate void VTSStatefulSuccessResultStackEventHandler<TState>(TState? state, ReadOnlySpan<byte> utf8json);

// Errors:
public delegate void VTSErrorResultEventHandler(ErrorID errorID, ErrorMessage errorMessage);
public delegate void VTSStatefulErrorResultEventHandler<TState>(TState? state, ErrorID errorID, ErrorMessage errorMessage);




/// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===<![CDATA[
/// .
/// .                                                Stack handlers
/// .
/// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===]]>
public sealed class VTSStatefulStackResultHandler<TState> : IVTSResultHandler
{
    public VTSStatefulSuccessResultStackEventHandler<TState>? OnSuccess { get; set; }
    public VTSStatefulErrorResultEventHandler<TState>? OnError { get; set; }
    public TState? State { get; set; }

    public void SetError(ErrorID errorID, ErrorMessage errorMessage)
    {
        var onError = OnError;
        var state = State;
        VTSPool.Global.Return(this); // Returns instance even if upcoming callback throws.

        onError?.Invoke(state, errorID, errorMessage);
    }
    public void SetSuccess(ReadOnlySpan<byte> utf8json)
    {
        var onSuccess = OnSuccess;
        var state = State;
        VTSPool.Global.Return(this); // Returns instance even if upcoming callback throws.

        onSuccess?.Invoke(state, utf8json);
    }
    public void Reset()
    {
        OnSuccess = null;
        OnError = null;
        State = default;
    }
}

public sealed class VTSStackResultHandler : IVTSResultHandler
{
    public VTSSuccessResultSpanEventHandler? OnSuccess { get; set; }
    public VTSErrorResultEventHandler? OnError { get; set; }

    public void SetError(ErrorID errorID, ErrorMessage errorMessage)
    {
        var onError = OnError;
        VTSPool.Global.Return(this); // Returns instance even if upcoming callback throws.

        onError?.Invoke(errorID, errorMessage);
    }
    public void SetSuccess(ReadOnlySpan<byte> utf8json)
    {
        var onSuccess = OnSuccess;
        VTSPool.Global.Return(this); // Returns instance even if upcoming callback throws.

        onSuccess?.Invoke(utf8json);
    }

    public void Reset()
    {
        OnSuccess = null;
        OnError = null;
    }
}



/// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===<![CDATA[
/// .
/// .                                              Poolable handlers
/// .
/// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===]]>
public sealed class VTSUniTaskAutoResetResultHandler<TData> : IVTSResultHandler, IUniTaskSource<NewResult<TData>> where TData : VTSPacketData
{
    public UniTask<NewResult<TData>> Task => new(this, Source.Version);

    private UniTaskCompletionSourceCore<NewResult<TData>> Source;
    private short Version;
    private VTSUniTaskAutoResetResultHandler() { }

    public static VTSUniTaskAutoResetResultHandler<TData> Create()
    {
        var handler = VTSPool.Global.Rent<VTSUniTaskAutoResetResultHandler<TData>>(static () => new());
        handler.Version = handler.Source.Version;
        return handler;
    }

    // TODO: Check if it returns to the pool. Because I don't think it does.
    NewResult<TData> IUniTaskSource<NewResult<TData>>.GetResult(short token) => Source.GetResult(token);
    NewResult<TData> IValueTaskSource<NewResult<TData>>.GetResult(short token)
    {
        try
        {
            return Source.GetResult(token);
        }
        finally
        {
            VTSPool.Global.Return(this);
        }
    }

    void IUniTaskSource.GetResult(short token) => ((IValueTaskSource)this).GetResult(token);
    UniTaskStatus IUniTaskSource<NewResult<TData>>.GetStatus(short token) => Source.GetStatus(token);
    UniTaskStatus IUniTaskSource.GetStatus(short token) => Source.GetStatus(token);
    UniTaskStatus IUniTaskSource.UnsafeGetStatus() => Source.UnsafeGetStatus();
    void IUniTaskSource<NewResult<TData>>.OnCompleted(Action<object> continuation, object state, short token) => Source.OnCompleted(continuation, state, token);
    void IUniTaskSource.OnCompleted(Action<object> continuation, object state, short token) => Source.OnCompleted(continuation, state, token);

    public void SetError(ErrorID errorID, ErrorMessage errorMessage)
    {
        if (Version == Source.Version)
            Source.TrySetResult(new(errorID, errorMessage.ToString()));
    }

    public void SetSuccess(ReadOnlySpan<byte> utf8json)
    {
        if (Version != Source.Version) return;
        if (utf8json.IsEmpty)
        {
            Source.TrySetResult(new(ErrorID.DataMissing, "Packet is missing a data field"));
            return;
        }

        TData data;
        try { data = JsonSerializer.Deserialize<TData>(utf8json, VTSAPI.JsonOptions)!; }
        catch (Exception ex)
        {
            Source.TrySetResult(new(ErrorID.DeserializationException, ex.Message));
            return;
        }

        Source.TrySetResult(new(data));
    }

    public void Reset() => Source.Reset();
}

public sealed class VTSUniTaskAutoResetResultHandler : IVTSResultHandler, IUniTaskSource<NewResult>
{
    public UniTask<NewResult> Task => new(this, Source.Version);

    private UniTaskCompletionSourceCore<NewResult> Source;
    private short Version;
    private VTSUniTaskAutoResetResultHandler() { }

    public static VTSUniTaskAutoResetResultHandler Create()
    {
        var handler = VTSPool.Global.Rent<VTSUniTaskAutoResetResultHandler>(static () => new());
        handler.Version = handler.Source.Version;
        return handler;
    }

    // TODO: Check if it returns to the pool. Because I don't think it does.
    NewResult IUniTaskSource<NewResult>.GetResult(short token) => Source.GetResult(token);
    NewResult IValueTaskSource<NewResult>.GetResult(short token)
    {
        try
        {
            return Source.GetResult(token);
        }
        finally
        {
            VTSPool.Global.Return(this);
        }
    }

    void IUniTaskSource.GetResult(short token) => ((IValueTaskSource)this).GetResult(token);
    UniTaskStatus IUniTaskSource<NewResult>.GetStatus(short token) => Source.GetStatus(token);
    UniTaskStatus IUniTaskSource.GetStatus(short token) => Source.GetStatus(token);
    UniTaskStatus IUniTaskSource.UnsafeGetStatus() => Source.UnsafeGetStatus();
    void IUniTaskSource<NewResult>.OnCompleted(Action<object> continuation, object state, short token) => Source.OnCompleted(continuation, state, token);
    void IUniTaskSource.OnCompleted(Action<object> continuation, object state, short token) => Source.OnCompleted(continuation, state, token);

    public void SetError(ErrorID errorID, ErrorMessage errorMessage)
    {
        if (Version == Source.Version)
            Source.TrySetResult(new(errorID, errorMessage.ToString()));
    }

    public void SetSuccess(ReadOnlySpan<byte> utf8json)
    {
        if (Version == Source.Version)
            Source.TrySetResult(NewResult.Successful);
    }

    public void Reset() => Source.Reset();
}

public sealed class VTSStatefulResultHandler<TState, TData> : IVTSResultHandler where TData : VTSPacketData
{
    public VTSStatefulSuccessResultEventHandler<TState, TData>? OnSuccess { get; set; }
    public VTSStatefulErrorResultEventHandler<TState>? OnError { get; set; }
    public TState? State { get; set; }

    public void SetError(ErrorID errorID, ErrorMessage errorMessage)
    {
        var onError = OnError;
        var state = State;
        VTSPool.Global.Return(this); // Returns instance even if upcoming callback throws.

        onError?.Invoke(state, errorID, errorMessage);
    }

    public void SetSuccess(ReadOnlySpan<byte> utf8json)
    {
        var onError = OnError;
        var onSuccess = OnSuccess;
        var state = State;
        VTSPool.Global.Return(this); // Returns instance even if upcoming callback throws.

        if (utf8json.IsEmpty)
        {
            onError?.Invoke(state, ErrorID.DataMissing, "Packet is missing a data field");
            return;
        }

        TData data;
        try { data = JsonSerializer.Deserialize<TData>(utf8json, VTSAPI.JsonOptions)!; }
        catch (Exception ex)
        {
            onError?.Invoke(state, ErrorID.DeserializationException, ex.Message);
            return;
        }

        if (onSuccess?.Invoke(state, data) == true)
        {
            VTSPool.Global.Return(data);
        }
    }

    public void Reset()
    {
        OnSuccess = null;
        OnError = null;
        State = default;
    }
}

public sealed class VTSStatefulResultHandler<TState> : IVTSResultHandler
{
    public VTSStatefulSuccessResultEventHandler<TState>? OnSuccess { get; set; }
    public VTSStatefulErrorResultEventHandler<TState>? OnError { get; set; }
    public TState? State { get; set; }

    public void SetError(ErrorID errorID, ErrorMessage errorMessage)
    {
        var onError = OnError;
        var state = State;
        VTSPool.Global.Return(this); // Returns instance even if upcoming callback throws.

        onError?.Invoke(state, errorID, errorMessage);
    }

    public void SetSuccess(ReadOnlySpan<byte> utf8json)
    {
        var onSuccess = OnSuccess;
        var state = State;
        VTSPool.Global.Return(this); // Returns instance even if upcoming callback throws.

        onSuccess?.Invoke(state);
    }

    public void Reset()
    {
        OnSuccess = null;
        OnError = null;
        State = default;
    }
}

public sealed class VTSResultHandler<TData> : IVTSResultHandler where TData : VTSPacketData
{
    public VTSSuccessResultEventHandler<TData>? OnSuccess { get; set; }
    public VTSErrorResultEventHandler? OnError { get; set; }

    public void SetError(ErrorID errorID, ErrorMessage errorMessage)
    {
        var onError = OnError;
        VTSPool.Global.Return(this); // Returns instance even if upcoming callback throws..

        onError?.Invoke(errorID, errorMessage);
    }

    public void SetSuccess(ReadOnlySpan<byte> utf8json)
    {
        var onError = OnError;
        var onSuccess = OnSuccess;
        VTSPool.Global.Return(this); // Returns instance even if upcoming callback throws..

        if (utf8json.IsEmpty)
        {
            onError?.Invoke(ErrorID.DataMissing, "Packet is missing a data field");
            return;
        }

        TData data;
        try { data = JsonSerializer.Deserialize<TData>(utf8json, VTSAPI.JsonOptions)!; }
        catch (Exception ex)
        {
            onError?.Invoke(ErrorID.DeserializationException, ex.Message);
            return;
        }

        if (onSuccess?.Invoke(data) == true)
        {
            VTSPool.Global.Return(data);
        }
    }

    public void Reset()
    {
        OnSuccess = null;
        OnError = null;
    }
}

public sealed class VTSResultHandler : IVTSResultHandler
{
    public VTSSuccessResultEventHandler? OnSuccess { get; set; }
    public VTSErrorResultEventHandler? OnError { get; set; }

    public void SetError(ErrorID errorID, ErrorMessage errorMessage)
    {
        var onError = OnError;
        VTSPool.Global.Return(this); // Returns instance even if upcoming callback throws..

        onError?.Invoke(errorID, errorMessage);
    }

    public void SetSuccess(ReadOnlySpan<byte> utf8json)
    {
        var onSuccess = OnSuccess;
        VTSPool.Global.Return(this); // Returns instance even if upcoming callback throws..

        onSuccess?.Invoke();
    }

    public void Reset()
    {
        OnSuccess = null;
        OnError = null;
    }
}

public interface IVTSResultHandler : IVTSPoolable
{
    /// <summary>
    /// Sets that the request failed for some specific reason.
    /// </summary>
    /// <param name="errorID"><see cref="ErrorID"/> with a reason, or <see cref="ErrorID.None"/> if unknown.</param>
    /// <param name="errorMessage">
    /// Error message which you can log or display to the user. Also provided for client-side errors.
    /// See also: <see cref="ErrorIDExtensions.IsClientSide(ErrorID)"/>.
    /// </param>
    void SetError(ErrorID errorID, ErrorMessage errorMessage);
    /// <summary>
    /// Deserializes <paramref name="utf8json"/> as a result.
    /// </summary>
    void SetSuccess(ReadOnlySpan<byte> utf8json);
}

/// <summary>
/// Wrapper around different messages that can occur in stack-only deserialization.
/// </summary>
/// <remarks>
/// For stack-only operations, usually only <see cref="utf8"/> is set.
/// For normal operations, usually <see cref="message"/> is set instead.
/// </remarks>
public readonly ref struct ErrorMessage
{
    public readonly ReadOnlySpan<byte> utf8;
    public readonly string? message;
    public ErrorMessage(string? message, ReadOnlySpan<byte> utf8)
    {
        this.message = message;
        this.utf8 = utf8;
    }

    public override string ToString() => message ?? Encoding.UTF8.GetString(utf8);
    public static implicit operator ErrorMessage(ReadOnlySpan<byte> utf8) => new(null, utf8);
    public static implicit operator ErrorMessage(string message) => new(message, default);
}

public readonly struct NewResult(ErrorID errorID, string errorMessage)
{
    /// <summary>
    /// Default successful result.
    /// </summary>
    /// <remarks>
    /// Different from <see langword="default"/>,
    /// since <see cref="VTSPlugin.ErrorID"/> of 0 maps to <see cref="ErrorID.InternalServerError"/>!
    /// </remarks>
    public static readonly NewResult Successful = new(ErrorID.None, string.Empty);
    /// <summary>
    /// ErrorID from the error message.
    /// </summary>
    public readonly ErrorID ErrorID { get; } = errorID;
    /// <remarks>
    /// Error message is allocated as a <see langword="string"/>.
    /// Error messages do not appear unless something goes bad, and if it does - you'll usually log or display it anyway.
    /// So we allocate it. If we won't do it - most likely consumer will.
    /// </remarks>
    public readonly string ErrorMessage { get; } = errorMessage;
    public bool IsSuccessful() => ErrorID == ErrorID.None;
}

public readonly struct NewResult<T> : IDisposable where T : VTSPacketData
{
    /// <summary>
    /// Data rented from a <see cref="VTSPool"/>.
    /// </summary>
    /// <remarks>
    /// Result is successful if <see cref="Data"/> is not <see langword="null"/>.
    /// </remarks>
    public readonly T? Data { get; }
    /// <summary>
    /// ErrorID from the error message.
    /// </summary>
    public readonly ErrorID ErrorID { get; }
    /// <remarks>
    /// Error message is allocated as a <see langword="string"/>.
    /// Error messages do not appear unless something goes bad, and if it does - you'll usually log or display it anyway.
    /// So we allocate it. If we won't do it - most likely consumer will.
    /// </remarks>
    public readonly string ErrorMessage { get; }

    public NewResult(ErrorID errorId, string errorMessage)
    {
        Data = null;
        ErrorID = errorId;
        ErrorMessage = errorMessage;
    }

    public NewResult(T data) : this(data, string.Empty) { }
    public NewResult(T data, string errorMessage)
    {
        Data = data;
        ErrorID = ErrorID.None;
        ErrorMessage = errorMessage;
    }

    [MemberNotNullWhen(true, nameof(Data))]
    public bool IsSuccessful() => ErrorID == ErrorID.None;

    [MemberNotNullWhen(true, nameof(Data))]
    public bool IsSuccessful([NotNullWhen(true)] out T? data)
    {
        data = Data;
        return ErrorID == ErrorID.None;
    }

    public void Dispose()
    {
        if (Data is not null)
            VTSPool.Global.Return(Data);
    }
}

public interface IVTSRequestProcessor : IVTSPacketSender, IVTSPacketHandler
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
public delegate void VTSJsonPacketEventHandler(VTSPoolableArray<byte> utf8json);
public interface IVTSSocket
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

    readonly Dictionary<long, IVTSResultHandler> Handlers = [];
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
    public void Handle(ReadOnlySpan<byte> utf8json)
    {
        // Process.
    }

    // TODO: Use timeout. Potentially with IVTSTickManager
    public ErrorID Send<TPacket>(TPacket packet, IVTSResultHandler handler, TimeSpan timeout) where TPacket : VTSPacket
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
        var handler = VTSUniTaskAutoResetResultHandler.Create();
        ErrorID id = processor.Send(packet, handler, Timeout.InfiniteTimeSpan);
        if (id == ErrorID.None)
            ;

        UniTask.Run()

        VTSPool.Global.Return(packet);
    }
}

public sealed class ConcurrentVTSRequestProcessor : IVTSRequestProcessor
{
    sealed class StateHolder() : IVTSPoolable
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
    public void Handle(ReadOnlySpan<byte> utf8json) => Handle(VTSPoolableArray.From(utf8json));
    public void Handle(VTSPoolableArray<byte> utf8json)
    {
        var state = VTSPool.Global.Rent<StateHolder>();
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
                    handler.SetError((ErrorID)error.ErrorID, error.Message);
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
                VTSStackResultHandler
            }

            VTSPool.Global.Return(state); // Also releases byte buffer back to pool.
        }, state);
    }

    bool TryGetRequestHandler(ulong requestID, [NotNullWhen(true)] out IVTSResultHandler handler)
    {
        // TODO: Implement.
        handler = default!;
        return true;
    }

    public ErrorID Send(VTSPacket packet, IVTSResultHandler handler, TimeSpan timeout)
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
        var config = VTSPool.Global.Rent<TestVTSECItemEvent>();
        config.EventName = "ItemEvent";
        config.Config.ItemInstanceIDs.AddRange(itemInstanceIDs);
        config.Config.ItemFileNames.AddRange(itemFileNames);
    }
}

public sealed class TestVTSECItemEvent : IVTSPoolable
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
    /// Sends a <paramref name="packet"/> to the remote end-point.
    /// </summary>
    /// <remarks>
    /// Overwrites <see cref="VTSPacket.RequestID"/> with its own internal ID.
    /// </remarks>
    public abstract ErrorID Send<TPacket>(TPacket packet, IVTSResultHandler handler, TimeSpan timeout) where TPacket : VTSPacket;
    public abstract void Send(ReadOnlySpan<byte> utf8json);
}

public interface IVTSPacketHandler
{
    /// <summary>
    /// Handles UTF8 JSON packet as a poolable packet.
    /// </summary>
    /// <remarks>
    /// Concurrent/multi-threaded handlers will copy this struct and process it in a background.
    /// For this reason, make sure <paramref name="utf8json"/> doesn't contain any buffers which might mutate overtime.
    /// </remarks>
    public abstract void Handle(VTSPoolableArray<byte> utf8json);
    /// <summary>
    /// Handles UTF8 JSON packet as a span of raw bytes.
    /// </summary>
    /// <remarks>
    /// Concurrent/multi-threaded handlers might copy contents to a poolable array.
    /// Consider using <see cref="Handle(VTSPoolableArray)"/> instead if you use poolable arrays.
    /// </remarks>
    public abstract void Handle(ReadOnlySpan<byte> utf8json);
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

public readonly ref struct VTSStackErrorData
{
    public int ErrorID { get; }
    public ReadOnlySpan<byte> Message { get; }
    public VTSStackErrorData(int errorID, ReadOnlySpan<byte> message)
    {
        ErrorID = errorID;
        Message = message;
    }

    public VTSStackErrorData(ReadOnlySpan<byte> utf8json)
    {
        if (utf8json.IsEmpty) return;

        Utf8JsonReader reader = new(utf8json, VTSAPI.JsonReaderOptions);
        while (reader.Read())
        {
            if (reader.TokenType == JsonTokenType.PropertyName)
            {
                if (reader.ValueTextEquals(VTSAPI.JsonPropertyNames.ErrorIDBytes))
                {
                    reader.Read();
                    reader.TryGetInt32(out int value);
                    ErrorID = value;
                }
                if (reader.ValueTextEquals(VTSAPI.JsonPropertyNames.MessageBytes))
                {
                    reader.Read();
                    Message = reader.ValueSpan;
                }
            }
        }
    }
}



/// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===<![CDATA[
/// .
/// .                                        Pooling-safe result handling
/// .
/// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===]]>
public interface IVTSStackData
{
    /// <summary>
    /// Disposes all allocated arrays and objects.
    /// </summary>
    void Dispose();
}

public readonly ref struct VTSStackAPIStateData : IVTSStackData
{
    [JsonPropertyName(VTSAPIStateData.JsonPropertyNames.Active)] public readonly bool Active { get; }
    [JsonPropertyName(VTSAPIStateData.JsonPropertyNames.VTubeStudioVersion)] public readonly string? VTubeStudioVersion { get; }
    [JsonPropertyName(VTSAPIStateData.JsonPropertyNames.CurrentSessionAuthenticated)] public readonly bool CurrentSessionAuthenticated { get; }
    public VTSStackAPIStateData(bool active, string? vTubeStudioVersion, bool currentSessionAuthenticated)
    {
        Active = active;
        VTubeStudioVersion = vTubeStudioVersion;
        CurrentSessionAuthenticated = currentSessionAuthenticated;
    }

    public VTSStackAPIStateData(ReadOnlySpan<byte> utf8json)
    {
        if (utf8json.IsEmpty) return;

        Utf8JsonReader reader = new(utf8json, VTSAPI.JsonReaderOptions);
        while (reader.Read())
        {
            if (reader.TokenType == JsonTokenType.PropertyName)
            {
                if (reader.ValueTextEquals(VTSAPIStateData.JsonPropertyNames.ActiveBytes.Span))
                {
                    reader.Read();
                    Active = reader.GetBoolean();
                }
                if (reader.ValueTextEquals(VTSAPIStateData.JsonPropertyNames.VTubeStudioVersionBytes.Span))
                {
                    reader.Read();
                    VTubeStudioVersion = reader.GetString();
                }
                if (reader.ValueTextEquals(VTSAPIStateData.JsonPropertyNames.CurrentSessionAuthenticatedBytes.Span))
                {
                    reader.Read();
                    CurrentSessionAuthenticated = reader.GetBoolean();
                }
            }
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public VTSAPIStateData Rent() => CopyTo(VTSPool.Global.Rent<VTSAPIStateData>());

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public VTSAPIStateData Preserve() => CopyTo(new());

    /// <returns><paramref name="input"/> itself, so method calls can be chained.</returns>
    public VTSAPIStateData CopyTo(VTSAPIStateData input)
    {
        input.Active = Active;
        input.VTubeStudioVersion = VTubeStudioVersion;
        input.CurrentSessionAuthenticated = CurrentSessionAuthenticated;
        return input;
    }

    void IVTSStackData.Dispose() { }
}

[VTSJsonConstructibleWith(nameof(JsonConstruct))]
public sealed class VTSAPIStateData() : IVTSPoolable
{
    [JsonPropertyName(JsonPropertyNames.Active)] public bool Active { get; set; }
    [JsonPropertyName(JsonPropertyNames.VTubeStudioVersion)] public string? VTubeStudioVersion { get; set; }
    [JsonPropertyName(JsonPropertyNames.CurrentSessionAuthenticated)] public bool CurrentSessionAuthenticated { get; set; }

    public void Reset()
    {
        Active = default;
        VTubeStudioVersion = default;
        CurrentSessionAuthenticated = default;
    }

    /// <seealso cref="VTSJsonConstructibleWithAttribute"/>
    static object JsonConstruct() => VTSPool.Global.Rent<VTSAPIStateData>();

    public static class JsonPropertyNames
    {
        public const string Active = "active";
        public const string VTubeStudioVersion = "vTubeStudioVersion";
        public const string CurrentSessionAuthenticated = "currentSessionAuthenticated";

        public static readonly ReadOnlyMemory<byte> ActiveBytes = VTSAPI.Encoding.GetBytes(Active);
        public static readonly ReadOnlyMemory<byte> VTubeStudioVersionBytes = VTSAPI.Encoding.GetBytes(VTubeStudioVersion);
        public static readonly ReadOnlyMemory<byte> CurrentSessionAuthenticatedBytes = VTSAPI.Encoding.GetBytes(CurrentSessionAuthenticated);
    }
}

public ref struct VTSStackArtMeshSelectionData : IVTSStackData
{
    [JsonPropertyName(VTSArtMeshSelectionData.JsonPropertyNames.Success)] public bool Success { get; }
    [JsonPropertyName(VTSArtMeshSelectionData.JsonPropertyNames.ActiveArtMeshes)]
    public ReadOnlySpan<string> ActiveArtMeshes => m_ActiveArtMeshes.Spa
    [JsonPropertyName(VTSArtMeshSelectionData.JsonPropertyNames.InactiveArtMeshes)] public ReadOnlySpan<string> InactiveArtMeshes { get; }
    List<string>? m_MeshBuffer.
    List<string>? m_ActiveArtMeshes;
    List<string>? m_InactiveArtMeshes;

    public VTSStackArtMeshSelectionData(bool success, ReadOnlySpan<string> activeArtMeshes, ReadOnlySpan<string> inactiveArtMeshes)
    {
        Success = success;
        ActiveArtMeshes = activeArtMeshes;
        InactiveArtMeshes = inactiveArtMeshes;
        MeshBuffer = default;
    }

    public VTSStackArtMeshSelectionData(ReadOnlySpan<byte> utf8json)
    {
        if (utf8json.IsEmpty) return;

        Utf8JsonReader reader = new(utf8json, VTSAPI.JsonReaderOptions);
        while (reader.Read())
        {
            if (reader.TokenType == JsonTokenType.PropertyName)
            {
                if (reader.ValueTextEquals(VTSArtMeshSelectionData.JsonPropertyNames.SuccessBytes.Span))
                {
                    reader.Read();
                    Success = reader.GetBoolean();
                }
                if (reader.ValueTextEquals(VTSArtMeshSelectionData.JsonPropertyNames.ActiveArtMeshesBytes.Span))
                {
                    reader.Read();
                    ActiveArtMeshes = []; // TODO: Replace with stack-only-json-parser's implementation.
                }
                if (reader.ValueTextEquals(VTSArtMeshSelectionData.JsonPropertyNames.InactiveArtMeshesBytes.Span))
                {
                    reader.Read();
                    InactiveArtMeshes = []; // TODO: Same as above.
                }
            }
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public VTSArtMeshSelectionData Rent() => CopyTo(VTSPool.Global.Rent<VTSArtMeshSelectionData>());

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public VTSArtMeshSelectionData Preserve() => CopyTo(new());

    /// <returns><paramref name="data"/> itself, so method calls can be chained.</returns>
    public VTSArtMeshSelectionData CopyTo(VTSArtMeshSelectionData data)
    {
        data.Success = Success;
        data.ActiveArtMeshes ??= [];
        data.ActiveArtMeshes.AddRange(ActiveArtMeshes);
        data.InactiveArtMeshes ??= [];
        data.InactiveArtMeshes.AddRange(InactiveArtMeshes);
        return data;
    }

    void IVTSStackData.Dispose()
    {

    }
}

[VTSJsonConstructibleWith(nameof(JsonConstruct))]
public sealed class VTSArtMeshSelectionData : IVTSPoolable
{
    [JsonPropertyName(JsonPropertyNames.Success)] public bool Success { get; set; }
    [JsonPropertyName(JsonPropertyNames.ActiveArtMeshes)] public List<string>? ActiveArtMeshes { get; set; }
    [JsonPropertyName(JsonPropertyNames.InactiveArtMeshes)] public List<string>? InactiveArtMeshes { get; set; }

    public void Reset()
    {
        Success = default;
        ActiveArtMeshes?.ClearTrim(256);
        InactiveArtMeshes?.ClearTrim(256);
    }

    /// <seealso cref="VTSJsonConstructibleWithAttribute"/>
    static object JsonConstruct() => VTSPool.Global.Rent<VTSArtMeshSelectionData>();

    public static class JsonPropertyNames
    {
        public const string Success = "succes";
        public const string ActiveArtMeshes = "activeArtMeshes";
        public const string InactiveArtMeshes = "inactiveArtMeshes";

        public static readonly ReadOnlyMemory<byte> SuccessBytes = VTSAPI.Encoding.GetBytes(Success);
        public static readonly ReadOnlyMemory<byte> ActiveArtMeshesBytes = VTSAPI.Encoding.GetBytes(ActiveArtMeshes);
        public static readonly ReadOnlyMemory<byte> InactiveArtMeshesBytes = VTSAPI.Encoding.GetBytes(InactiveArtMeshes);
    }
}

public static class GenericListPool<T>
{
    static readonly bool ClearList = !typeof(T).IsValueType;
    static class Handle<THandle>
    {
        public static List<T> Rent()
        {
            return [];
        }
        public static void Return(List<T> list)
        {
            _ = list;
        }
    }

    public static List<T> Rent<THandle>(int capacity = 32)
    {
        var list = Handle<THandle>.Rent();
        if (list.Capacity < capacity)
            list.Capacity = capacity;
        return list;
    }

    public static void Return<THandle>(List<T> list, int trim = 256)
    {
        if (ClearList)
            list.ClearTrim(256);
        else
            list.Trim(trim);
    }
}

public static class PreservationExample
{
    // Can be poolable.
    sealed class AsyncState
    {
        public Memory<byte> UTF8Json { get; set; } = new byte[256];
    }

    // Handling pipeline (v1.0):
    // 1. IVTSSocket produces a memory segment.
    // 2. IVTSProcessor reads RequestID in a header, and releases a response handler.
    // 3. IVTSProcessor consults policy: single-threader over multi-threader:
    //    - Single-threaded:
    //      1. Processing begins immediately.
    //      2. No dispatching happens.
    //      3. Callbacks fire immediately.
    //    - Multi-threaded:
    //      1. Memory segment is stored in UniTask/GDTask state object.
    //      2. Processing begins on a background thread.
    //      3. Callbacks use processed data.
    //      4. Invoke happens after dispatching.
    // 3. VTSResultHandler processes the data.
    // IVTSDispatcher dispatches .

    public delegate TData JsonHandler<TState, TData>(TState state, ReadOnlySpan<byte> bytes);
    public delegate void ErrorHandler<TState>(TState state, ErrorID errorID, ErrorMessage errorMessage);
    public delegate void SuccessHandler<TState, TData>(TState state, TData data);
    public sealed class ResultHandler<TState, TData>
    {
        public ErrorHandler<TState>? OnError { get; set; }
        public JsonHandler<TState, TData>? OnJson { get; set; }
        public SuccessHandler<TState, TData>? OnSuccess { get; set; }
        public TState? State { get; set; }

        // Results:
        TData? Data { get; set; }
        ErrorID ErrorID { get; set; }
        ErrorMessage ErrorMessage { get; set; }

        /// <summary>
        /// Called by a processor from a background thread.
        /// Processes <paramref name="utf8json"/> using stack-only methods.
        /// </summary>
        public void SetResult(ReadOnlySpan<byte> utf8json)
        {

        }

        public void SetError(ErrorID errorID, ErrorMessage errorMessage)
        {
            TState state = State ?? throw new InvalidOperationException($"{nameof(State)} was not set!");
            OnError?.Invoke(State, errorID, errorMessage);
        }

        public void SetSuccess()
        {
            TState state = State ?? throw new InvalidOperationException($"{nameof(State)} was not set!");
            TData data = Data ?? throw new InvalidOperationException($"{nameof(Data)} was not set!");
            OnSuccess?.Invoke(State, data);
        }

        public void Invoke()
        {
            TState state = State ?? throw new InvalidOperationException($"{nameof(State)} was not set!");
            if (ErrorID == ErrorID.None)
            {
                TData data = Data ?? throw new InvalidOperationException($"{nameof(Data)} was not set!");
                OnSuccess?.Invoke(state, data);
            }
            else
            {
                OnError?.Invoke(state, ErrorID, ErrorMessage);
            }
        }

        /// <summary>
        /// Resets data before returning the handler to the pool.
        /// </summary>
        public void Reset()
        {
            OnJson = default;
            OnError = default;
            OnSuccess = default;

            Data = default;
            State = default;
            ErrorID = ErrorID.None;
            ErrorMessage = default;
        }
    }

    public void Main()
    {

    }

    public void Produce(ReadOnlySpan<byte> utf8json)
    {
        AsyncState state = new();
        if (state.UTF8Json.Length < utf8json.Length)
            state.UTF8Json = new byte[NextPowerOfTwo(utf8json.Length)];
        utf8json.CopyTo(state.UTF8Json.Span);


    }

    static void Process(object s)
    {
        AsyncState state = (AsyncState)s;

    }

    static int NextPowerOfTwo(int v)
    {
        v--;
        v |= v >> 1;
        v |= v >> 2;
        v |= v >> 4;
        v |= v >> 8;
        v |= v >> 16;
        v++;

        return v;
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
    sealed class TestData : IVTSPoolable
    {
        public void Reset() { }
        static object JsonConstruct() => Rent();
        public static TestData Rent() => VTSPool.Global.Rent<TestData>();
    }

    sealed class Sender : ISender
    {
        public void Send<T>(T packet) where T : IVTSPoolable
        {

        }
    }

    interface ISender
    {
        void Send<T>(T packet) where T : IVTSPoolable;
    }


    public static void Main()
    {

    }

    sealed class VTSItemRequestData() : IVTSPoolable
    {
        [JsonPropertyName("fullInfo")] public bool Verbose { get; set; }
        [JsonPropertyName("itemIDs")] public List<string> ItemIDs { get; set; } = [];
        public void Reset()
        {
            Verbose = default;
            ItemIDs.ClearTrim(64);
        }
    }

    sealed class VTSItemResponseData() : VTSPacketData, IVTSPoolable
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

    static UniTask<NewResult<VTSItemResponseData>> ItemRequest(ReadOnlySpan<string> itemIDs)
    {
        var data = VTSPool.Global.Rent<VTSItemRequestData>();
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
        IVTSResultHandler handler, TimeSpan timeout, bool preserve = false) where TData : IVTSPoolable
    {
        var state = VTSPool.Global.Rent<SerializationState<TData>>();
        state.RequestID = RegisterRequest(handler, timeout);
        state.MessageTypeUTF8 = messageType;
        state.PreserveData = preserve;
        state.Data = data;

        // Note: Maybe introduce scheduler in v2.0 or v3.0?
        UniTask.Run(static state => ((PacketState)state).SerializeAndSend(), state);
    }

    static ulong RegisterRequest(IVTSResultHandler handler, TimeSpan timeout) => (ulong)new Random().Next();
    abstract class PacketState
    {
        public ulong RequestID { get; set; }
        public ReadOnlyMemory<byte> MessageTypeUTF8 { get; set; }
        public bool PreserveData { get; set; }
        public abstract void SerializeAndSend();
    }
    sealed class SerializationState<TData>() : PacketState, IVTSPoolable where TData : IVTSPoolable
    {
        public TData? Data { get; set; }
        public void Reset()
        {
            RequestID = default;
            MessageTypeUTF8 = default;
            if (Data is not null && !PreserveData)
                VTSPool.Global.Return(Data);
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
            VTSPool.Global.Return(this);
        }
    }
    static void Consume(ReadOnlySpan<byte> utf8json)
    {
        IVTSSocket socket = null!;
        socket.Send(utf8json);
    }
}

/// <summary>
/// UTF8 JSON packet in a form of a collection of bytes.
/// </summary>
/// <remarks>
/// Can contain a poolable array to be returned to an array pool later.
/// </remarks>
public readonly struct VTSPoolableArray<T> : IDisposable
{
    /// <summary>
    /// UTF8 JSON packet in a form of a span.
    /// </summary>
    public ReadOnlySpan<T> Span => array is null ? ReadOnlySpan<T>.Empty : array.AsSpan(0, count);

    readonly ArrayPool<T>? pool;
    readonly T[] array;
    readonly int count;

    /// <summary>
    /// .ctor for a packets that are NOT allocated in an <see cref="ArrayPool{T}"/>.
    /// </summary>
    public VTSPoolableArray(T[] array, int count)
    {
        pool = default;
        this.array = array;
        this.count = count;
    }

    /// <summary>
    /// .ctor for packets, allocated in a poolable buffer, which can be returned to <see cref="ArrayPool{T}"/>.
    /// </summary>
    public VTSPoolableArray(ArrayPool<T> pool, T[] array, int count)
    {
        this.pool = pool;
        this.array = array;
        this.count = count;
    }

    public void Dispose()
    {
        if (array is not null)
            pool?.Return(array, clearArray: false);
    }
}

/// <summary>
/// Non-generic struct describing some helper methods for its generic <see cref="VTSPoolableArray{T}"/> counterpart.
/// </summary>
[method: Obsolete("Non-generic type doesn't have any functionality! Instantiate generic one instead!", error: true)]
public readonly ref struct VTSPoolableArray()
{
    /// <summary>
    /// Rents an array from <see cref="ArrayPool{T}.Shared"/> and copies <paramref name="span"/> into it.
    /// </summary>
    /// <returns>Newly allocated <see cref="VTSPoolableArray{T}"/></returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static VTSPoolableArray<T> From<T>(ReadOnlySpan<T> span) => From(span, ArrayPool<T>.Shared);

    /// <summary>
    /// Rents an array from a provided <see cref="ArrayPool{T}.Shared"/> and copies <paramref name="span"/> into it.
    /// </summary>
    /// <returns>Newly allocated <see cref="VTSPoolableArray{T}"/></returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static VTSPoolableArray<T> From<T>(ReadOnlySpan<T> span, ArrayPool<T> pool)
    {
        var array = pool.Rent(span.Length);
        span.CopyTo(array);
        return new(pool, array, span.Length);
    }
}

/// <summary>
/// Struct for holding request response.
/// Rarely used fields are left as raw collection of bytes, <see cref="ReadOnlyMemory{T}"/>, to improve performance.
/// </summary>
/// <remarks>
/// Don't forger to <see cref="Dispose"/> after use!
/// (or use within <see langword="using"/> block)
/// </remarks>
public readonly struct RequestResult<T> : IDisposable where T : VTSPacketData
{
    /// <summary>
    /// Whether result of the request was successful.
    /// </summary>
    /// <remarks>
    /// Set to <see langword="false"/> when client-side error occurred (like request timeout), or if received "APIError" message type.
    /// <para>
    /// <see cref="ErrorID"/> and <see cref="ErrorMessage"/> has anything important only if this value is set to <see langword="false"/>.
    /// </para>
    /// </remarks>
    [MemberNotNullWhen(true, nameof(Data))]
    public readonly required bool Successful { get; init; }
    /// <summary>
    /// Data deserialized from <see cref="Memory"/> using <see cref="VTSAPI.Encoding"/>.
    /// </summary>
    public readonly required T? Data { get; init; }
    /// <summary>
    /// Memory segment with raw remote <see cref="VTSPacket"/>.
    /// </summary>
    /// <remarks>
    /// <see langword="null"/> for requests which failed client-side.
    /// </remarks>
    /// Note: probably better to replace with already re-encoded to UTF8 char memory segment.
    public readonly required IMemoryOwner<char>? Memory { get; init; }
    /// <summary>
    /// When the result arrived.
    /// </summary>
    /// <remarks>
    /// If failed client-side - returns <see cref="DateTimeOffset.UtcNow"/> via <see cref="DateTimeOffset.ToUnixTimeMilliseconds"/>.
    /// </remarks>
    public readonly required long Timestamp { get; init; }
    /// <summary>
    /// <see cref="VTSAPI.JsonPropertyNames.ErrorID"/> value parsed from the message, if <see cref="Successful"/> is <see langword="false"/>.
    /// </summary>
    /// <remarks>
    /// Set to <see cref="ErrorID.None"/> if <see cref="Successful"/> is <see langword="true"/>.
    /// </remarks>
    public readonly required ErrorID ErrorID { get; init; }
    /// <summary>
    /// <see cref="VTSAPI.JsonPropertyNames.Message"/> shipped together with <see cref="VTSAPI.JsonPropertyNames.ErrorID"/> as UTF8 byte segment.
    /// </summary>
    /// <remarks>
    /// Set to <see cref="ReadOnlyMemory{T}.Empty"/> when there is no message, or if <see cref="Successful"/> is <see langword="true"/>.
    /// Can be parsed using <see cref="VTSAPI.Encoding"/>.
    /// </remarks>
    /// Note: can be optimized by only registering bounds of the message.
    /// <see cref="ReadOnlyMemory{T}"/> stores reference to a location in memory, increasing its size by 8 bytes.
    public readonly required ReadOnlyMemory<byte> ErrorMessage { get; init; }
    /// <summary>
    /// <see cref="VTSAPI.JsonPropertyNames.APIName"/> raw value as UTF8 byte segment.
    /// </summary>
    /// <remarks>
    /// Can be parsed using <see cref="VTSAPI.Encoding"/>.
    /// </remarks>
    public readonly required ReadOnlyMemory<byte> APIName { get; init; }
    /// <summary>
    /// <see cref="VTSAPI.JsonPropertyNames.APIVersion"/> raw value as UTF8 byte segment.
    /// </summary>
    /// <remarks>
    /// Can be parsed using <see cref="VTSAPI.Encoding"/>.
    /// </remarks>
    public readonly required ReadOnlyMemory<byte> APIVersion { get; init; }
    /// <summary>
    /// <see cref="VTSAPI.JsonPropertyNames.RequestID"/> raw value as UTF8 byte segment.
    /// </summary>
    /// <remarks>
    /// Can be parsed using <see cref="VTSAPI.Encoding"/>.
    /// </remarks>
    public readonly required ReadOnlyMemory<byte> RequestID { get; init; }
    /// <summary>
    /// <see cref="VTSAPI.JsonPropertyNames.MessageType"/> raw value as UTF8 byte segment.
    /// </summary>
    /// <remarks>
    /// Can be parsed using <see cref="VTSAPI.Encoding"/>.
    /// </remarks>
    public readonly required ReadOnlyMemory<byte> MessageType { get; init; }
    /// <summary>
    /// Shorthand for checking for <see cref="Successful"/>.
    /// </summary>
    /// <remarks>
    /// Provides <paramref name="data"/> if <see cref="Successful"/> is true.
    /// Otherwise - <see langword="default"/>
    /// </remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool IsSuccessful([NotNullWhen(true)] out T? data)
    {
        data = Data;
        return Successful;
    }
    /// <summary>
    /// Disposes <see cref="Memory"/>, and so returns it to the pool.
    /// </summary>
    public void Dispose()
    {
        Memory?.Dispose();
        if (Data is not null)
            VTSPool.Global.Return(Data);
    }
}