using Cysharp.Threading.Tasks;
using System.ComponentModel;

namespace VTSPlugin;

/// <summary>
/// Delegate for when <see cref="IVTSSystem.Status"/> changes.
/// </summary>
/// <param name="status"></param>
public delegate void InitializationStatusChangedEventHandler(VTSInitializationStatus status);

/// <summary>
/// Interface for all systems that can be initialized and terminated.
/// </summary>
/// <remarks>
/// Implements <see cref="INotifyPropertyChanged"/>, despite being immutable sometimes, to avoid memory leaks in WPF.
/// </remarks>
public interface IVTSSystem : IVTSFreezable
#if NOTIFY_CHANGES
    , INotifyPropertyChanged
#endif
{
    /// <summary>
    /// Called whenever <see cref="Status"/> changes its... Well... <see cref="VTSInitializationStatus"/>.
    /// </summary>
    /// <remarks>
    /// Not dispatched. You will need to dispatch it yourself.
    /// </remarks>
    event InitializationStatusChangedEventHandler? StatusChanged;
    /// <summary>
    /// Current status of the subsystem.
    /// </summary>
    VTSInitializationStatus Status { get; }
    /// <summary>
    /// Initializes <see cref="IVTSSystem"/>.
    /// </summary>
    /// <remarks>
    /// Concurrent system allow only one <see cref="Initialize"/> or <see cref="Terminate"/> operation at once.
    /// Behaviour might change in the future, but right now it puts callers in a queue via <see cref="SemaphoreSlim"/>.
    /// </remarks>
    UniTask Initialize();
    /// <summary>
    /// Terminates the logger, flushes and closes underlying file streams, etc.
    /// </summary>
    /// <remarks>
    /// Concurrent system allow only one <see cref="Initialize"/> or <see cref="Terminate"/> operation at once.
    /// Behaviour might change in the future, but right now it puts callers in a queue via <see cref="SemaphoreSlim"/>.
    /// </remarks>
    UniTask Terminate();
    public static class KnownPropertyChangedArgs
    {
        public static readonly PropertyChangedEventArgs Status = new(nameof(IVTSTokenStorage.Status));
    }
}