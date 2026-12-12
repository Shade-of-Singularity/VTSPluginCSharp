using VTSPlugin.Pooling;

namespace VTSPlugin;

/// <summary>
/// Interface contract for all possible request handlers for serializing and sending packets.
/// </summary>
public interface IVTSRequestSerializer : IVTSPoolable
{
    /// <summary>
    /// Whether <see cref="InvokeAndReturn"/> can be dispatched with <see cref="IVTSDispatcher"/>.
    /// </summary>
    /// <remarks>
    /// When set to <see langword="false"/>, or when caller is missing <see cref="IVTSDispatcher"/> -
    ///  <see cref="InvokeAndReturn"/> will run right after <see cref="Serialize"/> on the same thread.
    /// </remarks>
    bool AllowDispatching { get; }
    /// <summary>
    /// Serializes the data into a <paramref name="writer"/>.
    /// </summary>
    /// <remarks>
    /// If this method throws - caller is expected to automatically use <see cref="SetError(Exception?)"/> to report the exception.
    /// </remarks>
    /// <exception cref="Exception">Literally any serialization exception.</exception>
    /// <param name="writer">An empty UTF8 Json writer.</param>
    void Serialize();
    /// <summary>
    /// Sets request of the serialization to an error.
    /// </summary>
    void SetError(Exception? exception);
    /// <summary>
    /// Marks serialization as successful. 
    /// </summary>
    /// Note: might be removed, as the callback is set by <see cref="Serialize"/> method itself.
    void SetSuccess();
    /// <summary>
    /// Provides all consumers with a packet, and disposes used resources.
    /// </summary>
    void InvokeAndReturn();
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