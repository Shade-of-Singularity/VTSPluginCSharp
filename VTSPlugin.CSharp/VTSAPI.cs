using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace VTSPlugin;

/// <summary>
/// Multi-threading policy 
/// </summary>
/// Note: Removed, because we only really care about single-threaded environments, like WebGL.
///  In all other environments, multi-threaded architecture is always better.
///  And even in single-threaded ones, dispatcher calls are still needed, because sockets process data on the background thread.
//public enum VTSThreadingPolicy
//{
//    /// <summary>
//    /// 
//    /// </summary>
//    MultithreadedDispatched,
//    /// <summary>
//    /// Serialization and Deserialization processes
//    /// </summary>
//    MultithreadedUnordered,
//    /// <summary>
//    /// All processes are executed on the same thread on which they started.
//    /// Underlying collections and event maps will use single-threaded implementation whenever possible.
//    /// <see cref="IVTSDispatcher"/> might not be provided in this mode.
//    /// </summary>
//    /// <remarks>
//    /// With this policy, you need to create your objects on UI thread as well.
//    /// Note: this requirement might disappear in the future versions,
//    ///  if we can ensure that <see cref="IVTSDispatcher"/> executes dispatch calls immediately if invoked from the same thread.
//    /// </remarks>
//    Singlethreaded,
//}

/// <summary>
/// Stores common constants/settings used through-out the entirety of <see cref="VTSPlugin"/> library.
/// Should be initialized with <see cref="Initialize"/> when your app starts.
/// </summary>
/// <remarks>
/// You can learn more about VTube Studio API itself in the official documentation: https://github.com/DenchiSoft/VTubeStudio
/// <para>
/// Note: all helper classes here re-encode strings into UTF8 byte <see cref="ReadOnlyMemory{T}"/> structs.
///  However, I'm still unsure whether using <see cref="ReadOnlyMemory{T}"/> or simple arrays here is better.
///  Obviously <see cref="ReadOnlyMemory{T}"/> is immutable, but not everything in Unity might support spans over arrays.
///  If you will need arrays - let me know. Retaining read-only structure will still be priority, but maybe I can provide you with some helpers.
///  Otherwise, we will fallback and replace everything with <see langword="byte"/>[] arrays.
/// </para>
/// </remarks>
public static partial class VTSAPI
{
    /// <summary>
    /// API Name used for communicating with VTube Studio.
    /// </summary>
    /// <remarks>
    /// You can learn more in the official VTube Studio documentation: https://github.com/DenchiSoft/VTubeStudio
    /// </remarks>
    public static readonly string DefaultAPIName = "VTubeStudioPublicAPI";
    /// <summary>
    /// Default API Version of all requests.
    /// </summary>
    /// <remarks>
    /// This is the only API Version defined in VTube Studio API: https://github.com/DenchiSoft/VTubeStudio
    /// You can manually overwrite it for each request individually.
    /// See also: <seealso cref="VTSRequest.APIVersion"/>.
    /// </remarks>
    public static readonly string DefaultAPIVersion = "1.0";
    /// <summary>
    /// Appears at the end of every event callback message type.
    /// </summary>
    public const string EventSuffix = "Event";
    /// <remarks>
    /// Pre-encoded into a set of UTF8 bytes.
    /// </remarks>
    /// <inheritdoc cref="DefaultAPIName"/>
    public static readonly ReadOnlyMemory<byte> DefaultAPINameBytes = Encoding.GetBytes(DefaultAPIName);
    /// <remarks>
    /// Pre-encoded into a set of UTF8 bytes.
    /// </remarks>
    /// <inheritdoc cref="DefaultAPIVersion"/>
    public static readonly ReadOnlyMemory<byte> DefaultAPIVersionBytes = Encoding.GetBytes(DefaultAPIVersion);
    /// <remarks>
    /// Pre-encoded into a set of UTF8 bytes.
    /// </remarks>
    /// <inheritdoc cref="EventSuffix"/>
    public static readonly ReadOnlyMemory<byte> EventSuffixBytes = Encoding.GetBytes(EventSuffix);
    /// <summary>
    /// How many characters any JSON packet data field should be to be parsed.
    /// </summary>
    /// Needs anything more than: <![CDATA[{"":}]]>
    public const int MinimumJSONPacketDataLength = 6;
    /// <summary>
    /// Default port used for a discovery service.
    /// </summary>
    /// <remarks>
    /// This port is defined in VTube Studio API.
    /// See more: https://github.com/DenchiSoft/VTubeStudio#api-server-discovery-udp
    /// </remarks>
    public static readonly ushort DefaultDiscoveryPort = 47779;
    /// <summary>
    /// Whether <see cref="VTSAPI"/> was initialized using <see cref="Initialize"/> method.
    /// </summary>
    public static bool IsInitialized { get; private set; }
    /// <summary>
    /// Performance preset of the library.
    /// </summary>
    public static VTSPerformancePreset PerformancePreset
    {
        get => IsInitialized ? field : throw new InvalidOperationException($"{nameof(VTSAPI)} is not initialized with {nameof(VTSAPI)}.{nameof(Initialize)}!");
        private set;
    }
    /// <summary>
    /// Whether <see cref="VTSPlugin"/> should work in multi-threaded environments.
    /// </summary>
    public static bool IsMultithreaded
    {
        get => IsInitialized ? field : throw new InvalidOperationException($"{nameof(VTSAPI)} is not initialized with {nameof(VTSAPI)}.{nameof(Initialize)}!");
        private set;
    }
    /// <summary>
    /// Dispatcher for dispatching calls to the main thread.
    /// </summary>
    /// <remarks>
    /// With <see cref="IsMultithreaded"/> set to <see langword="false"/>, all dispatching calls will be executed immediately instead.
    /// </remarks>
    public static IVTSDispatcher Dispatcher
    {
        get => field ?? throw new InvalidOperationException($"{nameof(VTSAPI)} is not initialized with {nameof(VTSAPI)}.{nameof(Initialize)}!");
        private set => field = value ?? throw new ArgumentNullException(nameof(value));
    }
    /// <summary>
    /// Global logger instance all <see cref="VTSPlugin"/> components should use.
    /// </summary>
    /// <remarks>
    /// Dev Note: Implemented via static global field, because we have a lot of poolable instances which are not created by logger owners.
    /// </remarks>
    public static IVTSLogger Logger
    {
        get => field ?? throw new InvalidOperationException($"{nameof(VTSAPI)} is not initialized with {nameof(VTSAPI)}.{nameof(Initialize)}!");
        private set => field = value ?? throw new ArgumentNullException(nameof(value));
    }
    /// <summary>
    /// VTube Studio uses UFT8 encoding.
    /// This property serves as a single source of truth for all APIs and plugins to use.
    /// </summary>
    public static Encoding Encoding
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => Encoding.UTF8;
    }
    /// <summary>
    /// Options to use for JSON serialization in <see cref="JsonSerializer"/>.
    /// </summary>
    public static readonly JsonSerializerOptions JsonOptions = new()
    {
#if DEBUG
        WriteIndented = true,
#else
        WriteIndented = false,
#endif
        AllowTrailingCommas = true,
        TypeInfoResolver = VTSPoolableJsonTypeInfoResolver.Instance,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Skip,
        PreferredObjectCreationHandling = JsonObjectCreationHandling.Populate,
        UnknownTypeHandling = JsonUnknownTypeHandling.JsonElement,
    };
    /// <summary>
    /// Options to use for JSON serialization in <see cref="JsonSerializer"/> specifically for logging.
    /// </summary>
    public static readonly JsonSerializerOptions JsonLoggingOptions = new()
    {
        WriteIndented = true,
        AllowTrailingCommas = true,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Skip,
        PreferredObjectCreationHandling = JsonObjectCreationHandling.Populate,
        UnknownTypeHandling = JsonUnknownTypeHandling.JsonElement,
    };
    /// <summary>
    /// Options to use for Json serialization in <see cref="JsonDocument"/>.
    /// </summary>
    public static readonly JsonDocumentOptions JsonDocumentOptions = new()
    {
        AllowTrailingCommas = true,
        CommentHandling = JsonCommentHandling.Skip,
    };
    /// <summary>
    /// Options used with internal <see cref="Utf8JsonReader"/>s.
    /// </summary>
    public static readonly JsonReaderOptions JsonReaderOptions = new()
    {
        AllowTrailingCommas = true,
        CommentHandling = JsonCommentHandling.Skip,
    };
    /// <summary>
    /// Options used with internal <see cref="Utf8JsonWriter"/>s.
    /// </summary>
    /// <remarks>
    /// Sets <see cref="JsonWriterOptions.SkipValidation"/> to <see langword="true"/>!
    /// This will make it faster, but will make issues harder to spot!
    /// In testing environments, provide your own options instead!
    /// </remarks>
    public static readonly JsonWriterOptions JsonWriterOptions = new()
    {
#if !DEBUG
        SkipValidation = true,
#endif
        Indented = false,
    };

    /// <summary>
    /// Initializes the library.
    /// </summary>
    /// <remarks>
    /// Should be called from main/UI thread.
    /// </remarks>
    /// <param name="multithreaded">Instructs API to use multi-threaded or single-threaded</param>
    /// <param name="preset">
    /// Performance preset to use. <see langword="null"/> sets preset automatically, based on environment.
    /// </param>
    public static void Initialize(bool multithreaded, IVTSLogger? logger = null, IVTSDispatcher? dispatcher = null, VTSPerformancePreset? preset = null)
    {
        if (IsInitialized) return;
        if (multithreaded)
        {
            Dispatcher = dispatcher ?? throw new ArgumentException($"Dispatcher instance should be provided for multi-threaded calls!", nameof(dispatcher));
        }
        else
        {
            Dispatcher = VTSNonDispatcher.Instance;
        }
        IsMultithreaded = multithreaded;
        Logger = logger ?? throw new NotImplementedException("TODO: Use VTSConsoleLogger.Instance");

        // For now, all environments focus on CPU performance.
        PerformancePreset = preset ?? VTSPerformancePreset.CPU;

        // Initializes pre-encoded message types and event names.
        // This is required for background serialization, as we cannot use native UTF8 strings there.
        RuntimeHelpers.RunClassConstructor(typeof(MessageTypes).TypeHandle);
        RuntimeHelpers.RunClassConstructor(typeof(EventNames).TypeHandle);

        // Increases pool capacity for highly reused objects.
        Logger.LogInfo($"Welcome from {nameof(VTSAPI)}!");
        IsInitialized = true;
    }

    /// <summary>
    /// Whether <paramref name="timeout"/>, specifically in VTS Requests timeout context, is effectively infinite.
    /// </summary>
    /// <remarks>
    /// This API should NOT be used outside of request timeout definition!
    /// The only reason it exists is because making timeout have the same signature of <see langword="default"/>(<see cref="TimeSpan"/>)
    ///  *halves* the API contact surface.
    /// </remarks>
    /// <returns>
    /// <see langword="true"/> - if <paramref name="timeout"/> equals to <see langword="default"/>(<see cref="TimeSpan"/>) (see method remarks as to why).
    /// <see langword="false"/> - if <paramref name="timeout"/> is finite.
    /// </returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool IsInfiniteTimeout(TimeSpan timeout) => timeout.Ticks == default;
    /// <summary>
    /// Whether <paramref name="timeout"/>, specifically in VTS Requests timeout context, is finite and a request should start a timeout timer.
    /// </summary>
    /// <remarks>
    /// This API should NOT be used outside of request timeout definition!
    /// The only reason it exists is because making timeout have the same signature of <see langword="default"/>(<see cref="TimeSpan"/>)
    ///  *halves* the API contact surface.
    /// </remarks>
    /// <returns>
    /// <see langword="true"/> - if <paramref name="timeout"/> is finite.
    /// <see langword="false"/> - if <paramref name="timeout"/> equals to <see langword="default"/>(<see cref="TimeSpan"/>) (see method remarks as to why).
    /// </returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool IsFiniteTimeout(TimeSpan timeout) => timeout.Ticks != default;
}
