using System.Runtime.CompilerServices;

/// Notes:
/// 1. VTSPlugin will use INotifyPropertyChanged in WPF.
/// 2. Default implementation for each target environment should already be either concurrent or not.

namespace VTSPlugin;

/// <summary>
/// Information about a request, which might influence how a specific request is treated by a <see cref="IVTSRequestSender"/>.
/// </summary>
public readonly struct VTSRequestInfo
{
    /// <summary>
    /// UTF8-encoded VTube Studio API versions.
    /// </summary>
    public readonly ReadOnlyMemory<byte> APIVersion { get; init; }
    /// <summary>
    /// UTF8-encoded Message type for a request.
    /// </summary>
    public readonly ReadOnlyMemory<byte> MessageType { get; init; }

    /// <summary>
    /// Creates <see cref="VTSRequestInfo"/> with <see cref="VTSAPI.DefaultAPIVersion"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static VTSRequestInfo FromMessageType(string messageType) => FromMessageType(VTSAPI.Encoding.GetBytes(messageType));

    /// <summary>
    /// Creates <see cref="VTSRequestInfo"/> with <see cref="VTSAPI.DefaultAPIVersion"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static VTSRequestInfo FromMessageType(ReadOnlyMemory<byte> messageType) => new()
    {
        APIVersion = VTSAPI.DefaultAPIVersionBytes,
        MessageType = messageType,
    };
}
