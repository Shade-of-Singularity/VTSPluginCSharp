using System.Runtime.CompilerServices;
using System.Text.Json;

namespace VTSPlugin;

public static class JsonReaderHelpers
{
    /// <summary>
    /// Similar to <see cref="Utf8JsonReader.ValueSpan"/>, but cuts memory used in <paramref name="reader"/> instead.
    /// </summary>
    /// <remarks>
    /// Works only on current token/value.
    /// To copy entire object/array, use <see cref="ObjectMemory(ref Utf8JsonReader, ReadOnlyMemory{byte})"/> instead.
    /// </remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyMemory<byte> ValueMemory(this scoped ref readonly Utf8JsonReader reader, ReadOnlyMemory<byte> memory)
    {
        int length = reader.ValueSpan.Length;
        int offset = reader.TokenType == JsonTokenType.String ? 1 : 0;
        return memory.Slice((int)reader.TokenStartIndex + offset, length);
    }

    /// <summary>
    /// Reads through <paramref name="reader"/> (and modifies <paramref name="reader"/>) to find the end of a current object/array.
    /// Then returns segment of <paramref name="memory"/>, covering said object/array.
    /// </summary>
    /// <remarks>
    /// <paramref name="reader"/> should start at either <see cref="JsonTokenType.StartArray"/> or <see cref="JsonTokenType.StartObject"/>.
    /// Otherwise falls back to <see cref="ValueMemory(ref readonly Utf8JsonReader, ReadOnlyMemory{byte})"/> instead.
    /// </remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyMemory<byte> ObjectMemory(this scoped ref Utf8JsonReader reader, ReadOnlyMemory<byte> memory) => reader.TokenType switch
    {
        JsonTokenType.StartObject => ObjectMemoryInternal(ref reader, memory),
        JsonTokenType.StartArray => ArrayMemoryInternal(ref reader, memory),
        _ => ValueMemory(in reader, memory)
    };

    static ReadOnlyMemory<byte> ArrayMemoryInternal(this scoped ref Utf8JsonReader reader, ReadOnlyMemory<byte> memory)
    {
        int indentation = 1; // Assumes that it starts on a Start token.
        int start = checked((int)reader.TokenStartIndex);
        while (reader.Read())
        {
            switch (reader.TokenType)
            {
                case JsonTokenType.StartArray:
                    indentation++;
                    break;
                case JsonTokenType.EndArray:
                    indentation--;
                    if (indentation == 0)
                    {
                        const int EndTokenSize = 1;
                        int length = checked((int)reader.TokenStartIndex + EndTokenSize) - start;
                        return memory.Slice(start, length);
                    }
                    break;
            }
        }
        throw new JsonException($"Array ended unexpectedly.");
    }

    static ReadOnlyMemory<byte> ObjectMemoryInternal(this scoped ref Utf8JsonReader reader, ReadOnlyMemory<byte> memory)
    {
        int indentation = 1; // Assumes that it starts on a Start token.
        int start = checked((int)reader.TokenStartIndex);
        while (reader.Read())
        {
            switch (reader.TokenType)
            {
                case JsonTokenType.StartObject:
                    indentation++;
                    break;
                case JsonTokenType.EndObject:
                    indentation--;
                    if (indentation == 0)
                    {
                        const int EndTokenSize = 1;
                        int length = checked((int)reader.TokenStartIndex + EndTokenSize) - start;
                        return memory.Slice(start, length);
                    }
                    break;
            }
        }
        throw new JsonException($"Object ended unexpectedly.");
    }
}