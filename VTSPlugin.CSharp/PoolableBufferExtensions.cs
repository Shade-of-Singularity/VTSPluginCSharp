using System.Text.Json;
using VTSPlugin.Parsing;

namespace VTSPlugin;

/// <summary>
/// Useful extensions for working with <see cref="PoolableBuffer{T}"/>s and <see cref="PoolableBuffer{T}.Writer"/>s.
/// </summary>
public static class PoolableBufferExtensions
{
    /// <summary>
    /// Creates new <see cref="PoolableBuffer{T}.Writer"/> to write into a given <paramref name="buffer"/>.
    /// </summary>
    /// <returns>New <see cref="PoolableBuffer{T}.Writer"/>.</returns>
    public static PoolableBuffer<T>.Writer GetWriter<T>(ref this PoolableBuffer<T> buffer) => new(ref buffer, buffer.Count, 0, buffer.version);

    /// <summary>
    /// Reads an array of <see langword="string"/>s from <paramref name="reader"/> into <paramref name="buffer"/>.
    /// </summary>
    public static void ReadStringArray(scoped ref this PoolableBuffer<string?> buffer, scoped ref Utf8JsonReader reader)
    {
        ArrayReading: while (reader.Read())
        {
            switch (reader.TokenType)
            {
                case JsonTokenType.EndArray: break ArrayReading;
                case JsonTokenType.String: buffer.Push(reader.GetString()); continue;
                default: VTSJsonParsingHelpers.ThrowExpectedString(reader.TokenType); continue;
            }
        }

        reader.Read();
    }

    /// <summary>
    /// Reads an array of <see langword="string"/>s from <paramref name="reader"/> into <paramref name="writer"/>.
    /// </summary>
    public static void ReadStringArray(scoped ref PoolableBuffer<string?>.Writer writer, scoped ref Utf8JsonReader reader)
    {
        ArrayReading: while (reader.Read())
        {
            switch (reader.TokenType)
            {
                case JsonTokenType.EndArray: break ArrayReading;
                case JsonTokenType.String: writer.Push(reader.GetString()); continue;
                default: VTSJsonParsingHelpers.ThrowExpectedString(reader.TokenType); continue;
            }
        }

        reader.Read();
    }
}