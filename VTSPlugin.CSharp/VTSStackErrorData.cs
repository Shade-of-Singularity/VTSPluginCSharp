using System.Text.Json;

namespace VTSPlugin;

/// <summary>
/// Deserialization struct for deserializing APIError data.
/// </summary>
public readonly ref struct VTSStackErrorData
{
    public ErrorID ErrorID { get; init; } = ErrorID.None;
    public string? Message { get; init; }
    public VTSStackErrorData(ReadOnlySpan<byte> utf8json)
    {
        if (utf8json.IsEmpty) return;

        Utf8JsonReader reader = new(utf8json, VTSAPI.JsonReaderOptions);
        while (reader.Read())
        {
            if (reader.TokenType != JsonTokenType.PropertyName)
                continue;

            if (reader.ValueTextEquals(VTSAPI.JsonPropertyNames.ErrorIDBytes.Span))
            {
                reader.Read();
                ErrorID = reader.TryGetInt32(out int value) ? (ErrorID)value : ErrorID.None;
            }
            else if (reader.ValueTextEquals(VTSAPI.JsonPropertyNames.MessageBytes.Span))
            {
                reader.Read();
                Message = reader.GetString();
            }
        }
    }
}
