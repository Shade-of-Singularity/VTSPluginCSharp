using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using VTSPlugin.Pooling;

namespace VTSPlugin.Events;

/// <inheritdoc cref="VTSTestEvent"/>
public readonly struct VTSStructTestEvent : IEquatable<VTSStructTestEvent>, IVTSPreservable<VTSTestEvent>, IDisposable
{
    /// <inheritdoc cref="VTSTestEvent.YourTestMessage"/>
    [JsonPropertyName("yourTestMessage")] public string? YourTestMessage { get; init; }

    /// <inheritdoc cref="VTSTestEvent.Counter"/>
    [JsonPropertyName("counter")] public int Counter { get; init; }

    public VTSStructTestEvent(ReadOnlySpan<byte> utf8json) => throw new NotImplementedException();

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly VTSTestEvent Rent() => CopyTo(VTSPool.Rent<VTSTestEvent>());

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly VTSTestEvent Preserve() => CopyTo(new());

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly VTSTestEvent CopyTo(VTSTestEvent value)
    {
        value.Counter = Counter;
        value.YourTestMessage = YourTestMessage;
        return value;
    }

    /// <inheritdoc/>
    public void Dispose() { }

    /// <inheritdoc/>
    public override string ToString() => this.ToLoggingString();

    /// <inheritdoc/>
    public override int GetHashCode() => HashCode.Combine(Counter, YourTestMessage);

    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is VTSStructTestEvent e && Equals(e);

    /// <inheritdoc/>
    public bool Equals(VTSStructTestEvent other)
    {
        return other.Counter == Counter
            && other.YourTestMessage == YourTestMessage;
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(VTSStructTestEvent left, VTSStructTestEvent right) => left.Equals(right);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(VTSStructTestEvent left, VTSStructTestEvent right) => !left.Equals(right);
}

[VTSJsonConstructibleWith(nameof(JsonConstruct))]
public sealed class VTSTestEvent : VTSPacketData, IEquatable<VTSTestEvent>
{
    [JsonPropertyName("yourTestMessage")] public string? YourTestMessage { get; set; }
    [JsonPropertyName("counter")] public int Counter { get; set; }

    /// <inheritdoc/>
    public override void Reset()
    {
        YourTestMessage = default;
        Counter = default;
    }

    /// <seealso cref="VTSJsonConstructibleWithAttribute"/>
    static object JsonConstruct() => VTSPool.Rent<VTSTestEvent>();

    /// <inheritdoc/>
    public override int GetHashCode() => HashCode.Combine(Counter, YourTestMessage);

    /// <inheritdoc/>
    public override bool Equals(object? obj) => Equals(obj as VTSTestEvent);

    /// <inheritdoc/>
    public bool Equals(VTSTestEvent? other)
    {
        return other is not null
            && other.Counter == Counter
            && other.YourTestMessage == YourTestMessage;
    }
}