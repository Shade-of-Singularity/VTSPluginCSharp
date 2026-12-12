using System.Text.Json;
using VTSPlugin.Pooling;

namespace VTSPlugin;

/// <summary>
/// Poolable packet serializer which can be used to schedule serialization on a background thread.
/// </summary>
/// <remarks>
/// For single-threaded processes, this abstract should be avoided, since it adds indirection.
/// However, at the moment it's not supported. You will get it in v1.0 stable release though.
/// Until then, I assume the performance will be comparable to raw <see cref="JsonSerializer"/> usage on a class.
/// </remarks>
/// <typeparam name="TState">State to carry for serialization.</typeparam>
/// <typeparam name="THeader">Header of a request to use.</typeparam>
/// <typeparam name="TData">Data of the header</typeparam>
public sealed class VTSStatefulRequestSerializer<TState, THeader, TData> : IVTSRequestSerializer, IVTSPoolable
    where THeader : struct, IEquatable<THeader>, IVTSJsonSerializableHeader, IDisposable
    where TData : IEquatable<TData>, IVTSJsonSerializable, IDisposable
{
    public VTSStatefulSerializationSuccessEventHandler<TState, THeader>? OnSuccess { get; set; }
    public VTSStatefulSerializationErrorEventHandler<TState, THeader>? OnError { get; set; }
    public THeader Header { get; set; }
    public TState? State { get; set; }

    // Serialization:
    TData? Data;
    bool HasData;
    bool ShouldError;
    Exception? Exception;
    readonly Utf8JsonWriter JsonWriter;
    readonly MemoryBufferWriter<byte> Buffer = new(MemoryBufferWriterOptions.ClearOnClear);
    public VTSStatefulRequestSerializer() => JsonWriter = new(Buffer, VTSAPI.JsonWriterOptions);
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
        var state = State ?? throw new ArgumentException($"State was not provided to {nameof(VTSStatefulRequestSerializer<,,>)}");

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
        OnSuccess = null;
        OnError = null;
        State = default;
        Header = default;
        ShouldError = false;
        Exception = default;
        JsonWriter.Reset();
    }
}