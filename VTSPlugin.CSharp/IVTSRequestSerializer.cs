using System.Text.Json;
using VTSPlugin.Pooling;

namespace VTSPlugin;

/// <summary>
/// Interface contract for all possible request handlers for serializing and sending packets.
/// </summary>
public interface IVTSRequestSerializer : IVTSPoolable
{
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
    /// Note: might be removed, as the callback is set by <see cref="Serialize(Utf8JsonWriter)"/> method itself.
    void SetSuccess();
    /// <summary>
    /// Provides all consumers with a packet, and disposes used resources.
    /// </summary>
    void InvokeAndReturn();
}

public static class SerializationExperiments
{
    // Pipeline:
    // 1. User prepares the payload.
    // 2. Payload is set in a serializer.
    // 3. Serializer receives RequestID.
}

public sealed class VTSRequestSerializer<TState, THeader, TData> : IVTSRequestSerializer, IVTSPoolable
    where THeader : struct, IEquatable<THeader>, IVTSJsonSerializableHeader, IDisposable
    where TData : IEquatable<TData>, IVTSJsonSerializable, IDisposable
{
    public VTSStatefulSerializationSuccessEventHandler<TState, THeader>? OnSuccess { get; set; }
    public VTSStatefulSerializationErrorEventHandler<TState, THeader>? OnError { get; set; }
    public TState? State { get; set; }

    // Serialization:
    TData? Data;
    bool HasData;
    THeader Header;
    bool ShouldError;
    Exception? Exception;
    readonly Utf8JsonWriter JsonWriter;
    readonly MemoryBufferWriter<byte> Buffer = new(MemoryBufferWriterOptions.ClearOnClear);
    public VTSRequestSerializer() => JsonWriter = new(Buffer, VTSAPI.JsonWriterOptions);

    public void Setup<Y>(in THeader header, Y? data) where Y : class, TData
    {
        Data = data;
        Header = header;
        HasData = data is not null;
    }

    public void Setup(in THeader header, bool hasData, TData? data)
    {
        Data = data;
        Header = header;
        HasData = hasData && data is not null;
    }

    public void Serialize()
    {
        JsonWriter.Reset();
        Header.SerializeStartPacket(JsonWriter);
        if (HasData)
        {
            JsonWriter.WritePropertyName(VTSAPI.JsonPropertyNames.DataBytes.Span);
            Data!.Serialize(JsonWriter);
            Data.Dispose();
            HasData = false;
        }
        Header.SerializeEndPacket(JsonWriter);
    }

    public void SetError(Exception? exception)
    {
        ShouldError = true;
        Exception = exception;
        if (HasData)
        {
            Data!.Dispose();
            Data = default;
            HasData = false;
        }
    }

    public void SetSuccess()
    {
        ShouldError = false;
        if (HasData)
        {
            Data!.Dispose();
            Data = default;
            HasData = false;
        }
    }

    public void InvokeAndReturn()
    {
        var header = Header;
        var state = State ?? throw new ArgumentException($"State was not provided to {nameof(VTSRequestSerializer<,,>)}");

        // TODO: Review exception handling architecture.
        if (ShouldError)
        {
            try
            {
                OnError?.Invoke(state, ref header, Exception);
            }
            finally // Allows exception to propagate to the caller.
            {
                Header.Dispose();
                VTSPool.Return(this);
            }
        }
        else
        {
            try
            {
                OnSuccess?.Invoke(state, ref header, Buffer.WrittenSpan);
            }
            catch (Exception exception) // Tries to report the exception to the handler.
            {
                OnError?.Invoke(state, ref header, exception);
            }
            finally
            {
                Header.Dispose();
                VTSPool.Return(this);
            }
        }
    }

    public void Reset()
    {
        if (HasData)
        {
            Data!.Dispose();
            Data = default;
            HasData = false;
        }
        Header = default;
        ShouldError = false;
        Exception = default;
        JsonWriter.Reset();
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