using System.Text.Json;

namespace VTSPlugin;

/// <summary>
/// Sends and processes requests.
/// </summary>
/// <remarks>
/// Needs call dispatching when accessing from multiple threads!
/// Consider using <see cref="ConcurrentVTSRequestProcessor"/> if it's an issue.
/// </remarks>
//public sealed class VTSRequestProcessor : IVTSRequestProcessor
//{
//    public IOldVTSPacketSerializer Serializer { get; set; } = IOldVTSPacketSerializer.Default;
//    public IVTSSocket? Socket
//    {
//        get;
//        set
//        {
//            if (field != value)
//            {
//                field?.OnStateChanged -= HandleSocketStateChange;
//                field = value;
//                value?.OnStateChanged += HandleSocketStateChange;
//            }
//        }
//    }

//    readonly Dictionary<long, IVTSResponseHandler> Handlers = [];
//    long NextRequestID;

//    private void HandleSocketStateChange(VTSSocketState state)
//    {
//        if (state == VTSSocketState.Disconnected)
//        {
//            // NextRequestID is left untouched in case some old packets arrive after a reconnect.
//            Handlers.Clear();
//        }
//    }

//    [MethodImpl(MethodImplOptions.AggressiveInlining)]
//    public void Handle(VTSPoolableArray<byte> utf8json) => Handle(utf8json.Span);
//    public void Receive(ReadOnlySpan<byte> utf8json)
//    {
//        // Process.
//    }

//    // TODO: Use timeout. Potentially with IVTSTickManager
//    public ErrorID Send<TPacket>(TPacket packet, IVTSResponseHandler handler, TimeSpan timeout) where TPacket : VTSPacket
//    {
//        IVTSSocket? socket = Socket;
//        if (socket is null || socket.State == VTSSocketState.Disconnected)
//        {
//            return ErrorID.Disconnected;
//        }

//        int attempts = 0;
//        long requestID;
//        const int MaxAttempts = 10_000_000;
//        while (true)
//        {
//            if (attempts++ > MaxAttempts)
//                throw new VTSException($"Too many requests! Cannot find a free RequestID within ({MaxAttempts}) of attempts.");

//            requestID = Interlocked.Increment(ref NextRequestID);
//            if (Handlers.TryAdd(requestID, handler))
//                break;
//        }

//        // TODO: Inject serializer at the request creation time.
//        packet.RequestID = Base64.Long(requestID);

//        // TODO: Use poolable ArrayBufferWriters instead.
//        ArrayBufferWriter<byte> buffer = new(256);
//        Utf8JsonWriter writer = new(buffer, VTSAPI.JsonWriterOptions);
//        JsonSerializer.Serialize(writer, packet, VTSAPI.JsonOptions);
//        socket.Send(utf8json: buffer.WrittenSpan);
//        return ErrorID.None;
//    }
//}

//public static class ProcessorUsage
//{
//    public static void Main()
//    {
//        VTSRequestProcessor processor = new();
//        var packet = TestRequest.Rent();
//        var handler = VTSUniTaskAutoResetResponseHandler.Create();
//        ErrorID id = processor.Send(packet, handler, Timeout.InfiniteTimeSpan);
//        if (id == ErrorID.None)
//            ;

//        UniTask.Run()

//        VTSPool.Return(packet);
//    }
//}

//public sealed class ConcurrentVTSRequestProcessor : IVTSRequestProcessor
//{
//    sealed class StateHolder() : Pooling.IVTSPoolable
//    {
//        public ConcurrentVTSRequestProcessor? Processor;
//        public VTSPoolableArray<byte> UTF8Json;
//        public void Reset()
//        {
//            UTF8Json.Dispose();
//            UTF8Json = default;
//            Processor = default;
//        }
//    }

//    public IOldVTSPacketSerializer Serializer { get; set; } = IOldVTSPacketSerializer.Default;
//    public IVTSSocket? Socket
//    {
//        get;
//        set
//        {
//            if (field != value)
//            {
//                throw new NotImplementedException();
//            }
//        }
//    }

//    long NextRequestID;

//    [MethodImpl(MethodImplOptions.AggressiveInlining)]
//    public void Receive(ReadOnlySpan<byte> utf8json) => Handle(VTSPoolableArray.From(utf8json));
//    public void Handle(VTSPoolableArray<byte> utf8json)
//    {
//        var state = VTSPool.Rent<StateHolder>();
//        state.Processor = this;
//        state.UTF8Json = utf8json;
//        UniTask.Run(static (s) =>
//        {
//            StateHolder state = (StateHolder)s;
//            var processor = state.Processor!;

//            VTSStackResponseHeader header = new(state.UTF8Json.Span);
//            if (processor.TryGetRequestHandler(Base64.ToULong(header.RequestID), out var handler))
//            {
//                if (header.MessageType.SequenceEqual(VTSAPI.MessageTypes.APIErrorBytes.Span))
//                {
//                    // It's an API error.
//                    VTSStackErrorData error = new(header.Data);
//                    handler.SetError(error.ErrorID, error.Message ?? string.Empty);
//                }
//                else
//                {
//                    // It's a regular packet.
//                    //handler.SetSuccess(header.Data);
//                }
//            }
//            else if (header.MessageType.EndsWith(VTSAPI.MessageTypes.EventSuffixBytes.Span))
//            {
//                // It's an event.
//                //VTSStackResponseHandler
//            }

//            VTSPool.Return(state); // Also releases byte buffer back to pool.
//        }, state);
//    }

//    bool TryGetRequestHandler(ulong requestID, [NotNullWhen(true)] out IVTSResponseHandler handler)
//    {
//        // TODO: Implement.
//        handler = default!;
//        return true;
//    }

//    //public ErrorID Send(VTSPacket packet, IVTSResponseHandler handler, TimeSpan timeout)
//    //{
//    //    Interlocked.Increment(ref NextRequestID);
//    //    throw new NotImplementedException();
//    //}
//}

//public static class EventHandlingExamples
//{
//    static IVTSRequestSender Sender = default!;
//    public static void Main()
//    {

//    }

//    // Note: We expect that most of the time, no temporary or stack-only arrays will be used to pass-by the strings.
//    public void SubscribeToItemEvent(bool subscribe, ReadOnlySpan<string> itemInstanceIDs, ReadOnlySpan<string> itemFileNames)
//    {
//        var config = VTSPool.Rent<TestVTSECItemEvent>();
//        config.EventName = "ItemEvent";
//        config.Config.ItemInstanceIDs.AddRange(itemInstanceIDs);
//        config.Config.ItemFileNames.AddRange(itemFileNames);
//    }
//}

//public sealed class TestVTSECItemEvent : Pooling.IVTSPoolable
//{
//    [JsonPropertyName("eventName")] public string EventName { get; set; } = "ItemEvent";
//    [JsonPropertyName("config")] public Configuration Config { get; set; } = new();

//    public void Reset()
//    {
//        EventName = string.Empty;
//        Config.ItemInstanceIDs.ClearTrim(64);
//        Config.ItemFileNames.ClearTrim(64);
//    }

//    public readonly struct Configuration()
//    {
//        [JsonPropertyName("itemInstanceIDs")] public List<string> ItemInstanceIDs { get; } = [];
//        [JsonPropertyName("itemFileNames")] public List<string> ItemFileNames { get; } = [];
//    }
//}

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
                if (name.SequenceEqual(VTSAPI.JsonPropertyNames.APINameBytes.Span))
                {
                    reader.Read();
                    APIName = reader.ValueSpan;
                }
                else if (name.SequenceEqual(VTSAPI.JsonPropertyNames.APIVersionBytes.Span))
                {
                    reader.Read();
                    APIVersion = reader.ValueSpan;
                }
                else if (name.SequenceEqual(VTSAPI.JsonPropertyNames.TimestampBytes.Span))
                {
                    reader.Read();
                    Timestamp = reader.ValueSpan;
                }
                else if (name.SequenceEqual(VTSAPI.JsonPropertyNames.RequestIDBytes.Span))
                {
                    reader.Read();
                    RequestID = reader.ValueSpan;
                }
                else if (name.SequenceEqual(VTSAPI.JsonPropertyNames.MessageTypeBytes.Span))
                {
                    reader.Read();
                    MessageType = reader.ValueSpan;
                }
                else if (name.SequenceEqual(VTSAPI.JsonPropertyNames.DataBytes.Span))
                {
                    reader.Read();
                    Data = reader.ValueSpan;
                }
            }
        }
    }
}
