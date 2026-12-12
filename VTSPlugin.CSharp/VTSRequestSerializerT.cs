using System.Text.Json;
using VTSPlugin.Pooling;

namespace VTSPlugin;

/// <inheritdoc cref="VTSRequestSerializer{THeader, TData}"/>
public sealed class VTSRequestSerializer<THeader, TData> : IVTSRequestSerializer, IVTSPoolable
    where THeader : struct, IEquatable<THeader>, IVTSJsonSerializableHeader, IDisposable
    where TData : IEquatable<TData>, IVTSJsonSerializable, IDisposable
{
    public VTSSerializationSuccessEventHandler<THeader>? OnSuccess { get; set; }
    public VTSSerializationErrorEventHandler<THeader>? OnError { get; set; }
    public THeader Header { get; set; }

    // Serialization:
    TData? Data;
    bool HasData;
    bool ShouldError;
    Exception? Exception;
    readonly Utf8JsonWriter JsonWriter;
    readonly MemoryBufferWriter<byte> Buffer = new(MemoryBufferWriterOptions.ClearOnClear);
    public VTSRequestSerializer() => JsonWriter = new(Buffer, VTSAPI.JsonWriterOptions);
    public void Setup<Y>(scoped in Y? data) where Y : class, TData
    {
        Data = data;
        HasData = data is not null;
    }

    public void Setup(bool hasData, scoped in TData? data)
    {
        Data = data;
        HasData = hasData && data is not null;
    }

    public void Serialize()
    {
        JsonWriter.Reset();
        bool hasData = HasData;

        Header.SerializeStartPacket(JsonWriter, hasData);
        if (hasData)
        {
            Data!.Serialize(JsonWriter);
            Data.Dispose();
            Data = default;
            HasData = false;
        }
        Header.SerializeEndPacket(JsonWriter, hasData);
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

        // TODO: Review exception handling architecture.
        if (ShouldError)
        {
            try
            {
                OnError?.Invoke(ref header, Exception);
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
                OnSuccess?.Invoke(ref header, Buffer.WrittenSpan);
            }
            catch (Exception exception) // Tries to report the exception to the handler.
            {
                OnError?.Invoke(ref header, exception);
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
        OnSuccess = null;
        OnError = null;
        Header = default;
        ShouldError = false;
        Exception = default;
        JsonWriter.Reset();
    }
}
