using System.Runtime.CompilerServices;

namespace VTSPlugin;

/// <summary>
/// Helper for generating next <see cref="RequestID"/>s in a thread-safe manner.
/// </summary>
/// <remarks>
/// Generated IDs basically never overlap, as long as only one generator is used.
/// If two different generators are used - there are no such guarantee.
/// Use <see cref="RequestID.Next"/> or <see cref="RequestID.NextRaw"/> if you need such global <see cref="RequestID"/>.
/// </remarks>
public struct RequestIDGenerator : IEquatable<RequestIDGenerator>
{
    /// <summary>
    /// ID which the next caller will get.
    /// </summary>
    /// <remarks>
    /// Starts at 0, so we can use default(RequestIDGenerator) as initializer.
    /// But to comply with <see cref="RequestID.IsInvalid"/>
    /// </remarks>
    private long m_NextID;
    /// <summary>
    /// <summary>
    /// Acquires next global <see cref="RequestID"/> in a thread-safe manner.
    /// </summary>
    /// <remarks>
    /// Does not handle conflict resolution!
    /// It has to be handled locally, by each caller.
    /// </remarks>
    public RequestID GetNext() => new(unchecked((ulong)Interlocked.Add(ref m_NextID, 2) - 1));
    /// <summary>
    /// <summary>
    /// Acquires next global <see cref="RequestID"/> in a thread-safe manner.
    /// </summary>
    /// <remarks>
    /// Does not handle conflict resolution!
    /// It has to be handled locally, by each caller.
    /// </remarks>
    public ulong GetNextRaw() => unchecked((ulong)Interlocked.Add(ref m_NextID, 2) - 1);

    /// <inheritdoc/>
    public readonly bool Equals(RequestIDGenerator other) => other.m_NextID == m_NextID;

    /// <inheritdoc/>
    public override readonly bool Equals(object? obj) => obj is RequestIDGenerator generator && Equals(generator);

    /// <inheritdoc/>
    public override readonly int GetHashCode() => m_NextID.GetHashCode();

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(RequestIDGenerator left, RequestIDGenerator right) => left.Equals(right);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(RequestIDGenerator left, RequestIDGenerator right) => !left.Equals(right);
}
