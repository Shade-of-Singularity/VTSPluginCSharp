//using System.Runtime.CompilerServices;
//using System.Text.Json;
//using System.Text.Json.Serialization;
//using VTSPlugin.Parsing;

//namespace VTSPlugin.Structs;

///// <remarks>
///// API docs: https://github.com/DenchiSoft/VTubeStudio#general-usage-advice
///// </remarks>
//public struct PostProcessingValue : IEquatable<PostProcessingValue>, IVTSJsonDeserializable, IVTSJsonSerializable, IDisposable
//{
//    [JsonPropertyName("configID")] public string? ConfigID { get; set; }
//    [JsonPropertyName("configValue")] public string? ConfigValue { get; set; }

//    /// <inheritdoc/>
//    public void Deserialize(scoped ref Utf8JsonReader reader)
//    {
//        if (reader.TokenType != JsonTokenType.StartObject)
//            VTSJsonHelpers.ThrowExpectedStartObject(reader.TokenType);

//        while (reader.Read())
//        {
//            switch (reader.TokenType)
//            {
//                case JsonTokenType.EndObject: return;
//                case JsonTokenType.PropertyName: break;
//                default: VTSJsonHelpers.ThrowExpectedPropertyName(reader.TokenType); break;
//            }

//            if (reader.ValueTextEquals("configID"u8))
//            {
//                reader.Read();
//                ConfigID = reader.GetString();
//            }
//            else if (reader.ValueTextEquals("configValue"u8))
//            {
//                reader.Read();
//                ConfigValue = reader.GetString();
//            }
//        }
//    }

//    /// <inheritdoc/>
//    public readonly void Serialize(Utf8JsonWriter writer)
//    {
//        writer.WriteStartObject();
//        writer.WriteString("configID"u8, ConfigID);
//        writer.WriteString("configValue"u8, ConfigValue);
//        writer.WriteEndObject();
//    }

//    /// <inheritdoc/>
//    public readonly bool Equals(PostProcessingValue other)
//    {
//        return other.ConfigID == ConfigID
//            && other.ConfigValue == ConfigValue;
//    }

//    /// <inheritdoc/>
//    public override readonly bool Equals(object? obj) => obj is PostProcessingValue value && Equals(value);

//    /// <inheritdoc/>
//    [MethodImpl(MethodImplOptions.AggressiveInlining)]
//    public static bool operator ==(PostProcessingValue left, PostProcessingValue right) => left.Equals(right);

//    /// <inheritdoc/>
//    [MethodImpl(MethodImplOptions.AggressiveInlining)]
//    public static bool operator !=(PostProcessingValue left, PostProcessingValue right) => !left.Equals(right);

//    /// <inheritdoc/>
//    public readonly override int GetHashCode() => ConfigID is null ? 0 : ConfigID.GetHashCode();

//    /// <inheritdoc/>
//    public readonly void Dispose() { }
//}
