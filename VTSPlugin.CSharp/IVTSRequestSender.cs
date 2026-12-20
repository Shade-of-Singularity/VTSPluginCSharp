namespace VTSPlugin;

/// <summary>
/// Interface for sending packets to connected VTube Studio(s).
/// </summary>
/// TODO: When broadcasting requests to multiple VTube Studios, keep track of all instances using a serialization handler.
///  Release handler only if no connection uses its serialized JSON packet.
public interface IVTSRequestSender
{
    /// <summary>
    /// Serializes and sends a packet with a generic <typeparamref name="THeader"/> and without a data field.
    /// </summary>
    /// <inheritdoc cref="Send{THeader, TData}(in THeader, TData, IVTSResponseHandler, TimeSpan)"/>
    ErrorID Send<THeader>(in THeader request, IVTSResponseHandler handler, TimeSpan timeout = default)
        where THeader : struct, IEquatable<THeader>, IVTSJsonSerializableHeader, IDisposable;

    /// <summary>
    /// Serializes and sends a packet with a generic <typeparamref name="THeader"/> and <typeparamref name="TData"/> attached to it.
    /// </summary>
    /// <remarks>
    /// If any errors occur, besides returning an <see cref="ErrorID"/> - <paramref name="handler"/> will be set to
    ///  <see cref="IVTSResponseHandler.SetError(ErrorID, string)"/>, with <see cref="Exception.Message"/> provided error message.
    /// </remarks>
    /// <typeparam name="THeader">Header type to serialize the packet with.</typeparam>
    /// <typeparam name="TData">Data type to attach to the header.</typeparam>
    /// <param name="request">Request header to serialize the packet with.</param>
    /// <param name="data">Data to attach to the <paramref name="request"/> packet as a data field.</param>
    /// <param name="handler">Request response handler.</param>
    /// <param name="timeout">Request timeout. Specify <see langword="default"/> to have infinite timeout.</param>
    /// <returns>Whether any errors have appeared during the send operation startup, or <see cref="ErrorID.None"/> on success.</returns>
    ErrorID Send<THeader, TData>(in THeader request, in TData data, IVTSResponseHandler handler, TimeSpan timeout = default)
        where THeader : struct, IEquatable<THeader>, IVTSJsonSerializableHeader, IDisposable
        where TData : IEquatable<TData>, IVTSJsonSerializable, IDisposable, new();
}