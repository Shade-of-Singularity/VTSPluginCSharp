using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using VTSPlugin.Parsing;

namespace VTSPlugin;

/// <summary>
/// Describes a state of a currently connected VTube Studio app.
/// </summary>
/// <remarks>
/// API guide: <see href="https://github.com/DenchiSoft/VTubeStudio#api-details"/>
/// </remarks>
internal struct VTSSlimAPIStateResponse : IVTSSlimJsonSerializable, IVTSSlimJsonDeserializable, IDisposable
{
    [JsonPropertyName("active")]
    public bool Active { get; set; }

    [JsonPropertyName("vTubeStudioVersion")]
    public VTSSlimString VTubeStudioVersion { get; set; }

    [JsonPropertyName("currentSessionAuthenticated")]
    public bool CurrentSessionAuthenticated { get; set; }

    /// <inheritdoc/>
    public readonly void Dispose() { }

    /// <inheritdoc/>
    public readonly void Serialize(Utf8JsonWriter writer)
    {
        writer.WriteStartObject();
        writer.WriteBoolean("active"u8, Active);
        writer.WriteString("vTubeStudioVersion"u8, VTubeStudioVersion);
        writer.WriteBoolean("currentSessionAuthenticated"u8, CurrentSessionAuthenticated);
        writer.WriteEndObject();
    }

    /// <inheritdoc/>
    public void Deserialize(ref Utf8JsonReader reader, byte[] utf8Bytes)
    {
        ResetHelper();
        switch (reader.TokenType)
        {
            case JsonTokenType.Null: return;
            case JsonTokenType.StartObject: break;
            default: VTSJsonHelpers.ThrowExpectedStartObjectOrNull(reader.TokenType); return;
        }

        while (reader.Read())
        {
            switch (reader.TokenType)
            {
                case JsonTokenType.EndObject: reader.Read(); return;
                case JsonTokenType.PropertyName: reader.Read(); break;
                default: VTSJsonHelpers.ThrowExpectedPropertyNameOrEndObject(reader.TokenType); return;
            }

            if (reader.ValueTextEquals("active"u8))
            {
                Active = reader.GetBoolean();
            }
            else if (reader.ValueTextEquals("vTubeStudioVersion"u8))
            {
                VTubeStudioVersion = reader.GetSlimString(utf8Bytes);
            }
            else if (reader.ValueTextEquals("currentSessionAuthenticated"u8))
            {
                CurrentSessionAuthenticated = reader.GetBoolean();
            }
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void ResetHelper()
    {
        Active = default;
        VTubeStudioVersion = default;
        CurrentSessionAuthenticated = default;
    }
}
