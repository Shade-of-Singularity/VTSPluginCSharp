using System.Runtime.CompilerServices;

namespace VTSPlugin;

/// <summary>
/// Descriptor for an event subscription request without any configuration.
/// Contains everything you can change about a request.
/// Constructed using <seealso cref="FromMessageType"/> or <seealso cref="FromUnsubscribe"/>.
/// </summary>
/// <remarks>
/// API Docs: <see href="https://github.com/DenchiSoft/VTubeStudio/tree/master/Events#subscribing-and-unsubscribing"/>
/// </remarks>
public readonly struct VTSEventRequest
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
    /// Creates <see cref="VTSEventRequest"/> for unsubscribing from all events with <see cref="VTSAPI.DefaultAPIVersion"/>.
    /// </summary>
    /// <returns></returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static VTSEventRequest FromUnsubscribe() => new()
    {
        APIVersion = VTSAPI.DefaultAPIVersionBytes,
    };

    /// <summary>
    /// Creates <see cref="VTSEventRequest"/> with <see cref="VTSAPI.DefaultAPIVersion"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static VTSEventRequest FromEventName(ReadOnlyMemory<byte> eventName, bool subscribe) => new()
    {
        APIVersion = VTSAPI.DefaultAPIVersionBytes,
        EventName = eventName,
        Subscribe = subscribe,
    };

    /// <summary>
    /// Creates a <see cref="VTSEventRequest{TConfig}"/> with <see cref="VTSAPI.DefaultAPIVersion"/> and a provided <typeparamref name="TData"/> field.
    /// </summary>
    /// <typeparam name="TConfig">Event configuration to supply with the request.</typeparam>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static VTSEventRequest<TConfig> FromMessageType<TConfig>(ReadOnlyMemory<byte> eventName, bool subscribe, ref readonly TConfig config)
        where TConfig : IEquatable<TConfig>, IVTSJsonSerializable, IDisposable => new()
        {
            APIVersion = VTSAPI.DefaultAPIVersionBytes,
            EventName = eventName,
            Subscribe = subscribe,
            Config = config,
        };
}
