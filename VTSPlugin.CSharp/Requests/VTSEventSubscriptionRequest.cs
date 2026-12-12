using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using VTSPlugin.Pooling;

namespace VTSPlugin.Requests;

/// <inheritdoc cref="VTSEventSubscriptionRequest"/>
public readonly struct VTSStructEventSubscriptionRequest<TConfig> : IVTSPreservable<VTSEventSubscriptionRequest<TConfig>>, IVTSJsonSerializable, IDisposable
    where TConfig : IVTSJsonSerializable, IDisposable
{
    /// <inheritdoc cref="VTSEventSubscriptionRequest.EventName"/>
    [JsonPropertyName(VTSAPI.JsonPropertyNames.EventName)] public string? EventName { get; init; }

    /// <inheritdoc cref="VTSEventSubscriptionRequest.Subscribe"/>
    [JsonPropertyName(VTSAPI.JsonPropertyNames.Subscribe)] public bool Subscribe { get; init; }

    /// <inheritdoc cref="VTSEventSubscriptionRequest.Config"/>
    [JsonPropertyName(VTSAPI.JsonPropertyNames.Config)] public TConfig? Config { get; init; }

    /// <inheritdoc/>
    public void Serialize(Utf8JsonWriter writer)
    {
        writer.WriteStartObject();
        writer.WriteString(VTSAPI.JsonPropertyNames.EventNameBytes.Span, EventName);
        writer.WriteBoolean(VTSAPI.JsonPropertyNames.SubscribeBytes.Span, Subscribe);
        if (Config is not null)
        {
            writer.WriteStartObject(VTSAPI.JsonPropertyNames.ConfigBytes.Span);
            Config.Serialize(writer);
            writer.WriteEndObject();
        }
        writer.WriteEndObject();
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public VTSEventSubscriptionRequest<TConfig> Rent() => CopyTo(VTSPool.Rent<VTSEventSubscriptionRequest<TConfig>>());

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public VTSEventSubscriptionRequest<TConfig> Preserve() => CopyTo(new());

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public VTSEventSubscriptionRequest<TConfig> CopyTo(VTSEventSubscriptionRequest<TConfig> value)
    {
        value.EventName = EventName;
        value.Subscribe = Subscribe;
        // TODO: Implement object copying for Config
        return value;
    }

    /// <inheritdoc/>
    public void Dispose() { } // TODO: Release unmanaged resources.
}

/// <summary>
/// TODO
/// </summary>
/// <remarks>
/// API guide: <see href="https://github.com/DenchiSoft/VTubeStudio/tree/master/Events#subscribing-and-unsubscribing"/>
/// </remarks>
[VTSJsonConstructibleWith(nameof(JsonConstruct))]
public sealed class VTSEventSubscriptionRequest<TConfig> : VTSPacketData where TConfig : IVTSJsonSerializable, IDisposable
{
    [JsonPropertyName(VTSAPI.JsonPropertyNames.EventName)] public string? EventName { get; set; }
    [JsonPropertyName(VTSAPI.JsonPropertyNames.Subscribe)] public bool Subscribe { get; set; }
    [JsonPropertyName(VTSAPI.JsonPropertyNames.Config)] public object? Config { get; set; }

    /// <inheritdoc/>
    public override void Reset()
    {
        EventName = default;
        Subscribe = default;
        // TODO: Implement object resetting for Config
    }

    /// <seealso cref="VTSJsonConstructibleWithAttribute"/>
    static object JsonConstruct() => VTSPool.Rent<VTSEventSubscriptionRequest<TConfig>>();
}
