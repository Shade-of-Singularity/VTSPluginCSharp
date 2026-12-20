using System.Runtime.CompilerServices;
using System.Text.Json;
using VTSPlugin.Pooling;

namespace VTSPlugin;

/// <inheritdoc cref="VTSRequestSerializer{THeader, TData}"/>
public sealed class VTSRequestSerializer<THeader> : IVTSRequestSerializer, IVTSPoolable
    where THeader : struct, IEquatable<THeader>, IVTSJsonSerializableHeader, IDisposable
{
    /// <summary>
    /// Socket, used to send the serialized data.
    /// </summary>
    public IVTSSocket? Socket { get; set; }
    /// <summary>
    /// Header type which this request should have.
    /// </summary>
    public THeader Header { get; set; }

    // Serialization:
    readonly Utf8JsonWriter JsonWriter;
    readonly PoolableArrayBufferWriter<byte> Buffer = new();

    /// <summary>
    /// Default .ctor.
    /// </summary>
    public VTSRequestSerializer() => JsonWriter = new(Buffer, VTSAPI.JsonWriterOptions);

    /// <inheritdoc/>
    public void Serialize()
    {
        var socket = Socket ?? throw new ArgumentNullException(nameof(Socket), "Socket was not provided to request serializer!");

        JsonWriter.Reset();
        Header.SerializeStartPacket(JsonWriter, false);
        Header.SerializeEndPacket(JsonWriter, false);

        socket.Send(Buffer.WrittenSpan);
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Return() => VTSPool.Return(this);

    /// <inheritdoc/>
    public void Reset()
    {
        Buffer.Dispose();
        JsonWriter.Reset();
        Socket = default;
        Header = default;
    }
}
