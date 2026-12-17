using System.Runtime.CompilerServices;
using System.Text.Json;
using VTSPlugin.Parsing;

namespace VTSPlugin;

/// <summary>
/// Useful extensions for working with <see cref="PoolableBuffer{T}"/>s and <see cref="PoolableBuffer{T}.Writer"/>s.
/// </summary>
public static class PoolableBufferExtensions
{
    /// <summary>
    /// Reads an array of <see langword="string"/>s from <paramref name="reader"/> into <paramref name="buffer"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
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
}