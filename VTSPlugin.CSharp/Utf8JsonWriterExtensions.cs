using System.Runtime.CompilerServices;
using System.Text.Json;

namespace VTSPlugin;

/// <summary>
/// Useful extensions for working with <see cref="Utf8JsonWriter"/>s.
/// </summary>
public static class Utf8JsonWriterExtensions
{
    extension(Utf8JsonWriter writer)
    {
        /// <inheritdoc cref="WriteArray(Utf8JsonWriter, ReadOnlySpan{byte}, byte[])"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteArray(string propertyName, byte[]? bytes)
        {
            if (bytes?.Length > 0)
            {
                writer.WriteStartArray(propertyName);
                for (int i = 0; i < bytes.Length; i++)
                    writer.WriteNumberValue(bytes[i]);
                writer.WriteEndArray();
            }
        }
        /// <inheritdoc cref="WriteArray(Utf8JsonWriter, ReadOnlySpan{byte}, byte[])"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteArray(ReadOnlySpan<char> propertyName, byte[]? bytes)
        {
            if (bytes?.Length > 0)
            {
                writer.WriteStartArray(propertyName);
                for (int i = 0; i < bytes.Length; i++)
                    writer.WriteNumberValue(bytes[i]);
                writer.WriteEndArray();
            }
        }
        /// <inheritdoc cref="WriteArray(Utf8JsonWriter, ReadOnlySpan{byte}, byte[])"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteArray(JsonEncodedText propertyName, byte[]? bytes)
        {
            if (bytes?.Length > 0)
            {
                writer.WriteStartArray(propertyName);
                for (int i = 0; i < bytes.Length; i++)
                    writer.WriteNumberValue(bytes[i]);
                writer.WriteEndArray();
            }
        }
        /// <summary>
        /// Writes all bytes from the <paramref name="bytes"/> array.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteArray(ReadOnlySpan<byte> utf8PropertyName, byte[]? bytes)
        {
            if (bytes?.Length > 0)
            {
                writer.WriteStartArray(utf8PropertyName);
                for (int i = 0; i < bytes.Length; i++)
                    writer.WriteNumberValue(bytes[i]);
                writer.WriteEndArray();
            }
        }



        /// <inheritdoc cref="WriteArray(Utf8JsonWriter, ReadOnlySpan{byte}, sbyte[])"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteArray(string propertyName, sbyte[]? bytes)
        {
            if (bytes?.Length > 0)
            {
                writer.WriteStartArray(propertyName);
                for (int i = 0; i < bytes.Length; i++)
                    writer.WriteNumberValue(bytes[i]);
                writer.WriteEndArray();
            }
        }
        /// <inheritdoc cref="WriteArray(Utf8JsonWriter, ReadOnlySpan{byte}, sbyte[])"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteArray(ReadOnlySpan<char> propertyName, sbyte[]? bytes)
        {
            if (bytes?.Length > 0)
            {
                writer.WriteStartArray(propertyName);
                for (int i = 0; i < bytes.Length; i++)
                    writer.WriteNumberValue(bytes[i]);
                writer.WriteEndArray();
            }
        }
        /// <inheritdoc cref="WriteArray(Utf8JsonWriter, ReadOnlySpan{byte}, sbyte[])"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteArray(JsonEncodedText propertyName, sbyte[]? bytes)
        {
            if (bytes?.Length > 0)
            {
                writer.WriteStartArray(propertyName);
                for (int i = 0; i < bytes.Length; i++)
                    writer.WriteNumberValue(bytes[i]);
                writer.WriteEndArray();
            }
        }
        /// <summary>
        /// Writes all bytes from the <paramref name="bytes"/> array.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteArray(ReadOnlySpan<byte> utf8PropertyName, sbyte[]? bytes)
        {
            if (bytes?.Length > 0)
            {
                writer.WriteStartArray(utf8PropertyName);
                for (int i = 0; i < bytes.Length; i++)
                    writer.WriteNumberValue(bytes[i]);
                writer.WriteEndArray();
            }
        }



        /// <inheritdoc cref="WriteArray(Utf8JsonWriter, ReadOnlySpan{byte}, short[])"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteArray(string propertyName, short[]? numbers)
        {
            if (numbers?.Length > 0)
            {
                writer.WriteStartArray(propertyName);
                for (int i = 0; i < numbers.Length; i++)
                    writer.WriteNumberValue(numbers[i]);
                writer.WriteEndArray();
            }
        }
        /// <inheritdoc cref="WriteArray(Utf8JsonWriter, ReadOnlySpan{byte}, short[])"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteArray(ReadOnlySpan<char> propertyName, short[]? numbers)
        {
            if (numbers?.Length > 0)
            {
                writer.WriteStartArray(propertyName);
                for (int i = 0; i < numbers.Length; i++)
                    writer.WriteNumberValue(numbers[i]);
                writer.WriteEndArray();
            }
        }
        /// <inheritdoc cref="WriteArray(Utf8JsonWriter, ReadOnlySpan{byte}, short[])"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteArray(JsonEncodedText propertyName, short[]? numbers)
        {
            if (numbers?.Length > 0)
            {
                writer.WriteStartArray(propertyName);
                for (int i = 0; i < numbers.Length; i++)
                    writer.WriteNumberValue(numbers[i]);
                writer.WriteEndArray();
            }
        }
        /// <summary>
        /// Writes all numbers from the <paramref name="numbers"/> array.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteArray(ReadOnlySpan<byte> utf8PropertyName, short[]? numbers)
        {
            if (numbers?.Length > 0)
            {
                writer.WriteStartArray(utf8PropertyName);
                for (int i = 0; i < numbers.Length; i++)
                    writer.WriteNumberValue(numbers[i]);
                writer.WriteEndArray();
            }
        }



        /// <inheritdoc cref="WriteArray(Utf8JsonWriter, ReadOnlySpan{byte}, ushort[])"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteArray(string propertyName, ushort[]? numbers)
        {
            if (numbers?.Length > 0)
            {
                writer.WriteStartArray(propertyName);
                for (int i = 0; i < numbers.Length; i++)
                    writer.WriteNumberValue(numbers[i]);
                writer.WriteEndArray();
            }
        }
        /// <inheritdoc cref="WriteArray(Utf8JsonWriter, ReadOnlySpan{byte}, ushort[])"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteArray(ReadOnlySpan<char> propertyName, ushort[]? numbers)
        {
            if (numbers?.Length > 0)
            {
                writer.WriteStartArray(propertyName);
                for (int i = 0; i < numbers.Length; i++)
                    writer.WriteNumberValue(numbers[i]);
                writer.WriteEndArray();
            }
        }
        /// <inheritdoc cref="WriteArray(Utf8JsonWriter, ReadOnlySpan{byte}, ushort[])"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteArray(JsonEncodedText propertyName, ushort[]? numbers)
        {
            if (numbers?.Length > 0)
            {
                writer.WriteStartArray(propertyName);
                for (int i = 0; i < numbers.Length; i++)
                    writer.WriteNumberValue(numbers[i]);
                writer.WriteEndArray();
            }
        }
        /// <summary>
        /// Writes all numbers from the <paramref name="numbers"/> array.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteArray(ReadOnlySpan<byte> utf8PropertyName, ushort[]? numbers)
        {
            if (numbers?.Length > 0)
            {
                writer.WriteStartArray(utf8PropertyName);
                for (int i = 0; i < numbers.Length; i++)
                    writer.WriteNumberValue(numbers[i]);
                writer.WriteEndArray();
            }
        }



        /// <inheritdoc cref="WriteArray(Utf8JsonWriter, ReadOnlySpan{byte}, int[])"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteArray(string propertyName, int[]? numbers)
        {
            if (numbers?.Length > 0)
            {
                writer.WriteStartArray(propertyName);
                for (int i = 0; i < numbers.Length; i++)
                    writer.WriteNumberValue(numbers[i]);
                writer.WriteEndArray();
            }
        }
        /// <inheritdoc cref="WriteArray(Utf8JsonWriter, ReadOnlySpan{byte}, int[])"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteArray(ReadOnlySpan<char> propertyName, int[]? numbers)
        {
            if (numbers?.Length > 0)
            {
                writer.WriteStartArray(propertyName);
                for (int i = 0; i < numbers.Length; i++)
                    writer.WriteNumberValue(numbers[i]);
                writer.WriteEndArray();
            }
        }
        /// <inheritdoc cref="WriteArray(Utf8JsonWriter, ReadOnlySpan{byte}, int[])"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteArray(JsonEncodedText propertyName, int[]? numbers)
        {
            if (numbers?.Length > 0)
            {
                writer.WriteStartArray(propertyName);
                for (int i = 0; i < numbers.Length; i++)
                    writer.WriteNumberValue(numbers[i]);
                writer.WriteEndArray();
            }
        }
        /// <summary>
        /// Writes all numbers from the <paramref name="numbers"/> array.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteArray(ReadOnlySpan<byte> utf8PropertyName, int[]? numbers)
        {
            if (numbers?.Length > 0)
            {
                writer.WriteStartArray(utf8PropertyName);
                for (int i = 0; i < numbers.Length; i++)
                    writer.WriteNumberValue(numbers[i]);
                writer.WriteEndArray();
            }
        }



        /// <inheritdoc cref="WriteArray(Utf8JsonWriter, ReadOnlySpan{byte}, uint[])"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteArray(string propertyName, uint[]? numbers)
        {
            if (numbers?.Length > 0)
            {
                writer.WriteStartArray(propertyName);
                for (int i = 0; i < numbers.Length; i++)
                    writer.WriteNumberValue(numbers[i]);
                writer.WriteEndArray();
            }
        }
        /// <inheritdoc cref="WriteArray(Utf8JsonWriter, ReadOnlySpan{byte}, uint[])"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteArray(ReadOnlySpan<char> propertyName, uint[]? numbers)
        {
            if (numbers?.Length > 0)
            {
                writer.WriteStartArray(propertyName);
                for (int i = 0; i < numbers.Length; i++)
                    writer.WriteNumberValue(numbers[i]);
                writer.WriteEndArray();
            }
        }
        /// <inheritdoc cref="WriteArray(Utf8JsonWriter, ReadOnlySpan{byte}, uint[])"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteArray(JsonEncodedText propertyName, uint[]? numbers)
        {
            if (numbers?.Length > 0)
            {
                writer.WriteStartArray(propertyName);
                for (int i = 0; i < numbers.Length; i++)
                    writer.WriteNumberValue(numbers[i]);
                writer.WriteEndArray();
            }
        }
        /// <summary>
        /// Writes all numbers from the <paramref name="numbers"/> array.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteArray(ReadOnlySpan<byte> utf8PropertyName, uint[]? numbers)
        {
            if (numbers?.Length > 0)
            {
                writer.WriteStartArray(utf8PropertyName);
                for (int i = 0; i < numbers.Length; i++)
                    writer.WriteNumberValue(numbers[i]);
                writer.WriteEndArray();
            }
        }



        /// <inheritdoc cref="WriteArray(Utf8JsonWriter, ReadOnlySpan{byte}, long[])"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteArray(string propertyName, long[]? numbers)
        {
            if (numbers?.Length > 0)
            {
                writer.WriteStartArray(propertyName);
                for (int i = 0; i < numbers.Length; i++)
                    writer.WriteNumberValue(numbers[i]);
                writer.WriteEndArray();
            }
        }
        /// <inheritdoc cref="WriteArray(Utf8JsonWriter, ReadOnlySpan{byte}, long[])"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteArray(ReadOnlySpan<char> propertyName, long[]? numbers)
        {
            if (numbers?.Length > 0)
            {
                writer.WriteStartArray(propertyName);
                for (int i = 0; i < numbers.Length; i++)
                    writer.WriteNumberValue(numbers[i]);
                writer.WriteEndArray();
            }
        }
        /// <inheritdoc cref="WriteArray(Utf8JsonWriter, ReadOnlySpan{byte}, long[])"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteArray(JsonEncodedText propertyName, long[]? numbers)
        {
            if (numbers?.Length > 0)
            {
                writer.WriteStartArray(propertyName);
                for (int i = 0; i < numbers.Length; i++)
                    writer.WriteNumberValue(numbers[i]);
                writer.WriteEndArray();
            }
        }
        /// <summary>
        /// Writes all numbers from the <paramref name="numbers"/> array.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteArray(ReadOnlySpan<byte> utf8PropertyName, long[]? numbers)
        {
            if (numbers?.Length > 0)
            {
                writer.WriteStartArray(utf8PropertyName);
                for (int i = 0; i < numbers.Length; i++)
                    writer.WriteNumberValue(numbers[i]);
                writer.WriteEndArray();
            }
        }



        /// <inheritdoc cref="WriteArray(Utf8JsonWriter, ReadOnlySpan{byte}, ulong[])"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteArray(string propertyName, ulong[]? numbers)
        {
            if (numbers?.Length > 0)
            {
                writer.WriteStartArray(propertyName);
                for (int i = 0; i < numbers.Length; i++)
                    writer.WriteNumberValue(numbers[i]);
                writer.WriteEndArray();
            }
        }
        /// <inheritdoc cref="WriteArray(Utf8JsonWriter, ReadOnlySpan{byte}, ulong[])"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteArray(ReadOnlySpan<char> propertyName, ulong[]? numbers)
        {
            if (numbers?.Length > 0)
            {
                writer.WriteStartArray(propertyName);
                for (int i = 0; i < numbers.Length; i++)
                    writer.WriteNumberValue(numbers[i]);
                writer.WriteEndArray();
            }
        }
        /// <inheritdoc cref="WriteArray(Utf8JsonWriter, ReadOnlySpan{byte}, ulong[])"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteArray(JsonEncodedText propertyName, ulong[]? numbers)
        {
            if (numbers?.Length > 0)
            {
                writer.WriteStartArray(propertyName);
                for (int i = 0; i < numbers.Length; i++)
                    writer.WriteNumberValue(numbers[i]);
                writer.WriteEndArray();
            }
        }
        /// <summary>
        /// Writes all numbers from the <paramref name="numbers"/> array.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteArray(ReadOnlySpan<byte> utf8PropertyName, ulong[]? numbers)
        {
            if (numbers?.Length > 0)
            {
                writer.WriteStartArray(utf8PropertyName);
                for (int i = 0; i < numbers.Length; i++)
                    writer.WriteNumberValue(numbers[i]);
                writer.WriteEndArray();
            }
        }



        /// <inheritdoc cref="WriteArray(Utf8JsonWriter, ReadOnlySpan{byte}, string[])"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteArray(string propertyName, string?[]? strings)
        {
            if (strings?.Length > 0)
            {
                writer.WriteStartArray(propertyName);
                for (int i = 0; i < strings.Length; i++)
                    writer.WriteStringValue(strings[i]);
                writer.WriteEndArray();
            }
        }
        /// <inheritdoc cref="WriteArray(Utf8JsonWriter, ReadOnlySpan{byte}, string[])"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteArray(ReadOnlySpan<char> propertyName, string?[]? strings)
        {
            if (strings?.Length > 0)
            {
                writer.WriteStartArray(propertyName);
                for (int i = 0; i < strings.Length; i++)
                    writer.WriteStringValue(strings[i]);
                writer.WriteEndArray();
            }
        }
        /// <inheritdoc cref="WriteArray(Utf8JsonWriter, ReadOnlySpan{byte}, string[])"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteArray(JsonEncodedText propertyName, string?[]? strings)
        {
            if (strings?.Length > 0)
            {
                writer.WriteStartArray(propertyName);
                for (int i = 0; i < strings.Length; i++)
                    writer.WriteStringValue(strings[i]);
                writer.WriteEndArray();
            }
        }
        /// <summary>
        /// Writes all strings from the <paramref name="strings"/> array.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteArray(ReadOnlySpan<byte> utf8PropertyName, string?[]? strings)
        {
            if (strings?.Length > 0)
            {
                writer.WriteStartArray(utf8PropertyName);
                for (int i = 0; i < strings.Length; i++)
                    writer.WriteStringValue(strings[i]);
                writer.WriteEndArray();
            }
        }



        /// <inheritdoc cref="WriteArray{T}(Utf8JsonWriter, ReadOnlySpan{byte}, T[])"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteArray<T>(string propertyName, T?[]? items) where T : IVTSJsonSerializable
        {
            if (items?.Length > 0)
            {
                writer.WriteStartArray(propertyName);
                for (int i = 0; i < items.Length; i++)
                {
                    var item = items[i];
                    if (item is null)
                        writer.WriteNullValue();
                    else
                        item.Serialize(writer);
                }
                writer.WriteEndArray();
            }
        }
        /// <inheritdoc cref="WriteArray{T}(Utf8JsonWriter, ReadOnlySpan{byte}, T[])"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteArray<T>(ReadOnlySpan<char> propertyName, T?[]? items) where T : IVTSJsonSerializable
        {
            if (items?.Length > 0)
            {
                writer.WriteStartArray(propertyName);
                for (int i = 0; i < items.Length; i++)
                {
                    var item = items[i];
                    if (item is null)
                        writer.WriteNullValue();
                    else
                        item.Serialize(writer);
                }
                writer.WriteEndArray();
            }
        }
        /// <inheritdoc cref="WriteArray{T}(Utf8JsonWriter, ReadOnlySpan{byte}, T[])"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteArray<T>(JsonEncodedText propertyName, T?[]? items) where T : IVTSJsonSerializable
        {
            if (items?.Length > 0)
            {
                writer.WriteStartArray(propertyName);
                for (int i = 0; i < items.Length; i++)
                {
                    var item = items[i];
                    if (item is null)
                        writer.WriteNullValue();
                    else
                        item.Serialize(writer);
                }
                writer.WriteEndArray();
            }
        }
        /// <summary>
        /// Serializes and writes all the items from the <paramref name="items"/> array.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteArray<T>(ReadOnlySpan<byte> utf8PropertyName, T?[]? items) where T : IVTSJsonSerializable
        {
            if (items?.Length > 0)
            {
                writer.WriteStartArray(utf8PropertyName);
                for (int i = 0; i < items.Length; i++)
                {
                    var item = items[i];
                    if (item is null)
                        writer.WriteNullValue();
                    else
                        item.Serialize(writer);
                }
                writer.WriteEndArray();
            }
        }




        /// <inheritdoc cref="WriteObject{T}(Utf8JsonWriter, ReadOnlySpan{byte}, T)"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteObject<T>(string propertyName, T? obj) where T : IVTSJsonSerializable
        {
            if (obj is null) writer.WriteNull(propertyName);
            else
            {
                writer.WritePropertyName(propertyName);
                obj.Serialize(writer);
            }
        }
        /// <inheritdoc cref="WriteObject{T}(Utf8JsonWriter, ReadOnlySpan{byte}, T)"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteObject<T>(ReadOnlySpan<char> propertyName, T? obj) where T : IVTSJsonSerializable
        {
            if (obj is null) writer.WriteNull(propertyName);
            else
            {
                writer.WritePropertyName(propertyName);
                obj.Serialize(writer);
            }
        }
        /// <inheritdoc cref="WriteObject{T}(Utf8JsonWriter, ReadOnlySpan{byte}, T)"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteObject<T>(JsonEncodedText propertyName, T? obj) where T : IVTSJsonSerializable
        {
            if (obj is null) writer.WriteNull(propertyName);
            else
            {
                writer.WritePropertyName(propertyName);
                obj.Serialize(writer);
            }
        }
        /// <summary>
        /// Serializes and writes all an <paramref name="obj"/> to the <paramref name="writer"/>.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteObject<T>(ReadOnlySpan<byte> utf8PropertyName, T? obj) where T : IVTSJsonSerializable
        {
            if (obj is null) writer.WriteNull(utf8PropertyName);
            else
            {
                writer.WritePropertyName(utf8PropertyName);
                obj.Serialize(writer);
            }
        }
    }
}
