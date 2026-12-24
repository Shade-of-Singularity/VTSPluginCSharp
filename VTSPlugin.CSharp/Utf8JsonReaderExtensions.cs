using System.Runtime.CompilerServices;
using System.Text.Json;
using VTSPlugin.Parsing;

namespace VTSPlugin;

/// <summary>
/// Useful extensions for working with <see cref="Utf8JsonReader"/>s.
/// </summary>
public static class Utf8JsonReaderExtensions
{
    extension(scoped ref Utf8JsonReader reader)
    {
        /// <inheritdoc cref="RentStackExtensions.GetArray(ref RentStack{byte}, ref Utf8JsonReader)"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool[] GetBooleanArray()
        {
            var stack = RentStack<bool>.Get();
            stack.GetArray(ref reader);
            var result = stack.ToArray();
            stack.Dispose();
            return result;
        }

        /// <inheritdoc cref="RentStackExtensions.GetArray(ref RentStack{sbyte}, ref Utf8JsonReader)"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public sbyte[] GetSByteArray()
        {
            var stack = RentStack<sbyte>.Get();
            stack.GetArray(ref reader);
            var result = stack.ToArray();
            stack.Dispose();
            return result;
        }

        /// <inheritdoc cref="RentStackExtensions.GetArray(ref RentStack{short}, ref Utf8JsonReader)"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public short[] GetInt16Array()
        {
            var stack = RentStack<short>.Get();
            stack.GetArray(ref reader);
            var result = stack.ToArray();
            stack.Dispose();
            return result;
        }

        /// <inheritdoc cref="RentStackExtensions.GetArray(ref RentStack{int}, ref Utf8JsonReader)"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int[] GetInt32Array()
        {
            var stack = RentStack<int>.Get();
            stack.GetArray(ref reader);
            var result = stack.ToArray();
            stack.Dispose();
            return result;
        }

        /// <inheritdoc cref="RentStackExtensions.GetArray(ref RentStack{long}, ref Utf8JsonReader)"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public long[] GetInt64Array()
        {
            var stack = RentStack<long>.Get();
            stack.GetArray(ref reader);
            var result = stack.ToArray();
            stack.Dispose();
            return result;
        }

        /// <inheritdoc cref="RentStackExtensions.GetArray(ref RentStack{byte}, ref Utf8JsonReader)"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public byte[] GetByteArray()
        {
            var stack = RentStack<byte>.Get();
            stack.GetArray(ref reader);
            var result = stack.ToArray();
            stack.Dispose();
            return result;
        }

        /// <inheritdoc cref="RentStackExtensions.GetArray(ref RentStack{ushort}, ref Utf8JsonReader)"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ushort[] GetUInt16Array()
        {
            var stack = RentStack<ushort>.Get();
            stack.GetArray(ref reader);
            var result = stack.ToArray();
            stack.Dispose();
            return result;
        }

        /// <inheritdoc cref="RentStackExtensions.GetArray(ref RentStack{uint}, ref Utf8JsonReader)"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public uint[] GetUInt32Array()
        {
            var stack = RentStack<uint>.Get();
            stack.GetArray(ref reader);
            var result = stack.ToArray();
            stack.Dispose();
            return result;
        }

        /// <inheritdoc cref="RentStackExtensions.GetArray(ref RentStack{ulong}, ref Utf8JsonReader)"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ulong[] GetUInt64Array()
        {
            var stack = RentStack<ulong>.Get();
            stack.GetArray(ref reader);
            var result = stack.ToArray();
            stack.Dispose();
            return result;
        }

        /// <inheritdoc cref="RentStackExtensions.GetArray(ref RentStack{string}, ref Utf8JsonReader)"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public string?[] GetStringArray()
        {
            var stack = RentStack<string?>.Get();
            stack.GetArray(ref reader);
            var result = stack.ToArray();
            stack.Dispose();
            return result;
        }

        /// <inheritdoc cref="RentStackExtensions.GetArray{T}(ref RentStack{T}, ref Utf8JsonReader)"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public T[] GetObjectArray<T>() where T : IVTSJsonDeserializable, new()
        {
            var stack = RentStack<T>.Get();
            stack.GetArray(ref reader);
            var result = stack.ToArray();
            stack.Dispose();
            return result;
        }

        /// <inheritdoc cref="RentStackExtensions.GetArray{T}(ref RentStack{T}, ref Utf8JsonReader)"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public T? GetObject<T>() where T : IVTSJsonDeserializable, new()
        {
            switch (reader.TokenType)
            {
                case JsonTokenType.Null: return default;
                case JsonTokenType.StartObject: break;
                default: VTSJsonHelpers.ThrowExpectedStartObjectOrNull(reader.TokenType); break;
            }

            T obj = new();
            obj.Deserialize(ref reader);
            return obj;
        }
    }
}
