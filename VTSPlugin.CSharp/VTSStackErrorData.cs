using System.Text.Json;

namespace VTSPlugin;

/// <summary>
/// Deserialization struct for deserializing APIError data.
/// </summary>
public readonly ref struct VTSStackErrorData
{
    public ErrorID ErrorID { get; init; } = ErrorID.None;
    public string? Message { get; init; }
    public VTSStackErrorData(ReadOnlySpan<byte> utf8Json)
    {
        if (utf8Json.IsEmpty) return;

        Utf8JsonReader reader = new(utf8Json, VTSAPI.JsonReaderOptions);
        while (reader.Read())
        {
            if (reader.TokenType != JsonTokenType.PropertyName)
                continue;

            if (reader.ValueTextEquals("errorID"u8))
            {
                reader.Read();
                ErrorID = (ErrorID)reader.GetInt32();
            }
            else if (reader.ValueTextEquals("message"u8))
            {
                reader.Read();
                Message = reader.GetString();
            }
        }
    }
}
