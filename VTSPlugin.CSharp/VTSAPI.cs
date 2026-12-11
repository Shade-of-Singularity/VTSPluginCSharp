using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace VTSPlugin;

/// <summary>
/// Stores common constants/settings used through-out the entirety of <see cref="VTSPlugin"/> library.
/// It's recommended to run <see cref="RunModuleInitializers"/> on app startup to ensure that
///  all important static fields are proactively initialized, everywhere. This will reduce lag-spikes later.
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
    /// Whether <see cref="RunModuleInitializers"/> has ever executed.
    /// </summary>
    static int IsModuleInitialized;
    /// <summary>
    /// Ensures that static .cctors on the entire library are run successfully.
    /// </summary>
    public static void RunModuleInitializers()
    {
        if (Interlocked.CompareExchange(ref IsModuleInitialized, 1, 0) == 1)
            return;

        RuntimeHelpers.RunClassConstructor(typeof(JsonPropertyNames).TypeHandle);
        RuntimeHelpers.RunClassConstructor(typeof(MessageTypes).TypeHandle);
        RuntimeHelpers.RunClassConstructor(typeof(EventNames).TypeHandle);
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
    public static bool IsInfinite(TimeSpan timeout) => timeout.Ticks == default;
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
    public static bool IsFinite(TimeSpan timeout) => timeout.Ticks != default;
}
