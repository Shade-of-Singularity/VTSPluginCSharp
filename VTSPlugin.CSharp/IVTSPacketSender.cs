/// Notes:
/// 1. VTSPlugin will use INotifyPropertyChanged in WPF.
/// 2. Default implementation for each target environment should already be either concurrent or not.

namespace VTSPlugin;

/// <summary>
/// Interface for sending packets to connected VTube Studio(s).
/// </summary>
public interface IVTSRequestSender
{
    /// <summary>
    /// Sends a packet without a data field to VTube Studio(s).
    /// </summary>
    public abstract ErrorID Send(VTSRequestInfo info, IVTSResponseHandler handler, TimeSpan timeout);
    /// <summary>
    /// Sends a packet with a <paramref name="data"/> field to VTube Studio(s).
    /// </summary>
    /// TODO: Review whether we should use VTSPacketData or a class-based carrier instead.
    public abstract ErrorID Send<TData>(VTSRequestInfo info, TData data, IVTSResponseHandler handler, TimeSpan timeout) where TData : VTSPacketData;
}
