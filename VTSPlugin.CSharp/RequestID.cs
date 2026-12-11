using System.Runtime.CompilerServices;
using VTSPlugin.Parsing;

namespace VTSPlugin;

/// <summary>
/// Identifier for a request.
/// </summary>
public readonly struct RequestID(ulong id) : IEquatable<RequestID>
{
    /// <summary>
    /// Whether this <see cref="RequestID"/> is not <see langword="default"/>.
    /// This is what <see cref="Next"/> or <see cref="RequestIDGenerator.GetNext"/> provides.
    /// </summary>
    public readonly bool IsValid
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => ID != 0;
    }
    /// <summary>
    /// Whether this <see cref="RequestID"/> is the same as <see langword="default"/>.
    /// Invalid ID is never returned by <see cref="Next"/> or <see cref="RequestIDGenerator.GetNext"/> methods.
    /// </summary>
    public readonly bool IsInvalid
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => ID == 0;
    }
    /// <summary>
    /// Underlying <see langword="uint"/> identifier.
    /// </summary>
    public readonly ulong ID { get; } = id;

    /// <summary>
    /// Generator for global <see cref="RequestID"/>s.
    /// </summary>
    static RequestIDGenerator m_IDGenerator;

    /// <inheritdoc cref="RequestIDGenerator.GetNext"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static RequestID Next() => m_IDGenerator.GetNext();

    /// <inheritdoc cref="RequestIDGenerator.GetNextRaw"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ulong NextRaw() => m_IDGenerator.GetNextRaw();

    public bool Equals(RequestID other) => other.ID == ID;
    public override bool Equals(object? obj) => obj is RequestID id && Equals(id);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override string ToString() => QuickEncode.EncodeToString(ID);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override int GetHashCode() => ID.GetHashCode();

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(RequestID left, RequestID right) => left.ID == right.ID;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(RequestID left, RequestID right) => left.ID != right.ID;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator ulong(RequestID requestID) => requestID.ID;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator RequestID(ulong raw) => new(raw);
}
