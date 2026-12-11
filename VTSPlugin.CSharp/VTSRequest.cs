using System.Runtime.CompilerServices;

namespace VTSPlugin;

/// <summary>
/// Descriptor for a request without a data field.
/// Contains everything you can change about a request.
/// Constructed using <seealso cref="FromMessageType"/>.
/// </summary>
/// <remarks>
/// API Docs: <see href="https://github.com/DenchiSoft/VTubeStudio"/>
/// </remarks>
public readonly struct VTSRequest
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
    /// Creates <see cref="VTSRequest"/> with <see cref="VTSAPI.DefaultAPIVersion"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static VTSRequest FromMessageType(ReadOnlyMemory<byte> messageType) => new()
    {
        APIVersion = VTSAPI.DefaultAPIVersionBytes,
        MessageType = messageType,
    };

    /// <summary>
    /// Creates a <see cref="VTSRequest{TData}"/> with <see cref="VTSAPI.DefaultAPIVersion"/> and a provided <typeparamref name="TData"/> field.
    /// </summary>
    /// TODO: allow return value to be set via a <see langword="ref"/>, passed into a method, to avoid struct copying.
    /// <typeparam name="TData">Data field of a request.</typeparam>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static VTSRequest<TData> FromMessageType<TData>(ReadOnlyMemory<byte> messageType, ref readonly TData data)
        where TData : IEquatable<TData>, IVTSJsonSerializable, IDisposable => new()
        {
            APIVersion = VTSAPI.DefaultAPIVersionBytes,
            MessageType = messageType,
            Data = data,
        };
}
