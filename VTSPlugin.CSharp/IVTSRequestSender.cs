namespace VTSPlugin;

/// <summary>
/// Interface for sending packets to connected VTube Studio(s).
/// </summary>
/// TODO: When broadcasting requests to multiple VTube Studios, keep track of all instances using a serialization handler.
///  Release handler only if no connection uses its serialized JSON packet.
public interface IVTSRequestSender
{
    /// <summary>
    /// Sends a packet without a data field to VTube Studio(s).
    /// </summary>
    ErrorID Send(VTSRequest request, IVTSResponseHandler handler, TimeSpan timeout = default);
    /// <summary>
    /// Sends a packet with some data field to VTube Studio(s).
    /// </summary>
    /// TODO: Review whether we should use VTSPacketData or a class-based carrier instead.
    /// <typeparam name="TData">Data field of the request. Can be either <see langword="class"/> or a <see langword="struct"/>.</typeparam>
    ErrorID Send<TData>(VTSRequest request, TData data, IVTSResponseHandler handler, TimeSpan timeout = default)
        where TData : IEquatable<TData>, IVTSJsonSerializable, IDisposable;

    /// <summary>
    /// Sends a configuration-less event subscribe/unsubscribe request to VTube Studio(s).
    /// </summary>
    ErrorID Subscribe(VTSEventRequest request, IVTSResponseHandler handler, TimeSpan timeout = default);
    /// <summary>
    /// Sends a event subscribe/unsubscribe request to VTube Studio(s).
    /// </summary>
    /// <remarks>
    /// TODO: <typeparamref name="TConfig"/> provided in a request can be compared to a config, used for a previous event.
    /// Note: This will not be supported unless you can disable toggle it off, since storing <typeparamref name="TConfig"/> for a long time is sub-optimal.
    /// </remarks>
    /// <typeparam name="TConfig">Event configuration information to attach</typeparam>
    ErrorID Subscribe<TConfig>(VTSEventRequest request, TConfig config, IVTSResponseHandler handler, TimeSpan timeout = default)
        where TConfig : IEquatable<TConfig>, IVTSJsonSerializable, IDisposable;
}