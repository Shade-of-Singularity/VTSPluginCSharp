namespace VTSPlugin;

/// <summary>
/// Descriptor for an event subscription request with some configuration data attached.
/// Contains everything you can change about a request.
/// Constructed using <seealso cref="VTSEventRequest.FromMessageType{TConfig}"/>.
/// </summary>
/// <remarks>
/// API Docs: <see href="https://github.com/DenchiSoft/VTubeStudio/tree/master/Events#subscribing-and-unsubscribing"/>
/// </remarks>
/// <seealso cref="VTSEventRequest"/>
public readonly struct VTSEventRequest<TConfig> where TConfig : IEquatable<TConfig>, IVTSJsonSerializable, IDisposable
{
    /// <summary>
    /// UTF8-encoded VTube Studio API versions.
    /// </summary>
    public readonly ReadOnlyMemory<byte> APIVersion { get; init; }
    /// <summary>
    /// UTF8-encoded name of the event to subscribe to.
    /// </summary>
    /// <remarks>
    /// If left as <see cref="ReadOnlyMemory{T}.Empty"/> or as <see langword="default"/> - field will be omitted.
    /// This is useful for unsubscribing from all events.
    /// </remarks>
    public readonly ReadOnlyMemory<byte> EventName { get; init; }
    /// <summary>
    /// Whether request is for subscribing or unsubscribing.
    /// </summary>
    public readonly bool Subscribe { get; init; }
    /// <summary>
    /// Event configuration to send together with the request.
    /// </summary>
    public readonly TConfig Config { get; init; }
}
