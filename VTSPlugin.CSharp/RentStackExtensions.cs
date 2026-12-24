using System.Text.Json;
using VTSPlugin.Parsing;

namespace VTSPlugin;

/// <summary>
/// Useful extensions for working with <see cref="RentStack{T}"/>s.
/// </summary>
public static class RentStackExtensions
{
    /// <summary>
    /// Reads an array of <see langword="bool"/>s from <paramref name="reader"/> into <paramref name="stack"/>.
    /// </summary>
    public static void GetArray(this ref RentStack<bool> stack, scoped ref Utf8JsonReader reader)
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
                        case JsonTokenType.Number: stack.Push(reader.GetBoolean()); continue;
                        default: VTSJsonHelpers.ThrowExpectedBoolean(reader.TokenType); continue;
                    }
                }
                break;
            default: VTSJsonHelpers.ThrowExpectedArray(reader.TokenType); break;
        }
        reader.Read();
    }

    /// <summary>
    /// Reads an array of <see langword="byte"/>s from <paramref name="reader"/> into <paramref name="stack"/>.
    /// </summary>
    public static void GetArray(this ref RentStack<byte> stack, scoped ref Utf8JsonReader reader)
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
                        case JsonTokenType.Number: stack.Push(reader.GetByte()); continue;
                        default: VTSJsonHelpers.ThrowExpectedNumber(reader.TokenType); continue;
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
    public static void GetArray(scoped ref this RentStack<sbyte> buffer, scoped ref Utf8JsonReader reader)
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
                        default: VTSJsonHelpers.ThrowExpectedNumber(reader.TokenType); continue;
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
    public static void GetArray(scoped ref this RentStack<short> buffer, scoped ref Utf8JsonReader reader)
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
                        default: VTSJsonHelpers.ThrowExpectedNumber(reader.TokenType); continue;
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
    public static void GetArray(scoped ref this RentStack<int> buffer, scoped ref Utf8JsonReader reader)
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
                        default: VTSJsonHelpers.ThrowExpectedNumber(reader.TokenType); continue;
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
    public static void GetArray(scoped ref this RentStack<long> buffer, scoped ref Utf8JsonReader reader)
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
                        default: VTSJsonHelpers.ThrowExpectedNumber(reader.TokenType); continue;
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
    public static void GetArray(scoped ref this RentStack<ushort> buffer, scoped ref Utf8JsonReader reader)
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
                        default: VTSJsonHelpers.ThrowExpectedNumber(reader.TokenType); continue;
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
    public static void GetArray(scoped ref this RentStack<uint> buffer, scoped ref Utf8JsonReader reader)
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
                        default: VTSJsonHelpers.ThrowExpectedNumber(reader.TokenType); continue;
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
    public static void GetArray(scoped ref this RentStack<ulong> buffer, scoped ref Utf8JsonReader reader)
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
                        default: VTSJsonHelpers.ThrowExpectedNumber(reader.TokenType); continue;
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
    public static void GetArray(scoped ref this RentStack<float> buffer, scoped ref Utf8JsonReader reader)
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
                        default: VTSJsonHelpers.ThrowExpectedNumber(reader.TokenType); continue;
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
    public static void GetArray(scoped ref this RentStack<double> buffer, scoped ref Utf8JsonReader reader)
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
                        default: VTSJsonHelpers.ThrowExpectedNumber(reader.TokenType); continue;
                    }
                }
                break;
            default: VTSJsonHelpers.ThrowExpectedArray(reader.TokenType); break;
        }
        reader.Read();
    }

    /// <summary>
    /// Reads an array of <see langword="decimal"/>s from <paramref name="reader"/> into <paramref name="buffer"/>.
    /// </summary>
    public static void GetArray(scoped ref this RentStack<decimal> buffer, scoped ref Utf8JsonReader reader)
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
                        case JsonTokenType.Number: buffer.Push(reader.GetDecimal()); continue;
                        default: VTSJsonHelpers.ThrowExpectedNumber(reader.TokenType); continue;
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
    public static void GetArray(scoped ref this RentStack<string?> buffer, scoped ref Utf8JsonReader reader)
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
                        case JsonTokenType.Null: break;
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
    public static void GetArray<T>(scoped ref this RentStack<T> buffer, scoped ref Utf8JsonReader reader) where T : IVTSJsonDeserializable, new()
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
                        case JsonTokenType.Null: break;
                        case JsonTokenType.StartObject: break;
                        default: VTSJsonHelpers.ThrowExpectedStartObjectOrNull(reader.TokenType); continue;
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