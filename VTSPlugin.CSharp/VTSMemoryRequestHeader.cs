using System.Diagnostics.CodeAnalysis;
using System.Text.Json;

namespace VTSPlugin;

/// <summary>
/// Stores information about a request header.
/// </summary>
public readonly struct VTSMemoryRequestHeader
{
    public ReadOnlyMemory<byte> APINameBytes { get; init; }
    public ReadOnlyMemory<byte> APIVersionBytes { get; init; }
    public ReadOnlyMemory<byte> RequestIDBytes { get; init; }
    public ReadOnlyMemory<byte> MessageTypeBytes { get; init; }
    public VTSMemoryRequestHeader(ReadOnlyMemory<byte> memory)
    {
        if (memory.IsEmpty) return;

        Utf8JsonReader reader = new(memory.Span);
        while (reader.Read())
        {
            if (reader.TokenType != JsonTokenType.PropertyName)
                return;

            if (reader.ValueTextEquals(VTSAPI.JsonPropertyNames.APINameBytes.Span))
            {
                reader.Read();
                APINameBytes = reader.ValueMemory(memory);
            }
            else if (reader.ValueTextEquals(VTSAPI.JsonPropertyNames.APIVersionBytes.Span))
            {
                reader.Read();
                APIVersionBytes = reader.ValueMemory(memory);
            }
            else if (reader.ValueTextEquals(VTSAPI.JsonPropertyNames.RequestIDBytes.Span))
            {
                reader.Read();
                RequestIDBytes = reader.ValueMemory(memory);
            }
            else if (reader.ValueTextEquals(VTSAPI.JsonPropertyNames.MessageTypeBytes.Span))
            {
                reader.Read();
                MessageTypeBytes = reader.ValueMemory(memory);
            }
        }
    }
    /// <summary>
    /// Begins the packet, and encodes all the header information into it.
    /// </summary>
    public void Begin(Utf8JsonWriter writer)
    {
        writer.WriteStartObject();
        writer.WriteString(VTSAPI.JsonPropertyNames.APINameBytes, APINameBytes.Span);
        writer.WriteString(VTSAPI.JsonPropertyNames.APIVersionBytes, APIVersionBytes.Span);
        writer.WriteString(VTSAPI.JsonPropertyNames.RequestIDBytes, RequestIDBytes.Span);
        writer.WriteString(VTSAPI.JsonPropertyNames.MessageTypeBytes, MessageTypeBytes.Span);
    }
    /// <summary>
    /// Ends the header, usually by placing a closing bracket.
    /// </summary>
    [SuppressMessage("Performance", "CA1822:Mark members as static", Justification = "We might need it as an instance method in future updates.")]
    public void End(Utf8JsonWriter writer)
    {
        writer.WriteEndObject();
    }
}
