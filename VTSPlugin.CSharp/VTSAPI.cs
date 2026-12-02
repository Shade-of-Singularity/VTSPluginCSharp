using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using VTSPlugin.Pooling;

namespace VTSPlugin;

/// <summary>
/// Stores common constants/settings used through-out the entirety of <see cref="VTSPlugin"/> library.
/// </summary>
/// <remarks>
/// You can learn more about VTube Studio API itself in the official documentation: https://github.com/DenchiSoft/VTubeStudio
/// </remarks>
public static class VTSAPI
{
    /// <summary>
    /// API Name that is used in <see cref="JsonPropertyNames.APIName"/> unless user overwrites it.
    /// </summary>
    /// <remarks>
    /// This is the only API Name defined in VTube Studio API: https://github.com/DenchiSoft/VTubeStudio
    /// You can manually overwrite it for each request individually.
    /// </remarks>
    public static readonly string DefaultAPIName = "VTubeStudioPublicAPI";
    /// <summary>
    /// API Version to use in <see cref="JsonPropertyNames.APIVersion"/> unless user overwrites it.
    /// </summary>
    /// <remarks>
    /// This is the only API Version defined in VTube Studio API: https://github.com/DenchiSoft/VTubeStudio
    /// You can manually overwrite it for each request individually.
    /// </remarks>
    public static readonly string DefaultAPIVersion = "1.0";
    /// <summary>
    /// <see cref="DefaultAPIName"/>, pre-encoded into a set of UTF8 bytes.
    /// </summary>
    public static readonly byte[] DefaultAPINameBytes = Encoding.GetBytes(DefaultAPIName);
    /// <summary>
    /// <see cref="DefaultAPIVersion"/>, pre-encoded into a set of UTF8 bytes.
    /// </summary>
    public static readonly byte[] DefaultAPIVersionBytes = Encoding.GetBytes(DefaultAPIVersion);
    /// <summary>
    /// Default port used for a discovery service.
    /// </summary>
    /// <remarks>
    /// This port is defined in VTube Studio API.
    /// See more: https://github.com/DenchiSoft/VTubeStudio#api-server-discovery-udp
    /// </remarks>
    public static readonly ushort DefaultDiscoveryPort = 47779;
    /// <summary>
    /// Json names for some top-level fields in Json data.
    /// </summary>
    /// <remarks>
    /// Referenced in zero/low allocation locations, such as when using high-performance <see cref="Utf8JsonReader"/>s.
    /// </remarks>
    public static class JsonPropertyNames
    {
        public const string APIName = "apiName";
        public const string APIVersion = "apiVersion";
        public const string Timestamp = "timestamp";
        public const string RequestID = "requestID";
        public const string MessageType = "messageType";
        public const string Data = "data";
        public const string ErrorID = "errorID";
        public const string Message = "message";
        public const string Active = "active";
        public const string Port = "port";
        public const string InstanceID = "instanceID";
        public const string WindowTitle = "windowTitle";

        public static readonly byte[] APINameBytes = Encoding.GetBytes(APIName);
        public static readonly byte[] APIVersionBytes = Encoding.GetBytes(APIVersion);
        public static readonly byte[] TimestampBytes = Encoding.GetBytes(Timestamp);
        public static readonly byte[] RequestIDBytes = Encoding.GetBytes(RequestID);
        public static readonly byte[] MessageTypeBytes = Encoding.GetBytes(MessageType);
        public static readonly byte[] DataBytes = Encoding.GetBytes(Data);
        public static readonly byte[] ErrorIDBytes = Encoding.GetBytes(ErrorID);
        public static readonly byte[] MessageBytes = Encoding.GetBytes(Message);
        public static readonly byte[] ActiveBytes = Encoding.GetBytes(Active);
        public static readonly byte[] PortBytes = Encoding.GetBytes(Port);
        public static readonly byte[] InstanceIDBytes = Encoding.GetBytes(InstanceID);
        public static readonly byte[] WindowTitleBytes = Encoding.GetBytes(WindowTitle);
    }
    /// <summary>
    /// Collection of very common message types.
    /// </summary>
    public static class MessageTypes
    {
        /// <summary>
        /// Special message type for API errors.
        /// </summary>
        public const string APIError = "APIError";
        /// <summary>
        /// Appears at the end of every event callback message type.
        /// </summary>
        public const string EventSuffix = "Event";

        /// <inheritdoc cref="APIError"/>
        public static readonly byte[] APIErrorBytes = Encoding.GetBytes(APIError);

        /// <inheritdoc cref="EventSuffix"/>
        public static readonly byte[] EventSuffixBytes = Encoding.GetBytes(EventSuffix);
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
    /// Which pool to use for constructing/renting/returning VTS Packets.
    /// </summary>
    /// <remarks>
    /// In some cases, you can replace it with a custom pool, using fields with <see cref="ThreadStaticAttribute"/>s.
    /// It will resolve contengency, if there is any, but will increase workload on <see cref="GC"/>.
    /// </remarks>
    public static VTSPool PacketPool { get; set; } = VTSPool.Global;
    /// <summary>
    /// Options to use for JSON serialization in <see cref="JsonSerializer"/>.
    /// </summary>
    public static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        AllowTrailingCommas = true,
        TypeInfoResolver = VTSJsonTypeInfoResolver.Instance,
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
        TypeInfoResolver = VTSJsonTypeInfoResolver.Instance,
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
    public static readonly JsonWriterOptions JsonWriterOptions = new()
    {
        Indented = false,
    };
}
