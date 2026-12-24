using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using VTSPlugin.Parsing;

namespace VTSPlugin;

/// <inheritdoc cref="VTSEventSubscriptionResponse"/>
public struct VTSEventSubscriptionResponse
    : IEquatable<VTSEventSubscriptionResponse>, IVTSJsonDeserializable, IVTSJsonSerializable, IDisposable
{
    /// <inheritdoc cref="VTSEventSubscriptionResponse.SubscribedEventCount"/>
    [JsonPropertyName("subscribedEventCount")]
    public int SubscribedEventCount { get; set; }

    /// <inheritdoc cref="SubscribedEvents"/>
    [JsonPropertyName("subscribedEvents")]
    public string?[] SubscribedEvents { get; set; }

    /// <summary>
    /// Constructor for deserializing VTSStructEventSubscriptionResponse from raw <paramref name="utf8Json"/> bytes.
    /// </summary>
    public VTSEventSubscriptionResponse(ReadOnlySpan<byte> utf8Json)
    {
        SubscribedEvents = [];
        if (utf8Json.Length >= VTSAPI.MinimumJSONPacketDataLength)
        {
            Utf8JsonReader reader = new(utf8Json, VTSAPI.JsonReaderOptions);
            Deserialize(ref reader);
        }
    }

    /// <inheritdoc/>
    public void Deserialize(scoped ref Utf8JsonReader reader)
    {
        SubscribedEvents = [];
        if (reader.TokenType != JsonTokenType.StartObject)
            VTSJsonHelpers.ThrowExpectedStartObject(reader.TokenType);

        ObjectReading: while (reader.Read())
        {
            switch (reader.TokenType)
            {
                case JsonTokenType.EndObject: break ObjectReading;
                case JsonTokenType.PropertyName: break;
                default: VTSJsonHelpers.ThrowExpectedPropertyName(reader.TokenType); continue;
            }

            if (reader.ValueTextEquals("subscribedEventCount"u8))
            {
                reader.Read();
                SubscribedEventCount = reader.GetInt32();
            }
            else if (reader.ValueTextEquals("subscribedEvents"u8))
            {
                reader.Read();
                SubscribedEvents = reader.GetStringArray();
            }
        }
    }

    /// <inheritdoc/>
    public readonly void Serialize(Utf8JsonWriter writer)
    {
        writer.WriteStartObject();
        writer.WriteNumber("subscribedEventCount"u8, SubscribedEventCount);
        writer.WriteArray("subscribedEvents"u8, SubscribedEvents);
        writer.WriteEndObject();
    }

    /// <inheritdoc/>
    public readonly override string ToString() => this.ToLoggingString();

    /// <inheritdoc/>
    public readonly override int GetHashCode() => SubscribedEventCount.GetHashCode();

    /// <inheritdoc/>
    public readonly override bool Equals(object? obj) => obj is VTSEventSubscriptionResponse e && Equals(e);

    /// <inheritdoc/>
    public readonly bool Equals(VTSEventSubscriptionResponse other)
    {
        return other.SubscribedEventCount == SubscribedEventCount
            && other.SubscribedEvents.SequenceEqual(SubscribedEvents);
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly void Dispose() { }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(VTSEventSubscriptionResponse left, VTSEventSubscriptionResponse right) => left.Equals(right);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(VTSEventSubscriptionResponse left, VTSEventSubscriptionResponse right) => !left.Equals(right);
}