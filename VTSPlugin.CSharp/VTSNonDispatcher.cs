namespace VTSPlugin;

/// <summary>
/// <see cref="IVTSDispatcher"/> implementation which invoked all actions immediately instead of actually dispatching calls.
/// </summary>
public sealed class VTSNonDispatcher : IVTSDispatcher
{
    /// <summary>
    /// Static instance to use everywhere.
    /// </summary>
    public static readonly VTSNonDispatcher Instance = new();
    /// <summary>
    /// Instance should not be instantiated twice.
    /// </summary>
    private VTSNonDispatcher() { }

    /// <inheritdoc/>
    public void Dispatch(Action action) => action();

    /// <inheritdoc/>
    public void Dispatch<TState>(TState state, Action<TState> action) => action(state);
}