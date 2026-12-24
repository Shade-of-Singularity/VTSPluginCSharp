using System.Text.Json;
using System.Text.Json.Serialization;
using VTSPlugin.Parsing;

namespace VTSPlugin.Benchmarks;

/// <summary>
/// Data file of an average size, for testing serialization and deserialization.
/// </summary>
/// <remarks>
/// Contains an array field.
/// </remarks>
public struct VTSReferenceData : IDisposable // Mandatory per API.
{
    [JsonPropertyName("flag")] public bool Flag { get; set; }
    [JsonPropertyName("byte")] public byte Byte { get; set; }
    [JsonPropertyName("sbyte")] public sbyte SByte { get; set; }
    [JsonPropertyName("int16")] public short Int16 { get; set; }
    [JsonPropertyName("int32")] public int Int32 { get; set; }
    [JsonPropertyName("int64")] public long Int64 { get; set; }
    [JsonPropertyName("uint16")] public ushort UInt16 { get; set; }
    [JsonPropertyName("uint32")] public uint UInt32 { get; set; }
    [JsonPropertyName("uint64")] public ulong UInt64 { get; set; }
    [JsonPropertyName("single")] public float Single { get; set; }
    [JsonPropertyName("double")] public double Double { get; set; }
    [JsonPropertyName("decimal")] public decimal Decimal { get; set; }
    [JsonPropertyName("string")] public string? String { get; set; }
    [JsonPropertyName("strings")] public string?[]? Strings { get; set; }

    public readonly void Serialize(Utf8JsonWriter writer)
    {
        if (writer is null)
            throw new ArgumentNullException(nameof(writer));

        writer.WriteStartObject();
        writer.WriteString("vtsAPIName"u8, "APIName");
        writer.WriteString("vtsAPIVersion"u8, "APIVersion");
        writer.WriteString("requestID"u8, "RequestID");
        writer.WriteNumber("timestamp"u8, 123123123uL);
        writer.WriteString("messageType"u8, "RequestName");

        writer.WriteBoolean("flag"u8, Flag);
        writer.WriteNumber("byte"u8, Byte);
        writer.WriteNumber("sbyte"u8, SByte);
        writer.WriteNumber("int16"u8, Int16);
        writer.WriteNumber("int32"u8, Int32);
        writer.WriteNumber("int64"u8, Int64);
        writer.WriteNumber("uint16"u8, UInt16);
        writer.WriteNumber("uint32"u8, UInt32);
        writer.WriteNumber("uint64"u8, UInt64);
        writer.WriteNumber("single"u8, Single);
        writer.WriteNumber("double"u8, Double);
        writer.WriteNumber("decimal"u8, Decimal);
        writer.WriteString("string"u8, String);
        writer.WriteArray("strings"u8, Strings);
        writer.WriteEndObject();
    }
    public void Deserialize(scoped ref Utf8JsonReader reader)
    {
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
                case JsonTokenType.EndObject: return;
                case JsonTokenType.PropertyName: break;
                default: VTSJsonHelpers.ThrowExpectedPropertyNameOrEndObject(reader.TokenType); return;
            }

            if (reader.ValueTextEquals("vtsAPIName"u8))
            {
                reader.Read();
                reader.GetString();
            }
            else if (reader.ValueTextEquals("vtsAPIVersion"u8))
            {
                reader.Read();
                reader.GetString();
            }
            else if (reader.ValueTextEquals("requestID"u8))
            {
                reader.Read();
                reader.GetString();
            }
            else if (reader.ValueTextEquals("timestamp"u8))
            {
                reader.Read();
                reader.GetUInt64();
            }
            else if (reader.ValueTextEquals("messageType"u8))
            {
                reader.Read();
                reader.GetString();
            }

            else if (reader.ValueTextEquals("flag"u8))
            {
                reader.Read();
                Flag = reader.GetBoolean();
            }
            else if (reader.ValueTextEquals("byte"u8))
            {
                reader.Read();
                Byte = reader.GetByte();
            }
            else if (reader.ValueTextEquals("sbyte"u8))
            {
                reader.Read();
                SByte = reader.GetSByte();
            }
            else if (reader.ValueTextEquals("int16"u8))
            {
                reader.Read();
                Int16 = reader.GetInt16();
            }
            else if (reader.ValueTextEquals("int32"u8))
            {
                reader.Read();
                Int32 = reader.GetInt32();
            }
            else if (reader.ValueTextEquals("int64"u8))
            {
                reader.Read();
                Int64 = reader.GetInt64();
            }
            else if (reader.ValueTextEquals("uint16"u8))
            {
                reader.Read();
                UInt16 = reader.GetUInt16();
            }
            else if (reader.ValueTextEquals("uint32"u8))
            {
                reader.Read();
                UInt32 = reader.GetUInt32();
            }
            else if (reader.ValueTextEquals("uint64"u8))
            {
                reader.Read();
                UInt64 = reader.GetUInt64();
            }
            else if (reader.ValueTextEquals("single"u8))
            {
                reader.Read();
                Single = reader.GetSingle();
            }
            else if (reader.ValueTextEquals("double"u8))
            {
                reader.Read();
                Double = reader.GetDouble();
            }
            else if (reader.ValueTextEquals("decimal"u8))
            {
                reader.Read();
                Decimal = reader.GetDecimal();
            }
            else if (reader.ValueTextEquals("string"u8))
            {
                reader.Read();
                String = reader.GetString();
            }
            else if (reader.ValueTextEquals("strings"u8))
            {
                reader.Read();
                Strings = reader.ReadStringArray();
            }
        }
    }

    /// <inheritdoc/>
    public readonly void Dispose() { }
}
