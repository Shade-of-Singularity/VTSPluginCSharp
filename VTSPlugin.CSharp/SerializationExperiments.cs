using Cysharp.Threading.Tasks;

namespace VTSPlugin;

public static class SerializationExperiments
{
    // Pipeline:
    // 1. User prepares the payload.
    // 2. Payload is set in a serializer.
    // 3. Serializer receives RequestID.
    static IVTSConnection Connection { get; set; } = null!;

    static async UniTaskVoid Main()
    {
        //using var result = await Connection.RequestAPIState();
        //if (result.HasData)
        //{

        //}
        //else
        //{

        //}
    }

}

//public sealed class VTSRequestHandler<TData> : IVTSRequestSerializer where TData : IVTSJsonSerializable
//{
//    public IVTSSocket? Socket { get; set; }
//    public IVTSRequestProcessor? Processor { get; set; }

//    // Serialization:
//    TData? Data;
//    bool HasData;
//    public void SetData<Y>(Y? data) where Y : class, TData
//    {
//        Data = data;
//        HasData = data is not null;
//    }
//    public void SetData(bool hasData, TData data)
//    {
//        Data = data;
//        HasData = hasData && data is not null;
//    }

//    public void SerializeAndReturn(scoped ref readonly VTSMemoryRequestHeader header, Utf8JsonWriter writer)
//    {
//        header.Begin(writer);
//        if (HasData)
//            Data!.Serialize(writer);
//        header.End(writer);
//    }

//    public void Reset()
//    {
//        Socket = null;
//        Processor = null;
//        Data = default;
//        HasData = default;
//    }
//}

//public sealed class VTSRequestHandler : IVTSRequestSerializer
//{
//    public IVTSSocket? Socket { get; set; }
//    public IVTSRequestProcessor? Processor { get; set; }
//    public void SerializeAndReturn(scoped ref readonly VTSMemoryRequestHeader header, Utf8JsonWriter writer)
//    {
//        header.Begin(writer);
//        header.End(writer);
//    }

//    public void Reset()
//    {
//        Socket = null;
//        Processor = null;
//    }
//}