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
        public void WriteArray(string propertyName, byte[] bytes)
        {
            writer.WriteStartArray(propertyName);
            for (int i = 0; i < bytes.Length; i++)
                writer.WriteNumberValue(bytes[i]);
            writer.WriteEndArray();
        }
        /// <inheritdoc cref="WriteArray(Utf8JsonWriter, ReadOnlySpan{byte}, byte[])"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteArray(ReadOnlySpan<char> propertyName, byte[] bytes)
        {
            writer.WriteStartArray(propertyName);
            for (int i = 0; i < bytes.Length; i++)
                writer.WriteNumberValue(bytes[i]);
            writer.WriteEndArray();
        }
        /// <inheritdoc cref="WriteArray(Utf8JsonWriter, ReadOnlySpan{byte}, byte[])"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteArray(JsonEncodedText propertyName, byte[] bytes)
        {
            writer.WriteStartArray(propertyName);
            for (int i = 0; i < bytes.Length; i++)
                writer.WriteNumberValue(bytes[i]);
            writer.WriteEndArray();
        }
        /// <summary>
        /// Writes all bytes from the <paramref name="bytes"/> array.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteArray(ReadOnlySpan<byte> utf8PropertyName, byte[] bytes)
        {
            writer.WriteStartArray(utf8PropertyName);
            for (int i = 0; i < bytes.Length; i++)
                writer.WriteNumberValue(bytes[i]);
            writer.WriteEndArray();
        }



        /// <inheritdoc cref="WriteArray(Utf8JsonWriter, ReadOnlySpan{byte}, sbyte[])"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteArray(string propertyName, sbyte[] bytes)
        {
            writer.WriteStartArray(propertyName);
            for (int i = 0; i < bytes.Length; i++)
                writer.WriteNumberValue(bytes[i]);
            writer.WriteEndArray();
        }
        /// <inheritdoc cref="WriteArray(Utf8JsonWriter, ReadOnlySpan{byte}, sbyte[])"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteArray(ReadOnlySpan<char> propertyName, sbyte[] bytes)
        {
            writer.WriteStartArray(propertyName);
            for (int i = 0; i < bytes.Length; i++)
                writer.WriteNumberValue(bytes[i]);
            writer.WriteEndArray();
        }
        /// <inheritdoc cref="WriteArray(Utf8JsonWriter, ReadOnlySpan{byte}, sbyte[])"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteArray(JsonEncodedText propertyName, sbyte[] bytes)
        {
            writer.WriteStartArray(propertyName);
            for (int i = 0; i < bytes.Length; i++)
                writer.WriteNumberValue(bytes[i]);
            writer.WriteEndArray();
        }
        /// <summary>
        /// Writes all bytes from the <paramref name="bytes"/> array.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteArray(ReadOnlySpan<byte> utf8PropertyName, sbyte[] bytes)
        {
            writer.WriteStartArray(utf8PropertyName);
            for (int i = 0; i < bytes.Length; i++)
                writer.WriteNumberValue(bytes[i]);
            writer.WriteEndArray();
        }



        /// <inheritdoc cref="WriteArray(Utf8JsonWriter, ReadOnlySpan{byte}, short[])"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteArray(string propertyName, short[] numbers)
        {
            writer.WriteStartArray(propertyName);
            for (int i = 0; i < numbers.Length; i++)
                writer.WriteNumberValue(numbers[i]);
            writer.WriteEndArray();
        }
        /// <inheritdoc cref="WriteArray(Utf8JsonWriter, ReadOnlySpan{byte}, short[])"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteArray(ReadOnlySpan<char> propertyName, short[] bytes)
        {
            writer.WriteStartArray(propertyName);
            for (int i = 0; i < bytes.Length; i++)
                writer.WriteNumberValue(bytes[i]);
            writer.WriteEndArray();
        }
        /// <inheritdoc cref="WriteArray(Utf8JsonWriter, ReadOnlySpan{byte}, short[])"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteArray(JsonEncodedText propertyName, short[] bytes)
        {
            writer.WriteStartArray(propertyName);
            for (int i = 0; i < bytes.Length; i++)
                writer.WriteNumberValue(bytes[i]);
            writer.WriteEndArray();
        }
        /// <summary>
        /// Writes all numbers from the <paramref name="numbers"/> array.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteArray(ReadOnlySpan<byte> utf8PropertyName, short[] numbers)
        {
            writer.WriteStartArray(utf8PropertyName);
            for (int i = 0; i < numbers.Length; i++)
                writer.WriteNumberValue(numbers[i]);
            writer.WriteEndArray();
        }



        /// <inheritdoc cref="WriteArray(Utf8JsonWriter, ReadOnlySpan{byte}, ushort[])"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteArray(string propertyName, ushort[] numbers)
        {
            writer.WriteStartArray(propertyName);
            for (int i = 0; i < numbers.Length; i++)
                writer.WriteNumberValue(numbers[i]);
            writer.WriteEndArray();
        }
        /// <inheritdoc cref="WriteArray(Utf8JsonWriter, ReadOnlySpan{byte}, ushort[])"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteArray(ReadOnlySpan<char> propertyName, ushort[] bytes)
        {
            writer.WriteStartArray(propertyName);
            for (int i = 0; i < bytes.Length; i++)
                writer.WriteNumberValue(bytes[i]);
            writer.WriteEndArray();
        }
        /// <inheritdoc cref="WriteArray(Utf8JsonWriter, ReadOnlySpan{byte}, ushort[])"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteArray(JsonEncodedText propertyName, ushort[] bytes)
        {
            writer.WriteStartArray(propertyName);
            for (int i = 0; i < bytes.Length; i++)
                writer.WriteNumberValue(bytes[i]);
            writer.WriteEndArray();
        }
        /// <summary>
        /// Writes all numbers from the <paramref name="numbers"/> array.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteArray(ReadOnlySpan<byte> utf8PropertyName, ushort[] numbers)
        {
            writer.WriteStartArray(utf8PropertyName);
            for (int i = 0; i < numbers.Length; i++)
                writer.WriteNumberValue(numbers[i]);
            writer.WriteEndArray();
        }



        /// <inheritdoc cref="WriteArray(Utf8JsonWriter, ReadOnlySpan{byte}, int[])"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteArray(string propertyName, int[] numbers)
        {
            writer.WriteStartArray(propertyName);
            for (int i = 0; i < numbers.Length; i++)
                writer.WriteNumberValue(numbers[i]);
            writer.WriteEndArray();
        }
        /// <inheritdoc cref="WriteArray(Utf8JsonWriter, ReadOnlySpan{byte}, int[])"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteArray(ReadOnlySpan<char> propertyName, int[] bytes)
        {
            writer.WriteStartArray(propertyName);
            for (int i = 0; i < bytes.Length; i++)
                writer.WriteNumberValue(bytes[i]);
            writer.WriteEndArray();
        }
        /// <inheritdoc cref="WriteArray(Utf8JsonWriter, ReadOnlySpan{byte}, int[])"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteArray(JsonEncodedText propertyName, int[] bytes)
        {
            writer.WriteStartArray(propertyName);
            for (int i = 0; i < bytes.Length; i++)
                writer.WriteNumberValue(bytes[i]);
            writer.WriteEndArray();
        }
        /// <summary>
        /// Writes all numbers from the <paramref name="numbers"/> array.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteArray(ReadOnlySpan<byte> utf8PropertyName, int[] numbers)
        {
            writer.WriteStartArray(utf8PropertyName);
            for (int i = 0; i < numbers.Length; i++)
                writer.WriteNumberValue(numbers[i]);
            writer.WriteEndArray();
        }



        /// <inheritdoc cref="WriteArray(Utf8JsonWriter, ReadOnlySpan{byte}, uint[])"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteArray(string propertyName, uint[] numbers)
        {
            writer.WriteStartArray(propertyName);
            for (int i = 0; i < numbers.Length; i++)
                writer.WriteNumberValue(numbers[i]);
            writer.WriteEndArray();
        }
        /// <inheritdoc cref="WriteArray(Utf8JsonWriter, ReadOnlySpan{byte}, uint[])"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteArray(ReadOnlySpan<char> propertyName, uint[] bytes)
        {
            writer.WriteStartArray(propertyName);
            for (int i = 0; i < bytes.Length; i++)
                writer.WriteNumberValue(bytes[i]);
            writer.WriteEndArray();
        }
        /// <inheritdoc cref="WriteArray(Utf8JsonWriter, ReadOnlySpan{byte}, uint[])"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteArray(JsonEncodedText propertyName, uint[] bytes)
        {
            writer.WriteStartArray(propertyName);
            for (int i = 0; i < bytes.Length; i++)
                writer.WriteNumberValue(bytes[i]);
            writer.WriteEndArray();
        }
        /// <summary>
        /// Writes all numbers from the <paramref name="numbers"/> array.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteArray(ReadOnlySpan<byte> utf8PropertyName, uint[] numbers)
        {
            writer.WriteStartArray(utf8PropertyName);
            for (int i = 0; i < numbers.Length; i++)
                writer.WriteNumberValue(numbers[i]);
            writer.WriteEndArray();
        }



        /// <inheritdoc cref="WriteArray(Utf8JsonWriter, ReadOnlySpan{byte}, long[])"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteArray(string propertyName, long[] numbers)
        {
            writer.WriteStartArray(propertyName);
            for (int i = 0; i < numbers.Length; i++)
                writer.WriteNumberValue(numbers[i]);
            writer.WriteEndArray();
        }
        /// <inheritdoc cref="WriteArray(Utf8JsonWriter, ReadOnlySpan{byte}, long[])"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteArray(ReadOnlySpan<char> propertyName, long[] bytes)
        {
            writer.WriteStartArray(propertyName);
            for (int i = 0; i < bytes.Length; i++)
                writer.WriteNumberValue(bytes[i]);
            writer.WriteEndArray();
        }
        /// <inheritdoc cref="WriteArray(Utf8JsonWriter, ReadOnlySpan{byte}, long[])"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteArray(JsonEncodedText propertyName, long[] bytes)
        {
            writer.WriteStartArray(propertyName);
            for (int i = 0; i < bytes.Length; i++)
                writer.WriteNumberValue(bytes[i]);
            writer.WriteEndArray();
        }
        /// <summary>
        /// Writes all numbers from the <paramref name="numbers"/> array.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteArray(ReadOnlySpan<byte> utf8PropertyName, long[] numbers)
        {
            writer.WriteStartArray(utf8PropertyName);
            for (int i = 0; i < numbers.Length; i++)
                writer.WriteNumberValue(numbers[i]);
            writer.WriteEndArray();
        }



        /// <inheritdoc cref="WriteArray(Utf8JsonWriter, ReadOnlySpan{byte}, ulong[])"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteArray(string propertyName, ulong[] numbers)
        {
            writer.WriteStartArray(propertyName);
            for (int i = 0; i < numbers.Length; i++)
                writer.WriteNumberValue(numbers[i]);
            writer.WriteEndArray();
        }
        /// <inheritdoc cref="WriteArray(Utf8JsonWriter, ReadOnlySpan{byte}, ulong[])"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteArray(ReadOnlySpan<char> propertyName, ulong[] bytes)
        {
            writer.WriteStartArray(propertyName);
            for (int i = 0; i < bytes.Length; i++)
                writer.WriteNumberValue(bytes[i]);
            writer.WriteEndArray();
        }
        /// <inheritdoc cref="WriteArray(Utf8JsonWriter, ReadOnlySpan{byte}, ulong[])"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteArray(JsonEncodedText propertyName, ulong[] bytes)
        {
            writer.WriteStartArray(propertyName);
            for (int i = 0; i < bytes.Length; i++)
                writer.WriteNumberValue(bytes[i]);
            writer.WriteEndArray();
        }
        /// <summary>
        /// Writes all numbers from the <paramref name="numbers"/> array.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteArray(ReadOnlySpan<byte> utf8PropertyName, ulong[] numbers)
        {
            writer.WriteStartArray(utf8PropertyName);
            for (int i = 0; i < numbers.Length; i++)
                writer.WriteNumberValue(numbers[i]);
            writer.WriteEndArray();
        }



        /// <inheritdoc cref="WriteArray(Utf8JsonWriter, ReadOnlySpan{byte}, string[])"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteArray(string propertyName, string?[] strings)
        {
            writer.WriteStartArray(propertyName);
            for (int i = 0; i < strings.Length; i++)
                writer.WriteStringValue(strings[i]);
            writer.WriteEndArray();
        }
        /// <inheritdoc cref="WriteArray(Utf8JsonWriter, ReadOnlySpan{byte}, string[])"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteArray(ReadOnlySpan<char> propertyName, string?[] strings)
        {
            writer.WriteStartArray(propertyName);
            for (int i = 0; i < strings.Length; i++)
                writer.WriteStringValue(strings[i]);
            writer.WriteEndArray();
        }
        /// <inheritdoc cref="WriteArray(Utf8JsonWriter, ReadOnlySpan{byte}, string[])"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteArray(JsonEncodedText propertyName, string?[] strings)
        {
            writer.WriteStartArray(propertyName);
            for (int i = 0; i < strings.Length; i++)
                writer.WriteStringValue(strings[i]);
            writer.WriteEndArray();
        }
        /// <summary>
        /// Writes all strings from the <paramref name="strings"/> array.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteArray(ReadOnlySpan<byte> utf8PropertyName, string?[] strings)
        {
            writer.WriteStartArray(utf8PropertyName);
            for (int i = 0; i < strings.Length; i++)
                writer.WriteStringValue(strings[i]);
            writer.WriteEndArray();
        }



        /// <inheritdoc cref="WriteArray{T}(Utf8JsonWriter, ReadOnlySpan{byte}, T[])"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteArray<T>(string propertyName, T?[] items) where T : IVTSJsonSerializable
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
        /// <inheritdoc cref="WriteArray{T}(Utf8JsonWriter, ReadOnlySpan{byte}, T[])"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteArray<T>(ReadOnlySpan<char> propertyName, T?[] items) where T : IVTSJsonSerializable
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
        /// <inheritdoc cref="WriteArray{T}(Utf8JsonWriter, ReadOnlySpan{byte}, T[])"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteArray<T>(JsonEncodedText propertyName, T?[] items) where T : IVTSJsonSerializable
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
        /// <summary>
        /// Serializes and writes all the items from the <paramref name="items"/> array.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteArray<T>(ReadOnlySpan<byte> utf8PropertyName, T?[] items) where T : IVTSJsonSerializable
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
}
