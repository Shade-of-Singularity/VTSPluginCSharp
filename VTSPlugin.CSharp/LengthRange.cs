using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace VTSPlugin;

/// <summary>
/// Length-based version of <see cref="Range"/>, that doesn't use <see cref="Index"/>.
/// </summary>
public readonly struct LengthRange : IEquatable<LengthRange>
{
    /// <summary>
    /// Start of the range, or 0.
    /// </summary>
    public readonly int Start { get; init; }
    /// <summary>
    /// Range length, or 0.
    /// </summary>
    public readonly int Length { get; init; }

    /// <summary>
    /// Checked constructor of the range.
    /// </summary>
    public LengthRange(int start, int length)
    {
        if (start < 0)
            ThrowStartNegative();
        if (length < 0)
            ThrowLengthNegative();

        Start = start;
        Length = length;
    }

    /// <inheritdoc/>
    public bool Equals(LengthRange other) => other.Start == Start && other.Length == Length;

    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is LengthRange range && Equals(range);

    /// <inheritdoc/>
    public override int GetHashCode() => HashCode.Combine(Start, Length);

    /// <inheritdoc/>
    public static bool operator ==(LengthRange left, LengthRange right) => left.Equals(right);

    /// <inheritdoc/>
    public static bool operator !=(LengthRange left, LengthRange right) => !left.Equals(right);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator Range(LengthRange range) => new(Index.FromStart(range.Start), Index.FromStart(range.Length));

    [DoesNotReturn]
    [MethodImpl(MethodImplOptions.NoInlining)]
    static void ThrowStartNegative() => throw new ArgumentOutOfRangeException("start", "Argument cannot be negative!");

    [DoesNotReturn]
    [MethodImpl(MethodImplOptions.NoInlining)]
    static void ThrowLengthNegative() => throw new ArgumentOutOfRangeException("length", "Argument cannot be negative!");
}
