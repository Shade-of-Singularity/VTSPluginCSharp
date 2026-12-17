using System.Runtime.CompilerServices;

namespace VTSPlugin.Tooling;

public readonly struct FieldKind : IEquatable<FieldKind>
{
    /// <remarks>
    /// Nullability should be provided here.
    /// </remarks>
    public string Type { get; init; }
    public bool IsArray { get; init; }

    /// <inheritdoc/>
    public bool Equals(FieldKind other)
    {
        return other.IsArray == IsArray
            && other.Type == Type;
    }

    /// <inheritdoc/>
    public override string ToString() => Type + (IsArray ? "[]" : "");

    /// <inheritdoc/>
    public override int GetHashCode() => HashCode.Combine(Type, IsArray);

    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is FieldKind kind && Equals(kind);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(FieldKind left, FieldKind right) => left.Equals(right);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(FieldKind left, FieldKind right) => !left.Equals(right);

}