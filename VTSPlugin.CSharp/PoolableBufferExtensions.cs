using System.Text.Json;
using VTSPlugin.Parsing;

namespace VTSPlugin;

/// <summary>
/// Useful extensions for working with <see cref="PoolableBuffer{T}"/>s and <see cref="PoolableBuffer{T}.Writer"/>s.
/// </summary>
public static class PoolableBufferExtensions
{
    /// <summary>
    /// Reads an array of <see langword="byte"/>s from <paramref name="reader"/> into <paramref name="buffer"/>.
    /// </summary>
    public static void ReadArray(scoped ref this PoolableBuffer<byte> buffer, scoped ref Utf8JsonReader reader)
    {
        switch (reader.TokenType)
        {
            case JsonTokenType.Null: break;
            case JsonTokenType.StartArray:
                ArrayReading: while (reader.Read())
                {
                    switch (reader.TokenType)
                    {
                        case JsonTokenType.EndArray: break ArrayReading;
                        case JsonTokenType.Number: buffer.Push(reader.GetByte()); continue;
                        default: VTSJsonHelpers.ThrowExpectedString(reader.TokenType); continue;
                    }
                }
                break;
            default: VTSJsonHelpers.ThrowExpectedArray(reader.TokenType); break;
        }
        reader.Read();
    }

    /// <summary>
    /// Reads an array of <see langword="sbyte"/>s from <paramref name="reader"/> into <paramref name="buffer"/>.
    /// </summary>
    public static void ReadArray(scoped ref this PoolableBuffer<sbyte> buffer, scoped ref Utf8JsonReader reader)
    {
        switch (reader.TokenType)
        {
            case JsonTokenType.Null: break;
            case JsonTokenType.StartArray:
                ArrayReading: while (reader.Read())
                {
                    switch (reader.TokenType)
                    {
                        case JsonTokenType.EndArray: break ArrayReading;
                        case JsonTokenType.Number: buffer.Push(reader.GetSByte()); continue;
                        default: VTSJsonHelpers.ThrowExpectedString(reader.TokenType); continue;
                    }
                }
                break;
            default: VTSJsonHelpers.ThrowExpectedArray(reader.TokenType); break;
        }
        reader.Read();
    }

    /// <summary>
    /// Reads an array of <see langword="short"/>s from <paramref name="reader"/> into <paramref name="buffer"/>.
    /// </summary>
    public static void ReadArray(scoped ref this PoolableBuffer<short> buffer, scoped ref Utf8JsonReader reader)
    {
        switch (reader.TokenType)
        {
            case JsonTokenType.Null: break;
            case JsonTokenType.StartArray:
                ArrayReading: while (reader.Read())
                {
                    switch (reader.TokenType)
                    {
                        case JsonTokenType.EndArray: break ArrayReading;
                        case JsonTokenType.Number: buffer.Push(reader.GetInt16()); continue;
                        default: VTSJsonHelpers.ThrowExpectedString(reader.TokenType); continue;
                    }
                }
                break;
            default: VTSJsonHelpers.ThrowExpectedArray(reader.TokenType); break;
        }
        reader.Read();
    }

    /// <summary>
    /// Reads an array of <see langword="int"/>s from <paramref name="reader"/> into <paramref name="buffer"/>.
    /// </summary>
    public static void ReadArray(scoped ref this PoolableBuffer<int> buffer, scoped ref Utf8JsonReader reader)
    {
        switch (reader.TokenType)
        {
            case JsonTokenType.Null: break;
            case JsonTokenType.StartArray:
                ArrayReading: while (reader.Read())
                {
                    switch (reader.TokenType)
                    {
                        case JsonTokenType.EndArray: break ArrayReading;
                        case JsonTokenType.Number: buffer.Push(reader.GetInt32()); continue;
                        default: VTSJsonHelpers.ThrowExpectedString(reader.TokenType); continue;
                    }
                }
                break;
            default: VTSJsonHelpers.ThrowExpectedArray(reader.TokenType); break;
        }
        reader.Read();
    }

    /// <summary>
    /// Reads an array of <see langword="long"/>s from <paramref name="reader"/> into <paramref name="buffer"/>.
    /// </summary>
    public static void ReadArray(scoped ref this PoolableBuffer<long> buffer, scoped ref Utf8JsonReader reader)
    {
        switch (reader.TokenType)
        {
            case JsonTokenType.Null: break;
            case JsonTokenType.StartArray:
                ArrayReading: while (reader.Read())
                {
                    switch (reader.TokenType)
                    {
                        case JsonTokenType.EndArray: break ArrayReading;
                        case JsonTokenType.Number: buffer.Push(reader.GetInt64()); continue;
                        default: VTSJsonHelpers.ThrowExpectedString(reader.TokenType); continue;
                    }
                }
                break;
            default: VTSJsonHelpers.ThrowExpectedArray(reader.TokenType); break;
        }
        reader.Read();
    }

    /// <summary>
    /// Reads an array of <see langword="ushort"/>s from <paramref name="reader"/> into <paramref name="buffer"/>.
    /// </summary>
    public static void ReadArray(scoped ref this PoolableBuffer<ushort> buffer, scoped ref Utf8JsonReader reader)
    {
        switch (reader.TokenType)
        {
            case JsonTokenType.Null: break;
            case JsonTokenType.StartArray:
                ArrayReading: while (reader.Read())
                {
                    switch (reader.TokenType)
                    {
                        case JsonTokenType.EndArray: break ArrayReading;
                        case JsonTokenType.Number: buffer.Push(reader.GetUInt16()); continue;
                        default: VTSJsonHelpers.ThrowExpectedString(reader.TokenType); continue;
                    }
                }
                break;
            default: VTSJsonHelpers.ThrowExpectedArray(reader.TokenType); break;
        }
        reader.Read();
    }

    /// <summary>
    /// Reads an array of <see langword="uint"/>s from <paramref name="reader"/> into <paramref name="buffer"/>.
    /// </summary>
    public static void ReadArray(scoped ref this PoolableBuffer<uint> buffer, scoped ref Utf8JsonReader reader)
    {
        switch (reader.TokenType)
        {
            case JsonTokenType.Null: break;
            case JsonTokenType.StartArray:
                ArrayReading: while (reader.Read())
                {
                    switch (reader.TokenType)
                    {
                        case JsonTokenType.EndArray: break ArrayReading;
                        case JsonTokenType.Number: buffer.Push(reader.GetUInt32()); continue;
                        default: VTSJsonHelpers.ThrowExpectedString(reader.TokenType); continue;
                    }
                }
                break;
            default: VTSJsonHelpers.ThrowExpectedArray(reader.TokenType); break;
        }
        reader.Read();
    }

    /// <summary>
    /// Reads an array of <see langword="ulong"/>s from <paramref name="reader"/> into <paramref name="buffer"/>.
    /// </summary>
    public static void ReadArray(scoped ref this PoolableBuffer<ulong> buffer, scoped ref Utf8JsonReader reader)
    {
        switch (reader.TokenType)
        {
            case JsonTokenType.Null: break;
            case JsonTokenType.StartArray:
                ArrayReading: while (reader.Read())
                {
                    switch (reader.TokenType)
                    {
                        case JsonTokenType.EndArray: break ArrayReading;
                        case JsonTokenType.Number: buffer.Push(reader.GetUInt64()); continue;
                        default: VTSJsonHelpers.ThrowExpectedString(reader.TokenType); continue;
                    }
                }
                break;
            default: VTSJsonHelpers.ThrowExpectedArray(reader.TokenType); break;
        }
        reader.Read();
    }

    /// <summary>
    /// Reads an array of <see langword="float"/>s from <paramref name="reader"/> into <paramref name="buffer"/>.
    /// </summary>
    public static void ReadArray(scoped ref this PoolableBuffer<float> buffer, scoped ref Utf8JsonReader reader)
    {
        switch (reader.TokenType)
        {
            case JsonTokenType.Null: break;
            case JsonTokenType.StartArray:
                ArrayReading: while (reader.Read())
                {
                    switch (reader.TokenType)
                    {
                        case JsonTokenType.EndArray: break ArrayReading;
                        case JsonTokenType.Number: buffer.Push(reader.GetSingle()); continue;
                        default: VTSJsonHelpers.ThrowExpectedString(reader.TokenType); continue;
                    }
                }
                break;
            default: VTSJsonHelpers.ThrowExpectedArray(reader.TokenType); break;
        }
        reader.Read();
    }

    /// <summary>
    /// Reads an array of <see langword="double"/>s from <paramref name="reader"/> into <paramref name="buffer"/>.
    /// </summary>
    public static void ReadArray(scoped ref this PoolableBuffer<double> buffer, scoped ref Utf8JsonReader reader)
    {
        switch (reader.TokenType)
        {
            case JsonTokenType.Null: break;
            case JsonTokenType.StartArray:
                ArrayReading: while (reader.Read())
                {
                    switch (reader.TokenType)
                    {
                        case JsonTokenType.EndArray: break ArrayReading;
                        case JsonTokenType.Number: buffer.Push(reader.GetDouble()); continue;
                        default: VTSJsonHelpers.ThrowExpectedString(reader.TokenType); continue;
                    }
                }
                break;
            default: VTSJsonHelpers.ThrowExpectedArray(reader.TokenType); break;
        }
        reader.Read();
    }

    /// <summary>
    /// Reads an array of <see langword="string"/>s from <paramref name="reader"/> into <paramref name="buffer"/>.
    /// </summary>
    public static void ReadArray(scoped ref this PoolableBuffer<string?> buffer, scoped ref Utf8JsonReader reader)
    {
        switch (reader.TokenType)
        {
            case JsonTokenType.Null: break;
            case JsonTokenType.StartArray:
                ArrayReading: while (reader.Read())
                {
                    switch (reader.TokenType)
                    {
                        case JsonTokenType.EndArray: break ArrayReading;
                        case JsonTokenType.String: buffer.Push(reader.GetString()); continue;
                        default: VTSJsonHelpers.ThrowExpectedString(reader.TokenType); continue;
                    }
                }
                break;
            default: VTSJsonHelpers.ThrowExpectedArray(reader.TokenType); break;
        }
        reader.Read();
    }

    /// <summary>
    /// Reads an array of JSON objects, as type <typeparamref name="T"/>.
    /// </summary>
    public static void ReadArray<T>(scoped ref this PoolableBuffer<T> buffer, scoped ref Utf8JsonReader reader) where T : IVTSJsonDeserializable, new()
    {
        switch (reader.TokenType)
        {
            case JsonTokenType.Null: break;
            case JsonTokenType.StartArray:
                ArrayReading: while (reader.Read())
                {
                    switch (reader.TokenType)
                    {
                        case JsonTokenType.EndArray: break ArrayReading;
                        case JsonTokenType.StartObject: break;
                        default: VTSJsonHelpers.ThrowExpectedString(reader.TokenType); continue;
                    }

                    T item = new();
                    item.Deserialize(ref reader);
                    buffer.Push(in item);
                }
                break;
            default: VTSJsonHelpers.ThrowExpectedArray(reader.TokenType); break;
        }
        reader.Read();
    }
}