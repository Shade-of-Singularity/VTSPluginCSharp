using System.Collections.ObjectModel;

namespace VTSPlugin;

/// <summary>
/// An abstract for communicating with multiple VTube Studio instances at once.
/// </summary>
public interface IVTSHUB
{
    /// <summary>
    /// Discovery service this <see cref="IVTSHUB"/> tracks.
    /// </summary>
    IVTSDiscoveryService? DiscoveryService { get; }
    /// <summary>
    /// All active VTube Studio connections.
    /// </summary>
    ObservableCollection<IVTSConnection> Connections { get; }
}
