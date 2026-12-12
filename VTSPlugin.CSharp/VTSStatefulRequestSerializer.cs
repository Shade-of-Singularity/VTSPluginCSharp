using System.Text.Json;
using VTSPlugin.Pooling;

namespace VTSPlugin;

/// <inheritdoc cref="VTSStatefulRequestSerializer{TState, THeader, TData}"/>
public sealed class VTSStatefulRequestSerializer<TState, THeader> : IVTSRequestSerializer, IVTSPoolable
    where THeader : struct, IEquatable<THeader>, IVTSJsonSerializableHeader, IDisposable
{
    public VTSStatefulSerializationSuccessEventHandler<TState, THeader>? OnSuccess { get; set; }
    public VTSStatefulSerializationErrorEventHandler<TState, THeader>? OnError { get; set; }
    public THeader Header { get; set; }
    public TState? State { get; set; }

    // Serialization:
    bool ShouldError;
    Exception? Exception;
    readonly Utf8JsonWriter JsonWriter;
    readonly MemoryBufferWriter<byte> Buffer = new(MemoryBufferWriterOptions.ClearOnClear);
    public VTSStatefulRequestSerializer() => JsonWriter = new(Buffer, VTSAPI.JsonWriterOptions);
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
        var state = State ?? throw new ArgumentException($"State was not provided to {nameof(VTSRequestSerializer<,>)}");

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
        OnSuccess = null;
        OnError = null;
        State = default;
        Header = default;
        ShouldError = false;
        Exception = default;
        JsonWriter.Reset();
    }
}
