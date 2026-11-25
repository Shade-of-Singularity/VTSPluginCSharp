using System.Diagnostics.CodeAnalysis;

namespace VTSPlugin;

/// <summary>
/// <see cref="EqualityComparer{T}"/>, optimized for comparing <see cref="Type"/>s.
/// </summary>
public sealed class TypeEqualityComparer : EqualityComparer<Type>
{
    /// <summary>
    /// Static instance to be used everywhere.
    /// </summary>
    public static readonly TypeEqualityComparer Instance = new();
    /// <remarks>
    /// .ctor is hidden so <see cref="TypeEqualityComparer"/> cannot be instantiated.
    /// <see cref="Instance"/> should be used instead.
    /// </remarks>
    private TypeEqualityComparer() { }

    /// <inheritdoc/>
    public override bool Equals(Type? x, Type? y) => x == y;

    /// <inheritdoc/>
    public override int GetHashCode([DisallowNull] Type obj) => obj.TypeHandle.Value.GetHashCode();
}
