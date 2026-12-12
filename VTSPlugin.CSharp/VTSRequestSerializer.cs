using System.Text.Json;
using VTSPlugin.Pooling;

namespace VTSPlugin;

/// <inheritdoc cref="VTSStatefulRequestSerializer{TState, THeader, TData}"/>
public sealed class VTSRequestSerializer<THeader> : IVTSRequestSerializer, IVTSPoolable
    where THeader : struct, IEquatable<THeader>, IVTSJsonSerializableHeader, IDisposable
{
    public VTSSerializationSuccessEventHandler<THeader>? OnSuccess { get; set; }
    public VTSSerializationErrorEventHandler<THeader>? OnError { get; set; }
    public THeader Header { get; set; }

    // Serialization:
    bool ShouldError;
    Exception? Exception;
    readonly Utf8JsonWriter JsonWriter;
    readonly MemoryBufferWriter<byte> Buffer = new(MemoryBufferWriterOptions.ClearOnClear);
    public VTSRequestSerializer() => JsonWriter = new(Buffer, VTSAPI.JsonWriterOptions);
    public void Serialize()
    {
        JsonWriter.Reset();
        Header.SerializeStartPacket(JsonWriter, false);
        Header.SerializeEndPacket(JsonWriter, false);
    }

    public void SetError(Exception? exception)
    {
        ShouldError = true;
        Exception = exception;
    }

    public void SetSuccess() => ShouldError = false;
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
        OnSuccess = null;
        OnError = null;
        Header = default;
        ShouldError = false;
        Exception = default;
        JsonWriter.Reset();
    }
}
