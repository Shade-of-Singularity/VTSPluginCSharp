using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using VTSPlugin.Pooling;

namespace VTSPlugin.Responses;

/// <inheritdoc cref="VTSEventSubscriptionResponse"/>
public struct VTSStructEventSubscriptionResponse
    : IEquatable<VTSStructEventSubscriptionResponse>, IVTSPreservable<VTSEventSubscriptionResponse>, IDisposable
{
    /// <inheritdoc cref="VTSEventSubscriptionResponse.SubscribedEventCount"/>
    [JsonPropertyName(VTSAPI.JsonPropertyNames.SubscribedEventCount)] public int SubscribedEventCount { get; init; }

    /// <inheritdoc cref="VTSEventSubscriptionResponse.SubscribedEvents"/>
    [JsonPropertyName(VTSAPI.JsonPropertyNames.SubscribedEvents)] public readonly ReadOnlySpan<string?> SubscribedEvents => m_SubscribedEvents.Span;

    PoolableBuffer<string?> m_SubscribedEvents;
    public VTSStructEventSubscriptionResponse(ReadOnlySpan<byte> utf8json)
    {
        if (utf8json.Length < VTSAPI.MinimumJSONPacketDataLength) return;

        PoolableBuffer<string?> events = new(true);
        Utf8JsonReader reader = new(utf8json);
        while (reader.Read())
        {
            if (reader.TokenType != JsonTokenType.PropertyName)
                continue;

            if (reader.ValueTextEquals(VTSAPI.JsonPropertyNames.SubscribedEventCountBytes.Span))
            {
                reader.Read();
                SubscribedEventCount = reader.GetInt32();
                events.EnsureCapacity(SubscribedEventCount);
            }
            else if (reader.ValueTextEquals(VTSAPI.JsonPropertyNames.SubscribedEventsBytes.Span))
            {
                reader.Read();
                events.ReadStringArray(ref reader);
            }
        }

        m_SubscribedEvents = events;
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly VTSEventSubscriptionResponse Rent() => CopyTo(VTSPool.Rent<VTSEventSubscriptionResponse>());

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly VTSEventSubscriptionResponse Preserve() => CopyTo(new());

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly VTSEventSubscriptionResponse CopyTo(VTSEventSubscriptionResponse value)
    {
        value.SubscribedEventCount = SubscribedEventCount;
        value.SubscribedEvents ??= [];
        value.SubscribedEvents.AddRange(SubscribedEvents);
        return value;
    }

    /// <inheritdoc/>
    public void Dispose()
    {
        m_SubscribedEvents.Dispose();
        m_SubscribedEvents = default;
    }
}

/// <summary>
/// Describes how many events, and which events, are subscribed to right now.
/// </summary>
/// <remarks>
/// API guide: <see href="https://github.com/DenchiSoft/VTubeStudio/tree/master/Events#subscribing-and-unsubscribing"/>
/// </remarks>
[VTSJsonConstructibleWith(nameof(JsonConstruct))]
public sealed class VTSEventSubscriptionResponse : VTSPacketData
{
    [JsonPropertyName(VTSAPI.JsonPropertyNames.SubscribedEventCount)] public int SubscribedEventCount { get; set; }
    [JsonPropertyName(VTSAPI.JsonPropertyNames.SubscribedEvents)] public List<string?>? SubscribedEvents { get; set; }

    /// <inheritdoc/>
    public override void Reset()
    {
        SubscribedEventCount = default;
        SubscribedEvents?.ClearTrim(512);
    }

    /// <seealso cref="VTSJsonConstructibleWithAttribute"/>
    static object JsonConstruct() => VTSPool.Rent<VTSEventSubscriptionResponse>();
}
