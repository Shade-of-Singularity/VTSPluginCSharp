using System.Diagnostics.CodeAnalysis;

namespace VTSPlugin;

/// <summary>
/// Comparer for comparing <see cref="RequestID"/>s.
/// </summary>
public sealed class RequestIDEqualityComparer : IEqualityComparer<RequestID>
{
    /// <summary>
    /// Static instance of a comparer to use.
    /// </summary>
    public static readonly RequestIDEqualityComparer Instance = new();
    /// <summary>
    /// .ctor is private, so you can't create a copy of the comparer by a mistake.
    /// </summary>
    private RequestIDEqualityComparer() { }

    /// <inheritdoc/>
    public bool Equals(RequestID x, RequestID y) => x == y;

    /// <inheritdoc/>
    public int GetHashCode([DisallowNull] RequestID obj) => obj.GetHashCode();
}
