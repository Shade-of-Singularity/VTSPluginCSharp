namespace VTSPlugin;

/// <summary>
/// Builder class for <see cref="InputCollection{T}"/>.
/// </summary>
public static class InputCollectionBuilder
{
    /// <summary>
    /// Creates collection from a stack-only <see cref="ReadOnlySpan{T}"/>.
    /// </summary>
    public static InputCollection<T> Create<T>(ReadOnlySpan<T> span) => new(span);
}