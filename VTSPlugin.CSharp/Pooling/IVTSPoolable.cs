namespace VTSPlugin.Pooling;

/// <summary>
/// Describes an item, that can be retrieved from and returned to a <see cref="VTSPool"/>.
/// </summary>
public interface IVTSPoolable
{
    /// <summary>
    /// Returns instance back to the pool.
    /// <see cref="Reset"/> method will be called immediately after.
    /// </summary>
    /// <remarks>
    /// This method should NOT be called from <see cref="IDisposable.Dispose"/> method, if member implements it!
    /// This is a convention to obey for reliability.
    /// </remarks>
    void Return();

    /// <summary>
    /// Resets all data about the instance.
    /// </summary>
    /// <remarks>
    /// Usually used for pooling.
    /// </remarks>
    void Reset();
}
