using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using VTSPlugin.Pooling;

namespace VTSPlugin.Requests;

//[VTSGenerateJsonPropertyNames(typeof(VTSAPIStateResponse))]
public readonly partial struct VTSStructAPIStateResponse : IVTSPreservable<VTSAPIStateResponse>, IDisposable
{
    [JsonPropertyName(VTSAPIStateResponse.JsonPropertyNames.Active)] public bool Active { get; init; }
    [JsonPropertyName(VTSAPIStateResponse.JsonPropertyNames.VTubeStudioVersion)] public string? VTubeStudioVersion { get; init; }
    [JsonPropertyName(VTSAPIStateResponse.JsonPropertyNames.CurrentSessionAuthenticated)] public bool CurrentSessionAuthenticated { get; init; }
    public VTSStructAPIStateResponse(ReadOnlySpan<byte> utf8json)
    {
        if (utf8json.IsEmpty) return;

        Utf8JsonReader reader = new(utf8json);
        while (reader.Read())
        {
            if (reader.TokenType != JsonTokenType.PropertyName)
                return;

            if (reader.ValueTextEquals(VTSAPIStateResponse.JsonPropertyNames.ActiveBytes.Span))
            {
                reader.Read();
                Active = reader.GetBoolean();
            }
            if (reader.ValueTextEquals(VTSAPIStateResponse.JsonPropertyNames.VTubeStudioVersionBytes.Span))
            {
                reader.Read();
                VTubeStudioVersion = reader.GetString();
            }
            if (reader.ValueTextEquals(VTSAPIStateResponse.JsonPropertyNames.CurrentSessionAuthenticatedBytes.Span))
            {
                reader.Read();
                CurrentSessionAuthenticated = reader.GetBoolean();
            }
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public VTSAPIStateResponse Rent() => CopyTo(VTSPool.Rent<VTSAPIStateResponse>());

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public VTSAPIStateResponse Preserve() => CopyTo(new());
    public VTSAPIStateResponse CopyTo(VTSAPIStateResponse value)
    {
        value.Active = Active;
        value.VTubeStudioVersion = VTubeStudioVersion;
        value.CurrentSessionAuthenticated = CurrentSessionAuthenticated;
        return value;
    }

    public void Dispose() { }
}

/// <summary>
/// Describes a state of a currently connected VTube Studio app.
/// </summary>
/// <remarks>
/// API guide: <see href="https://github.com/DenchiSoft/VTubeStudio#api-details"/>
/// </remarks>
//[VTSGenerateJsonPropertyNames]
[VTSJsonConstructibleWith(nameof(JsonConstruct))]
public sealed partial class VTSAPIStateResponse : VTSPacketData
{
    public bool Active { get; set; }
    public string? VTubeStudioVersion { get; set; }
    public bool CurrentSessionAuthenticated { get; set; }

    /// <inheritdoc/>
    public override void Reset()
    {
        Active = default;
        VTubeStudioVersion = default;
        CurrentSessionAuthenticated = default;
    }

    /// <seealso cref="VTSJsonConstructibleWithAttribute"/>
    static object JsonConstruct() => VTSPool.Rent<VTSAuthenticationRequest>();

    public static class JsonPropertyNames
    {
        public const string Active = "active";
        public const string VTubeStudioVersion = "vTubeStudioVersion";
        public const string CurrentSessionAuthenticated = "currentSessionAuthenticated";

        public static readonly ReadOnlyMemory<byte> ActiveBytes = VTSAPI.Encoding.GetBytes(Active);
        public static readonly ReadOnlyMemory<byte> VTubeStudioVersionBytes = VTSAPI.Encoding.GetBytes(VTubeStudioVersion);
        public static readonly ReadOnlyMemory<byte> CurrentSessionAuthenticatedBytes = VTSAPI.Encoding.GetBytes(CurrentSessionAuthenticated);
    }
}