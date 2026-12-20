using System.Runtime.CompilerServices;
using System.Text.Json;
using VTSPlugin.Pooling;

namespace VTSPlugin;

/// <summary>
/// Poolable request packet serializer, which is used to schedule serialization on a background thread.
/// </summary>
/// <remarks>
/// When <see cref="VTSAPI.IsMultithreaded"/> is set to <see langword="false"/>
/// - this class is never used, and serialization happens immediately after the call inlead.
/// </remarks>
/// <typeparam name="THeader">Header of a request to use.</typeparam>
/// <typeparam name="TData">Attached header data, such as JSON <c><![CDATA["data":{}]]></c> or <c><![CDATA["config":{}]]></c> properties.</typeparam>
public sealed class VTSRequestSerializer<THeader, TData> : IVTSRequestSerializer, IVTSPoolable
    where THeader : struct, IEquatable<THeader>, IVTSJsonSerializableHeader, IDisposable
    where TData : IEquatable<TData>, IVTSJsonSerializable, IDisposable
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
    TData? Data;
    bool HasData;
    readonly Utf8JsonWriter JsonWriter;
    readonly PoolableArrayBufferWriter<byte> Buffer = new();

    /// <summary>
    /// Default .ctor.
    /// </summary>
    public VTSRequestSerializer() => JsonWriter = new(Buffer, VTSAPI.JsonWriterOptions);

    /// <summary>
    /// Setups <see langword="class"/>-based <typeparamref name="TData"/> serializer.
    /// </summary>
    /// <remarks>
    /// If <typeparamref name="TData"/> is a <see langword="struct"/> - you can use <see cref="Setup(bool, in TData?)"/> instead.
    /// </remarks>
    public void Setup<Y>(Y? data) where Y : class, TData
    {
        Data = data;
        HasData = data is not null;
    }

    /// <summary>
    /// Setups <see langword="struct"/>-based <typeparamref name="TData"/> serializer.
    /// </summary>
    /// <remarks>
    /// If <typeparamref name="TData"/> is a <see langword="class"/> - you can use <see cref="Setup{Y}(Y)"/> instead.
    /// </remarks>
    public void Setup(bool hasData, scoped in TData? data)
    {
        Data = data;
        HasData = hasData && Data is not null;
    }

    /// <inheritdoc/>
    public void Serialize()
    {
        var socket = Socket ?? throw new ArgumentNullException(nameof(Socket), "Socket was not provided to request serializer!");

        JsonWriter.Reset();
        bool hasData = HasData;

        Header.SerializeStartPacket(JsonWriter, hasData);
        if (hasData)
            Data!.Serialize(JsonWriter);
        Header.SerializeEndPacket(JsonWriter, hasData);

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
        if (HasData)
        {
            Data!.Dispose();
            Data = default;
            HasData = false;
        }
        Socket = default;
        Header = default;
    }
}
