using VTSPlugin.Pooling;

namespace VTSPlugin;

/// <summary>
/// Describes methods for preserving stack-only and <see langword="struct"/>-based request and response data entries
///  into a different, usually <see langword="class"/>-based representation for long-term storing.
/// </summary>
/// <typeparam name="T">A more persistent type to translate the interface declarer into.</typeparam>
public interface IVTSPreservable<T> where T : IVTSPoolable
{
    /// <summary>
    /// Preserves <typeparamref name="T"/> by renting an instance from <see cref="VTSPool"/>.
    /// </summary>
    /// <remarks>
    /// Only use if you can ensure that you can release <typeparamref name="T"/> back to the pool later.
    /// Best to use when preservation is only temporary - for a few frames and such, or at most a few seconds.
    /// </remarks>
    T Rent();
    /// <summary>
    /// Preserves <typeparamref name="T"/> by creating a new instance of <typeparamref name="T"/>.
    /// </summary>
    /// <remarks>
    /// It's best to use if you want to store and reference <typeparamref name="T"/> for minutes after getting the response.
    /// </remarks>
    T Preserve();
    /// <summary>
    /// Copies data from itself into a provided <paramref name="value"/>.
    /// </summary>
    /// <param name="value"><typeparamref name="T"/> to copy its own values to.</param>
    /// <returns><paramref name="value"/> itself, for convenience and chaining.</returns>
    T CopyTo(T value);
}
