using System.Runtime.CompilerServices;
using System.Text.Json;

namespace VTSPlugin;

/// <summary>
/// Useful extensions for working with <see cref="Utf8JsonReader"/>s.
/// </summary>
public static class Utf8JsonReaderExtensions
{
    extension(scoped ref Utf8JsonReader reader)
    {
        /// <inheritdoc cref="RentStackExtensions.ReadArray(ref RentStack{byte}, ref Utf8JsonReader)"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public byte[] ReadByteArray()
        {
            var stack = RentStack<byte>.Get();
            stack.ReadArray(ref reader);
            var result = stack.ToArray();
            stack.Dispose();
            return result;
        }

        /// <inheritdoc cref="RentStackExtensions.ReadArray(ref RentStack{sbyte}, ref Utf8JsonReader)"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public sbyte[] ReadSByteArray()
        {
            var stack = RentStack<sbyte>.Get();
            stack.ReadArray(ref reader);
            var result = stack.ToArray();
            stack.Dispose();
            return result;
        }

        /// <inheritdoc cref="RentStackExtensions.ReadArray(ref RentStack{short}, ref Utf8JsonReader)"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public short[] ReadShortArray()
        {
            var stack = RentStack<short>.Get();
            stack.ReadArray(ref reader);
            var result = stack.ToArray();
            stack.Dispose();
            return result;
        }

        /// <inheritdoc cref="RentStackExtensions.ReadArray(ref RentStack{ushort}, ref Utf8JsonReader)"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ushort[] ReadUShortArray()
        {
            var stack = RentStack<ushort>.Get();
            stack.ReadArray(ref reader);
            var result = stack.ToArray();
            stack.Dispose();
            return result;
        }

        /// <inheritdoc cref="RentStackExtensions.ReadArray(ref RentStack{int}, ref Utf8JsonReader)"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int[] ReadIntArray()
        {
            var stack = RentStack<int>.Get();
            stack.ReadArray(ref reader);
            var result = stack.ToArray();
            stack.Dispose();
            return result;
        }

        /// <inheritdoc cref="RentStackExtensions.ReadArray(ref RentStack{uint}, ref Utf8JsonReader)"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public uint[] ReadUIntArray()
        {
            var stack = RentStack<uint>.Get();
            stack.ReadArray(ref reader);
            var result = stack.ToArray();
            stack.Dispose();
            return result;
        }

        /// <inheritdoc cref="RentStackExtensions.ReadArray(ref RentStack{long}, ref Utf8JsonReader)"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public long[] ReadLongArray()
        {
            var stack = RentStack<long>.Get();
            stack.ReadArray(ref reader);
            var result = stack.ToArray();
            stack.Dispose();
            return result;
        }

        /// <inheritdoc cref="RentStackExtensions.ReadArray(ref RentStack{ulong}, ref Utf8JsonReader)"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ulong[] ReadULongArray()
        {
            var stack = RentStack<ulong>.Get();
            stack.ReadArray(ref reader);
            var result = stack.ToArray();
            stack.Dispose();
            return result;
        }

        /// <inheritdoc cref="RentStackExtensions.ReadArray(ref RentStack{string}, ref Utf8JsonReader)"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public string?[] ReadStringArray()
        {
            var stack = RentStack<string?>.Get();
            stack.ReadArray(ref reader);
            var result = stack.ToArray();
            stack.Dispose();
            return result;
        }

        /// <inheritdoc cref="RentStackExtensions.ReadArray{T}(ref RentStack{T}, ref Utf8JsonReader)"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public T[] ReadObjectArray<T>() where T : IVTSJsonDeserializable, new()
        {
            var stack = RentStack<T>.Get();
            stack.ReadArray(ref reader);
            var result = stack.ToArray();
            stack.Dispose();
            return result;
        }
    }
}
