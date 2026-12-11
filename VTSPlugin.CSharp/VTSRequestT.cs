namespace VTSPlugin;

/// <summary>
/// Descriptor for a request with a data field.
/// Contains everything you can change about a request.
/// Constructed using <seealso cref="VTSRequest.FromMessageType{TData}"/>.
/// </summary>
/// <remarks>
/// API Docs: <see href="https://github.com/DenchiSoft/VTubeStudio"/>
/// </remarks>
public readonly struct VTSRequest<TData> where TData : IEquatable<TData>, IVTSJsonSerializable, IDisposable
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
    /// Data field of a request.
    /// </summary>
    public readonly TData Data { get; init; }
}