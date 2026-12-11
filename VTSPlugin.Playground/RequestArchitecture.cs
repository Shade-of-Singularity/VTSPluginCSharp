//using System.Buffers;
//using System.Collections.Concurrent;
//using System.Text.Json;
//using VTSPlugin.Parsing;

//namespace VTSPlugin.Playground;

//public readonly struct PooledArray<T>(ArrayPool<T> pool, T[] array, int count) : IDisposable
//{
//    static readonly bool ClearArrayOnReturn = !typeof(T).IsValueType;
//    public Span<T> Span => new(array, 0, count);
//    public void Dispose() => pool.Return(array, ClearArrayOnReturn);
//}

//public interface IVTSRequestSender
//{
//    ErrorID Send(VTSPacketData packet, IVTSResponseHandler handler);
//}

//public abstract class AbstractVTSRequestProcessor : IVTSRequestSender
//{
//    /// <param name="utf8json">VTubeStudio's raw packet, usually in UTF8 Json format.</param>
//    public abstract void Handle(ref readonly PooledArray<byte> utf8json);
//    public abstract ErrorID Send(VTSPacketData packet, IVTSResponseHandler handler);
//}

//public sealed class VTSRequestProcessor : AbstractVTSRequestProcessor
//{
//    readonly ConcurrentDictionary<ulong, IVTSResponseHandler> Handlers = new();
//    ulong NextRequestID;

//    public override bool TrySend(VTSPacketData packet, IVTSResponseHandler handler)
//    {
//        const int Repeats = 100000;
//        for (int i = 0; i < Repeats; i++)
//        {
//            ulong requestID = Interlocked.Increment(ref NextRequestID);
//            if (Handlers.TryAdd(requestID, handler))
//            {
//                return trie;
//            }
//        }

//        return ErrorID.ClientSideException;
//    }

//    public override void Handle(ref readonly PooledArray<byte> utf8json)
//    {
//        VTSStackResponseHeader response = new(utf8json.Span);

//        ulong requestID = Base64.ToULong(response.RequestID);
//        if (Handlers.TryRemove(requestID, out IVTSResponseHandler? handler))
//        {
//            // Handle request.
//            handler.TargetType
//        }
//    }
//}

//public sealed class VTSService
//{
//    public Func<AbstractVTSRequestProcessor> RequestProcessorFactory = static () => new VTSRequestProcessor();
//}
///*
//"apiName": "VTubeStudioPublicAPI",
//	"apiVersion": "1.0",
//	"timestamp": 1625405710728,
//	"requestID": "SomeID",
//	"messageType": "VTSFolderInfoResponse",
//	"data": {
//		"models": "Live2DModels",
//		"backgrounds": "Backgrounds",
//		"items": "Items",
//		"config": "Config",
//		"logs": "Logs",
//		"backup": "Backup"
//	} 
//*/