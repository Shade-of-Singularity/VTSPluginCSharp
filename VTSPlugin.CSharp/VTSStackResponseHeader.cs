using System.Text.Json;

namespace VTSPlugin;

// TODO: Use also in discovery system.
public readonly ref struct VTSStackResponseHeader
{
    public ReadOnlySpan<byte> APIName { get; init; }
    public ReadOnlySpan<byte> APIVersion { get; init; }
    public ReadOnlySpan<byte> Timestamp { get; init; }
    public ReadOnlySpan<byte> RequestID { get; init; }
    public ReadOnlySpan<byte> MessageType { get; init; }
    public ReadOnlySpan<byte> Data { get; init; }
    public VTSStackResponseHeader(ReadOnlySpan<byte> span)
    {
        if (span.IsEmpty) return;

        Utf8JsonReader reader = new(span, VTSAPI.JsonReaderOptions);
        while (reader.Read())
        {
            if (reader.TokenType == JsonTokenType.PropertyName)
            {
                var name = reader.ValueSpan;
                if (name.SequenceEqual("apiName"u8))
                {
                    reader.Read();
                    APIName = reader.ValueSpan;
                }
                else if (name.SequenceEqual("apiVersion"u8))
                {
                    reader.Read();
                    APIVersion = reader.ValueSpan;
                }
                else if (name.SequenceEqual("timestamp"u8))
                {
                    reader.Read();
                    Timestamp = reader.ValueSpan;
                }
                else if (name.SequenceEqual("requestID"u8))
                {
                    reader.Read();
                    RequestID = reader.ValueSpan;
                }
                else if (name.SequenceEqual("messageType"u8))
                {
                    reader.Read();
                    MessageType = reader.ValueSpan;
                }
                else if (name.SequenceEqual("data"u8))
                {
                    reader.Read();
                    Data = reader.ValueSpan;
                }
            }
        }
    }
}
