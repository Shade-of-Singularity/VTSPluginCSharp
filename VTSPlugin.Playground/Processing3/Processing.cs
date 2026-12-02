using Cysharp.Threading.Tasks;
using System.Buffers;
using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using VTSPlugin.Packing;
using VTSPlugin.Pooling;

namespace VTSPlugin.Playground.Processing3;

internal delegate void VTSSocketPacketEventHandler(IMemoryOwner<byte> utf8json);
internal interface IVTSSocket
{
    event VTSSocketPacketEventHandler OnPacketReceived;
}

internal interface IVTSDispatcher
{
    /// <summary>
    /// Dispatches <paramref name="action"/> to execute on a main thread.
    /// </summary>
    /// <remarks>
    /// Dispatch operation should guaranee ordering in all environments.
    /// </remarks>
    void Dispatch(Action action);
    /// <summary>
    /// Dispatches <paramref name="action"/> to execute on a main thread.
    /// </summary>
    /// <remarks>
    /// Dispatch operation should guaranee ordering in all environments.
    /// </remarks>
    void Dispatch<TState>(Action<TState> action, TState state) where TState : class;
}

// 1. IVTSDiscoveryService will manage end-points.
// 2. Managed end-points are notified of changes. Optionally via a dispatcher.
internal delegate void VTSAPIStateBroadcastEventHandler(VTSMemoryAPIStateBroadcast state);
internal interface IVTSDiscoveryService
{
    event VTSAPIStateBroadcastEventHandler? OnBroadcast;
    ObservableCollection<VTSEndPoint> EndPoints { get; }
    IVTSDispatcher? Dispatcher { get; } // Set via .ctor.
    IMemoryOwner<VTSEndPoint> GetEndPoints();
    void GetEndPoints(List<VTSEndPoint> endPoints);
}

internal sealed class VTSDiscoveryService : IVTSDiscoveryService
{
    public event VTSAPIStateBroadcastEventHandler? OnBroadcast;
    public ObservableCollection<VTSEndPoint> EndPoints { get; } = [];
    public IVTSDispatcher? Dispatcher { get; }
    readonly object Lock = new();
    readonly List<VTSMemoryAPIStateBroadcast> Broadcasts = [];

    public IMemoryOwner<VTSEndPoint> GetEndPoints()
    {
        IMemoryOwner<VTSEndPoint> instance;
        lock (Lock)
        {
            int head = 0;
            instance = MemoryPool<VTSEndPoint>.Shared.Rent(EndPoints.Count);
            var span = instance.Memory.Span;
            foreach (VTSEndPoint ep in EndPoints)
                span[head++] = ep;
        }

        return instance;
    }

    public void GetEndPoints(List<VTSEndPoint> endPoints)
    {
        lock (Lock)
        {
            endPoints.Clear();
            endPoints.EnsureCapacity(EndPoints.Count);
            foreach (VTSEndPoint ep in EndPoints)
                endPoints.Add(ep);
        }
    }

    private void Receive()
    {
        byte[] datagram = VTSAPI.Encoding.GetBytes("""{"active":false}""");

        // Socket implementation here.
        var memory = MemoryPool<byte>.Shared.Rent(datagram.Length);
        datagram.CopyTo(memory.Memory);

        // Imagine 5 different datagrams,
        Broadcasts.Clear();
        HandleDatagram(memory);
        HandleDatagram(memory);
        HandleDatagram(memory);
        HandleDatagram(memory);
        HandleDatagram(memory);
        // No more datagrams in this tick.

        // Updates end points with state data.
        lock (EndPoints)
        {
            foreach (var state in Broadcasts)
            {
                try
                {
                    foreach (var ep in EndPoints)
                    {
                        // Note: might throw if any parameter callbacks throws as well.
                        if (ep.TrySet(state))
                        {
                            ep.KeepAlive();
                            break;
                        }
                    }
                }
                catch (Exception ex)
                {
                    IVTSLogger.Default.LogException(ex);
                }
            }
        }
    }

    public void Tick()
    {
        lock (EndPoints)
        {
            foreach (var ep in EndPoints)
            {
                // TODO: Timeout the connection.
                // Note: If we can avoid relying on IVTSTickService here - that would be nice.
            }
        }
    }

    private void HandleDatagram(IMemoryOwner<byte> datagram)
    {
        VTSMemoryAPIStateBroadcast broadcast = new(datagram, datagram.Memory);
        Broadcasts.Clear();
        Broadcasts.Add(broadcast);
    }
}

internal sealed class VTSEndPoint(string instanceID)
#if NOTIFY_CHANGES
    : System.ComponentModel.INotifyPropertyChanged
#endif
{
    public event Action<int>? OnPortChanged;
    public event Action<bool>? OnActiveChanged;
    public event Action<string>? OnWindowTitleChanged;

    public int Port
    {
        get;
        set
        {
            if (field != value)
            {
                field = value;
                OnPortChanged?.Invoke(value);
            }
        }
    }
    public bool Active
    {
        get;
        set
        {
            if (field != value)
            {
                field = value;
                OnActiveChanged?.Invoke(value);
            }
        }
    }
    public string InstanceID { get; } = instanceID;
    public string WindowTitle
    {
        get;
        set
        {
            if (field != value)
            {
                field = value;
                OnWindowTitleChanged?.Invoke(value);
            }
        }
    } = string.Empty;

    private IMemoryOwner<byte>? LastMemory;
    private ReadOnlyMemory<byte> InstanceIDMemory;
    private ReadOnlyMemory<byte> WindowTitleMemory;

    public static VTSEndPoint From(VTSMemoryAPIStateBroadcast state)
    {
        string id = VTSAPI.Encoding.GetString(state.InstanceID.Span);
        string title = VTSAPI.Encoding.GetString(state.WindowTitle.Span);
        return new(id)
        {
            Port = state.Port,
            Active = state.Active,
            WindowTitle = title,
            LastMemory = state.MemoryOwner,
            InstanceIDMemory = state.InstanceID,
            WindowTitleMemory = state.WindowTitle,
        };
    }

    /// <remarks>
    /// Assume that memory, used for <paramref name="state"/>, is disposed immediately after call!
    /// </remarks>
    public void Set(VTSMemoryAPIStateBroadcast state)
    {
        // Using state uses old memory segment + loads-in all value types in memory at once.
        if (!InstanceIDMemory.Span.SequenceEqual(state.InstanceID.Span))
        {
            throw new ArgumentException($"{nameof(state)} contains an {nameof(InstanceID)}, different from EndPoint's {nameof(InstanceID)}!");
        }

        SetInternal(state);
    }

    /// <remarks>
    /// Assume that memory, used for <paramref name="state"/>, is disposed immediately after call!
    /// </remarks>
    /// <returns>Whether the state was modified or not.</returns>
    public bool TrySet(VTSMemoryAPIStateBroadcast state)
    {
        // Using state uses old memory segment + loads-in all value types in memory at once.
        if (!InstanceIDMemory.Span.SequenceEqual(state.InstanceID.Span))
        {
            return false;
        }

        return SetInternal(state);
    }

    bool SetInternal(VTSMemoryAPIStateBroadcast state)
    {
        if (!WindowTitleMemory.Span.SequenceEqual(state.WindowTitle.Span)) // Checks values, relying on memory first.
        {
            LastMemory?.Dispose();
            LastMemory = state.MemoryOwner;

            // InstanceID match here, so no need to replace it.
            WindowTitleMemory = state.WindowTitle;
            WindowTitle = VTSAPI.Encoding.GetString(state.WindowTitle.Span);
            Active = state.Active;
            Port = state.Port;
            return true;
        }
        else if (Active != state.Active || Port != state.Port)
        {
            // Regular values don't need a rebuild, so old memory can be reused.
            // However, we need to release the memory of the input state, since we reuse the memory.
            state.Dispose(); // Disposes before setting, so property callback exceptions won't release the instance.

            Active = state.Active;
            Port = state.Port;
            return true;
        }
    }

    public void KeepAlive()
    {
        // TODO: Reset timeout.
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool IsInstanceID(ReadOnlySpan<byte> utf8bytes)
    {
        return utf8bytes.SequenceEqual(InstanceIDMemory.Span);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool IsWindowTitle(ReadOnlySpan<byte> utf8bytes)
    {
        return utf8bytes.SequenceEqual(WindowTitleMemory.Span);
    }
}

internal readonly struct VTSMemoryAPIStateBroadcast
{
    [JsonPropertyName(VTSAPI.JsonPropertyNames.Active)] public bool Active { get; init; }
    [JsonPropertyName(VTSAPI.JsonPropertyNames.Port)] public int Port { get; init; }
    [JsonPropertyName(VTSAPI.JsonPropertyNames.InstanceID)] public ReadOnlyMemory<byte> InstanceID { get; init; }
    [JsonPropertyName(VTSAPI.JsonPropertyNames.WindowTitle)] public ReadOnlyMemory<byte> WindowTitle { get; init; }
    public readonly IMemoryOwner<byte> MemoryOwner;

    public VTSMemoryAPIStateBroadcast(IMemoryOwner<byte> memory, ReadOnlyMemory<byte> utf8json)
    {
        if (memory is null)
            throw new ArgumentNullException(nameof(memory));

        MemoryOwner = memory;
        if (utf8json.IsEmpty) return;

        Utf8JsonReader reader = new(utf8json.Span);
        while (reader.Read())
        {
            if (reader.TokenType != JsonTokenType.PropertyName)
                continue;

            if (reader.ValueTextEquals(VTSAPI.JsonPropertyNames.ActiveBytes))
            {
                reader.Read();
                Active = reader.GetBoolean();
            }
            if (reader.ValueTextEquals(VTSAPI.JsonPropertyNames.PortBytes))
            {
                reader.Read();
                reader.TryGetInt32(out var port);
                Port = port;
            }
            if (reader.ValueTextEquals(VTSAPI.JsonPropertyNames.InstanceIDBytes))
            {
                reader.Read();
                InstanceID = reader.ValueMemory(utf8json);
            }
            if (reader.ValueTextEquals(VTSAPI.JsonPropertyNames.WindowTitleBytes))
            {
                reader.Read();
                WindowTitle = reader.ValueMemory(utf8json);
            }
        }
    }

    public void Dispose() => MemoryOwner?.Dispose();
}

// TODO: Add API for handling/sending packets.
// TODO: Since each connection will have its own processor, consider either exposing a factory function for them,
//  or merging functionality with IVTSConnection and providing a factory for that instead.
internal interface IVTSPacketProcessor
{
    /// <summary>
    /// Whether <see cref="Send"/> and <see cref="Handle"/> operations should schedule processing to a background thread.
    /// </summary>
    bool IsMultithreaded { get; } // Set via .ctor.
    /// <summary>
    /// Optional dispatcher for invoking callbacks on request handlers.
    /// </summary>
    /// <remarks>
    /// If not provided - request handlers will be invoked on a thread, which processed the request.
    /// Depending on <see cref="IsMultithreaded"/> flag, it's either a background thread, or <see cref="IVTSSocket"/>'s thread.
    /// </remarks>
    IVTSDispatcher? Dispatcher { get; } // Set via .ctor.

    // TODO: Review and allow threading of the send operations.
    // TODO: Check if message type is the only thing that should be different here.
    /// <summary>
    /// Sends <paramref name="data"/> using a standard VTS Request packet format.
    /// </summary>
    void Send<TData>(string messageType, TData data, IVTSResultHandler handler, TimeSpan timeout) where TData : IVTSPoolable;
    /// <summary>
    /// Deserializes a UTF8 Json <paramref name="packet"/>, and invokes a request handler associated with it.
    /// </summary>
    /// <param name="packet">UTF8 Json packet.</param>
    void Handle(IMemoryOwner<byte> packet);
}

internal readonly struct MemoryErrorMessage(string? message, ReadOnlyMemory<byte> utf8)
{
    private readonly string? message = message;
    private readonly ReadOnlyMemory<byte> utf8 = utf8;
    public readonly override string ToString() => message ?? Encoding.UTF8.GetString(utf8.Span);
    public static implicit operator MemoryErrorMessage(ReadOnlyMemory<byte> utf8) => new(default, utf8);
    public static implicit operator MemoryErrorMessage(string message) => new(message, ReadOnlyMemory<byte>.Empty);
    public static implicit operator ErrorMessage(MemoryErrorMessage m) => new(m.message, m.utf8.Span);
}

internal interface IVTSResultHandler : IVTSPoolable
{
    /// <summary>
    /// Provides handler with information about a specific packet, and describes its location in memory.
    /// </summary>
    /// <param name="packet">Memory describing the entire packet.</param>
    /// <param name="jsonData">Memory covering UTF8 encoded Data field of a packet, if any.</param>
    void SetPacket(IMemoryOwner<byte> packet, ReadOnlyMemory<byte> jsonData);
    /// <summary>
    /// Deserializes packet data, previously provided with <see cref="SetPacket(IMemoryOwner{byte}, ReadOnlyMemory{byte})"/>.
    /// </summary>
    /// <exception cref="Exception">
    /// Any exception thrown by <see cref="Utf8JsonReader"/> exceptions in <see cref="Deserializer"/>.
    /// </exception>
    void Deserialize();
    /// <remarks>
    /// Standardized, so exceptions in <see cref="Deserialize"/> can be reported by a caller as <see cref="ErrorID.DeserializationException"/>.
    /// </remarks>
    void SetError(ErrorID errorID, MemoryErrorMessage errorMessage);
    /// <summary>
    /// Sets result to a default result.
    /// </summary>
    void SetSuccess();
    /// <summary>
    /// Fires success/error callbacks based on inputs.
    /// </summary>
    /// <remarks>
    /// Returns instance to <see cref="VTSPool.Global"/> immediately after a call.
    /// </remarks>
    void InvokeAndReturn();
}

internal delegate TData VTSDataDeserializer<TData>(ReadOnlyMemory<byte> utf8json);
internal delegate void VTSErrorResultEventHandler<TState>(TState state, ErrorID errorID, ErrorMessage message);
internal delegate void VTSSuccessResultEventHandler<TState, TData>(TState state, bool hasData, scoped ref readonly TData data);
internal sealed class VTSResultHandler<TState, TData> : IVTSResultHandler where TData : struct
{
    public VTSDataDeserializer<TData>? Deserializer { get; set; }
    public VTSErrorResultEventHandler<TState>? OnError { get; set; }
    public VTSSuccessResultEventHandler<TState, TData>? OnSuccess { get; set; }
    public TState? State { get; set; }

    // Deserialization:
    private TData Data;
    private bool HasData;
    private ErrorID ErrorID;
    private MemoryErrorMessage ErrorMessage;
    private IMemoryOwner<byte>? Packet;
    private ReadOnlyMemory<byte> JsonData;

    public void SetPacket(IMemoryOwner<byte> packet, ReadOnlyMemory<byte> jsonData)
    {
        if (packet is null)
            throw new ArgumentNullException(nameof(packet));

        Packet = packet;
        JsonData = jsonData;
    }

    public void Deserialize()
    {
        if (Deserializer is null)
            throw new ArgumentNullException(nameof(Deserializer));

        var data = JsonData;
        if (data.IsEmpty)
        {
            SetSuccess();
            return;
        }

        // Errors here have to be handled by the caller (usually IVTSPacketProcessor).
        // This is because IVTSProcessor will also have a logger attached to it.
        SetSuccess(Deserializer(data));
    }

    public void SetError(ErrorID errorID, MemoryErrorMessage errorMessage)
    {
        Data = default;
        HasData = false;
        ErrorID = errorID;
        ErrorMessage = errorMessage;
    }

    public void SetSuccess()
    {
        Data = default;
        HasData = false;
        ErrorID = ErrorID.None;
        ErrorMessage = default;
    }

    public void SetSuccess(TData data)
    {
        Data = data;
        HasData = true;
        ErrorID = ErrorID.None;
        ErrorMessage = default;
    }

    public void InvokeAndReturn()
    {
        if (Packet is null)
            throw new InvalidOperationException($"Result handler ({GetType().Name}) doesn't contain a packet!");

        var onSuccess = OnSuccess;
        var onError = OnError;
        var data = Data;
        var hasData = HasData;
        var errorID = ErrorID;
        var errorMessage = ErrorMessage;
        var state = State ?? throw new InvalidOperationException($"{nameof(State)} was not provided!");
        VTSPool.Global.Return(this); // Returns and resets before any exceptions can be thrown.

        if (errorID == ErrorID.None)
        {
            onSuccess?.Invoke(state, hasData, in data);
        }
        else
        {
            onError?.Invoke(state, errorID, errorMessage);
        }
    }

    public void Reset()
    {
        Deserializer = null;
        OnSuccess = null;
        OnError = null;
        Data = default;
        HasData = default;
        State = default;
        ErrorID = ErrorID.None;
        ErrorMessage = default;
        Packet?.Dispose();
        Packet = default;
        JsonData = default;
    }
}

public sealed class VTSExampleRequest : IVTSPoolable
{
    [JsonPropertyName(JsonPropertyNames.Identifier)] public string? Identifier { get; set; }
    public void Reset() => Identifier = default;
    public static class JsonPropertyNames
    {
        public const string Identifier = "identifier";
        public static readonly ReadOnlyMemory<byte> IdentifierBytes = Encoding.UTF8.GetBytes(Identifier);
    }
}

internal readonly struct VTSStackExampleResponse
{
    [JsonPropertyName(VTSExampleResponse.JsonPropertyNames.Flag)] public bool Flag { get; init; }
    [JsonPropertyName(VTSExampleResponse.JsonPropertyNames.Float)] public float Float { get; init; }
    [JsonPropertyName(VTSExampleResponse.JsonPropertyNames.String)] public string? String { get; init; }
    public VTSStackExampleResponse(ReadOnlySpan<byte> utf8json)
    {
        if (utf8json.IsEmpty) return;

        Utf8JsonReader reader = new(utf8json);
        while (reader.Read())
        {
            if (reader.TokenType != JsonTokenType.PropertyName)
                continue;

            if (reader.ValueTextEquals(VTSExampleResponse.JsonPropertyNames.FlagBytes.Span))
            {
                reader.Read();
                Flag = reader.GetBoolean();
            }
            if (reader.ValueTextEquals(VTSExampleResponse.JsonPropertyNames.FloatBytes.Span))
            {
                reader.Read();
                Float = reader.GetSingle();
            }
            if (reader.ValueTextEquals(VTSExampleResponse.JsonPropertyNames.StringBytes.Span))
            {
                reader.Read();
                String = reader.GetString();
            }
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public VTSExampleResponse Rent() => CopyTo(VTSPool.Global.Rent<VTSExampleResponse>());

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public VTSExampleResponse Preserve() => CopyTo(new());
    public VTSExampleResponse CopyTo(VTSExampleResponse data)
    {
        data.Flag = Flag;
        data.Float = Float;
        data.String = String;
        return data;
    }
}

internal sealed class VTSExampleResponse : IVTSPoolable
{
    [JsonPropertyName(JsonPropertyNames.Flag)] public bool Flag { get; set; }
    [JsonPropertyName(JsonPropertyNames.Float)] public float Float { get; set; }
    [JsonPropertyName(JsonPropertyNames.String)] public string? String { get; set; }
    public void Reset()
    {
        Flag = default;
        Float = default;
        String = default;
    }

    public static class JsonPropertyNames
    {
        public const string Flag = "flag";
        public const string Float = "float";
        public const string String = "string";
        public static readonly ReadOnlyMemory<byte> FlagBytes = VTSAPI.Encoding.GetBytes(Flag);
        public static readonly ReadOnlyMemory<byte> FloatBytes = VTSAPI.Encoding.GetBytes(Float);
        public static readonly ReadOnlyMemory<byte> StringBytes = VTSAPI.Encoding.GetBytes(String);
    }
}

// TODO: Make a memory variation for Request(?) and ErrorData headers.
internal readonly ref struct VTSMemoryResponseHeader
{
    public ReadOnlyMemory<byte> APIName { get; init; }
    public ReadOnlyMemory<byte> APIVersion { get; init; }
    public ReadOnlyMemory<byte> Timestamp { get; init; }
    public ReadOnlyMemory<byte> RequestID { get; init; }
    public ReadOnlyMemory<byte> MessageType { get; init; }
    public ReadOnlyMemory<byte> Data { get; init; }
    public VTSMemoryResponseHeader(ReadOnlyMemory<byte> memory)
    {
        if (memory.IsEmpty) return;

        Utf8JsonReader reader = new(memory.Span, VTSAPI.JsonReaderOptions);
        while (reader.Read())
        {
            if (reader.TokenType == JsonTokenType.PropertyName)
            {
                var name = reader.ValueSpan;
                if (name.SequenceEqual(VTSAPI.JsonPropertyNames.APINameBytes))
                {
                    reader.Read();
                    APIName = reader.ValueMemory(memory);
                }
                else if (name.SequenceEqual(VTSAPI.JsonPropertyNames.APIVersionBytes))
                {
                    reader.Read();
                    APIVersion = reader.ValueMemory(memory);
                }
                else if (name.SequenceEqual(VTSAPI.JsonPropertyNames.TimestampBytes))
                {
                    reader.Read();
                    Timestamp = reader.ValueMemory(memory);
                }
                else if (name.SequenceEqual(VTSAPI.JsonPropertyNames.RequestIDBytes))
                {
                    reader.Read();
                    RequestID = reader.ValueMemory(memory);
                }
                else if (name.SequenceEqual(VTSAPI.JsonPropertyNames.MessageTypeBytes))
                {
                    reader.Read();
                    MessageType = reader.ValueMemory(memory);
                }
                else if (name.SequenceEqual(VTSAPI.JsonPropertyNames.DataBytes))
                {
                    reader.Read();
                    Data = reader.ObjectMemory(memory);
                }
            }
        }
    }
}

internal static class Compose
{
    static readonly IVTSSocket Socket = default!;
    static readonly IVTSPacketProcessor Processor = default!;
    static IVTSResultHandler ResultHandler = default!;

    public static void Main()
    {
        Socket.OnPacketReceived += static packet =>
        {
            Processor.Handle(packet);
            HandlePacket(packet); // Replicates Processor itself.
        };

        ExampleRequest(42, identifier: "You should play UNBEATABLE",
            static (state, hasData, scoped ref readonly data) =>
            {
                if (hasData)
                {
                    var persistent = data.Preserve();
                    IVTSLogger.Default.LogInfo($"String: {data.String}");
                }
            },
            static (state, id, message) => IVTSLogger.Default.LogError($"State: {state}. ErrorID #{id}: {message.ToString()}"));
    }

    public static void ExampleRequest<TState>(
        TState state, string identifier,
        VTSSuccessResultEventHandler<TState, VTSStackExampleResponse>? onSuccess,
        VTSErrorResultEventHandler<TState> onError)
    {
        var handler = VTSPool.Global.Rent<VTSResultHandler<TState, VTSStackExampleResponse>>();
        handler.Deserializer = static (memory) => new(memory.Span);
        handler.OnSuccess = onSuccess;
        handler.OnError = onError;
        handler.State = state;

        var data = VTSPool.Global.Rent<VTSExampleRequest>();
        data.Identifier = identifier;
        Processor.Send(data, handler, Timeout.InfiniteTimeSpan);

        // TODO: Store in processor itself.
        ResultHandler = handler;
    }

    /// Note: Replicates <see cref="IVTSPacketProcessor.Handle(IMemoryOwner{byte})"/>
    static void HandlePacket(IMemoryOwner<byte> packet)
    {
        VTSMemoryResponseHeader header = new(packet.Memory);
        IVTSResultHandler handler = GetHandler(Base64.ToULong(header.RequestID.Span));
        handler.SetPacket(packet, header.Data);

        if (Processor.Singlethreaded)
        {
            DeserializeProcess(handler);
        }
        else
        {
            UniTask.Run(static state => DeserializeProcess((IVTSResultHandler)state), handler);
        }
    }

    static void DeserializeProcess(IVTSResultHandler handler)
    {
        try { handler.Deserialize(); }
        catch (Exception ex)
        {
            IVTSLogger.Default.LogException(ex);
            handler.SetError(ErrorID.DeserializationException, ex.Message);
        }

        try
        {
            handler.InvokeAndReturn(); // Duplicated call, so we reuse the same try-catch block.
        }
        catch (Exception ex)
        {
            IVTSLogger.Default.LogException(ex);
        }
    }

    static IVTSResultHandler GetHandler(ulong requestID)
    {
        _ = requestID;
        return ResultHandler;
    }
}