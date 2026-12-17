namespace VTSPlugin;

/// <summary>
/// Dispatcher service for dispatching method calls to a main thread (or a UI thread in case of this library).
/// </summary>
public interface IVTSDispatcher
{
    /// <summary>
    /// Dispatches a stateless <paramref name="action"/> to be invoked from a main thread.
    /// </summary>
    /// Not used most of the time, but provided for completeness.
    /// <param name="action">Action to invoke on a main thread.</param>
    void Dispatch(Action action);
    /// <summary>
    /// Dispatches an <paramref name="action"/> with a <paramref name="state"/>,
    /// which has to be provided to <paramref name="action"/> when it is invoked from a main thread.
    /// </summary>
    /// <typeparam name="TState">State to carry around.</typeparam>
    /// <param name="state">State to provide to the <paramref name="action"/>.</param>
    /// <param name="action">Action to invoke on a main thread.</param>
    void Dispatch<TState>(TState state, Action<TState> action);
    /// <summary>
    /// Creates a new default instance of a dispatcher based on the environment you are in.
    /// </summary>
    /// <remarks>
    /// For single-threaded environments, use <see cref="VTSNonDispatcher.Instance"/> instead.
    /// </remarks>
    public static void Create() => throw new NotImplementedException();
}
