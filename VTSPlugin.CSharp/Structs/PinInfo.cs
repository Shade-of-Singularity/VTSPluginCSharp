//using System.Runtime.CompilerServices;
//using System.Text.Json;
//using System.Text.Json.Serialization;
//using VTSPlugin.Parsing;

//namespace VTSPlugin.Structs;

///// <remarks>
///// API docs: https://github.com/DenchiSoft/VTubeStudio#pinning-to-a-specific-position
///// </remarks>
//public struct PinInfo : IEquatable<PinInfo>, IVTSJsonDeserializable, IVTSJsonSerializable, IDisposable
//{
//    [JsonPropertyName("modelID")] public string? ModelID { get; set; }
//    [JsonPropertyName("artMeshID")] public string? ArtMeshID { get; set; }
//    // Note: Some fields are missing.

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

//            if (reader.ValueTextEquals("modelID"u8))
//            {
//                reader.Read();
//                ModelID = reader.GetString();
//            }
//            else if (reader.ValueTextEquals("artMeshID"u8))
//            {
//                reader.Read();
//                ArtMeshID = reader.GetString();
//            }
//        }
//    }

//    /// <inheritdoc/>
//    public readonly void Serialize(Utf8JsonWriter writer)
//    {
//        writer.WriteStartObject();
//        writer.WriteString("modelID"u8, ModelID);
//        writer.WriteString("artMeshID"u8, ArtMeshID);
//        writer.WriteEndObject();
//    }

//    /// <inheritdoc/>
//    public readonly bool Equals(PinInfo other)
//    {
//        return other.ModelID == ModelID
//            && other.ArtMeshID == ArtMeshID;
//    }

//    /// <inheritdoc/>
//    public override readonly bool Equals(object? obj) => obj is PinInfo value && Equals(value);

//    /// <inheritdoc/>
//    [MethodImpl(MethodImplOptions.AggressiveInlining)]
//    public static bool operator ==(PinInfo left, PinInfo right) => left.Equals(right);

//    /// <inheritdoc/>
//    [MethodImpl(MethodImplOptions.AggressiveInlining)]
//    public static bool operator !=(PinInfo left, PinInfo right) => !left.Equals(right);

//    /// <inheritdoc/>
//    public readonly override int GetHashCode() => HashCode.Combine(ModelID, ArtMeshID);

//    /// <inheritdoc/>
//    public readonly void Dispose() { }
//}
