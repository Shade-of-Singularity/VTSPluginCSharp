namespace VTSPlugin;

/// <summary>
/// Initializes communication with VTube Studio using <see cref="IVTSEndPoint"/>s.
/// </summary>
/// <remarks>
/// This service will automatically connect to the latest found <see cref="IVTSEndPoint"/>, and authenticate.
/// For simplicity, implements <see cref="IVTSRequestSender"/>, which routes send requests via an internal <see cref="IVTSConnection"/>.
/// </remarks>
public interface IVTubeStudio : IVTSSystem, IHasVTSLogger, IVTSRequestSender
{
    /// <summary>
    /// Plugin info to use when communicating with remote VTube Studio app.
    /// Initially provided by <see cref="IVTSServiceInitializationOptions.Plugin"/>.
    /// </summary>
    IVTSPlugin? Plugin { get; }
    /// <summary>
    /// Token storage to use for buffering and serializing authentication tokens.
    /// Initially provided by <see cref="IVTSServiceInitializationOptions.TokenStorage"/>.
    /// </summary>
    IVTSTokenStorage? TokenStorage { get; }
    /// <summary>
    /// Discovery service to use for tracking new VTube Studio app instances.
    /// Initially provided by <see cref="IVTSServiceInitializationOptions.DiscoveryService"/>.
    /// </summary>
    IVTSDiscoveryService? DiscoveryService { get; }
    /// <summary>
    /// An active connection, or <see langword="null"/>.
    /// </summary>
    IVTSConnection? Connection { get; }
    /// <summary>
    /// Factory for constructing new <see cref="IVTSConnection"/>s.
    /// </summary>
    Func<IVTSEndPoint, IVTSConnection> ConnectionFactory { get; set; }
}
