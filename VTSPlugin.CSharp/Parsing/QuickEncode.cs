using System.Buffers.Text;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace VTSPlugin.Parsing;

/// <summary>
/// Helpers for very fast encoding and decoding of certain data types.
/// Encoding is similar to HEX, but uses [A:P], or [64:80] ANCII range instead.
/// Encoder is ANCII-compliant, mapping to their valid value ranges.
/// </summary>
/// <remarks>
/// For regular data types, use <see cref="Utf8Parser.TryParse"/> instead.
/// </remarks>
/// TODO: Add try decode methods.
public static class QuickEncode
{
    // Two symbols per byte.
    internal const int ByteEncodedLength = sizeof(ushort);
    internal const int SByteEncodedLength = sizeof(short);
    internal const int Int16EncodedLength = sizeof(int);
    internal const int UInt16EncodedLength = sizeof(uint);
    public const int Int32EncodedLength = sizeof(long);
    public const int UInt32EncodedLength = sizeof(ulong);
    public const int Int64EncodedLength = sizeof(long) * 2;
    public const int UInt64EncodedLength = sizeof(ulong) * 2;
    public const int RangeStart = 65;
    public const int RangeEnd = 80;
    public const int RangeLength = 16;
    /// <summary>
    /// Maximum size any output <see cref="Span{T}"/> for bytes should have.
    /// </summary>
    public const int MaxEncodedLength = UInt64EncodedLength;

    /// <summary>
    /// Decodes <see langword="int"/> from input UTF16 <paramref name="chars"/>.
    /// </summary>
    /// <remarks>
    /// All <paramref name="chars"/> should be in range of [65:80].
    /// </remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int GetInt32(ReadOnlySpan<char> chars) => unchecked((int)GetUInt32(chars));

    /// <summary>
    /// Decodes <see langword="int"/> from input ANCII <paramref name="bytes"/>.
    /// </summary>
    /// <remarks>
    /// All <paramref name="bytes"/> should be in range of [65:80].
    /// </remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int GetInt32(ReadOnlySpan<byte> bytes) => unchecked((int)GetUInt32(bytes));

    /// <summary>
    /// Decodes <see langword="uint"/> from input ANCII <paramref name="chars"/>.
    /// </summary>
    /// <remarks>
    /// All <paramref name="chars"/> underlying <see langword="char"/> values should be in range of [65:80].
    /// </remarks>
    public static uint GetUInt32(ReadOnlySpan<char> chars)
    {
        if (chars.Length != UInt32EncodedLength)
        {
            ThrowUInt64LengthMismatch();
            return default;
        }

        Span<byte> bytes = stackalloc byte[chars.Length];
        for (int i = 0; i < chars.Length; i++)
        {
            bytes[i] = unchecked((byte)chars[i]);
        }

        return GetUInt32(bytes);
    }

    /// <summary>
    /// Decodes <see langword="uint"/> from input ANCII <paramref name="bytes"/>.
    /// </summary>
    /// <remarks>
    /// All <paramref name="bytes"/> should be in range of [65:80].
    /// </remarks>
    public static unsafe uint GetUInt32(ReadOnlySpan<byte> bytes)
    {
        if (bytes.Length != UInt32EncodedLength)
        {
            ThrowUInt32LengthMismatch();
            return default;
        }

        ulong full;
        fixed (byte* values = bytes)
        {
            full = *(ulong*)values;
        }

        // Note: order of operations is intentional - CPU-port optimized (not benchmarked).
        // Rebases all bytes from [65:80] to [0:15]
        full -= 0x41414141_41414141;

        // Calculates a mask for a number range check.
        var masked = full & 0x0f0f0f0f_0f0f0f0f;

        // Prepares values for parsing.
        var a = full & 0x00000000_0f0f0f0f;
        var b = full & 0x0f0f0f0f_00000000;
        if (masked != full)
        {
            ThrowInvalidCharacters();
            return default;
        }

        // Reconstructs uint from 4bit segments.
        // 4bit ordering: [8][4] [7][3] [6][2] [5][1]
        return unchecked((uint)(a | (b >> 28)));
    }

    /// <summary>
    /// Decodes <see langword="long"/> from input UTF16 <paramref name="chars"/>.
    /// </summary>
    /// <remarks>
    /// All <paramref name="bytes"/> should be in range of [65:80].
    /// </remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static long GetInt64(ReadOnlySpan<char> chars) => unchecked((long)GetUInt64(chars));

    /// <summary>
    /// Decodes <see langword="long"/> from input ANCII <paramref name="bytes"/>.
    /// </summary>
    /// <remarks>
    /// All <paramref name="bytes"/> should be in range of [65:80].
    /// </remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static long GetInt64(ReadOnlySpan<byte> bytes) => unchecked((long)GetUInt64(bytes));

    /// <summary>
    /// Decodes <see langword="ulong"/> from input ANCII <paramref name="chars"/>.
    /// </summary>
    /// <remarks>
    /// All <paramref name="chars"/> underlying <see langword="char"/> values should be in range of [65:80].
    /// </remarks>
    public static ulong GetUInt64(ReadOnlySpan<char> chars)
    {
        if (chars.Length != UInt64EncodedLength)
        {
            ThrowUInt64LengthMismatch();
            return default;
        }

        Span<byte> bytes = stackalloc byte[chars.Length];
        for (int i = 0; i < chars.Length; i++)
        {
            bytes[i] = unchecked((byte)chars[i]);
        }

        return GetUInt64(bytes);
    }

    /// <summary>
    /// Decodes <see langword="ulong"/> from input ANCII <paramref name="bytes"/>.
    /// </summary>
    /// <remarks>
    /// All <paramref name="bytes"/> should be in range of [65:80].
    /// </remarks>
    public static unsafe ulong GetUInt64(ReadOnlySpan<byte> bytes)
    {
        if (bytes.Length != UInt64EncodedLength)
        {
            ThrowUInt64LengthMismatch();
            return default;
        }

        ulong head;
        ulong tail;
        fixed (byte* p = bytes)
        {
            ulong* values = (ulong*)p;
            head = values[1];
            tail = values[0];
        }

        // Note: order of operations is intentional - CPU-port optimized (not benchmarked).
        // Rebases all bytes from [65:80] to [0:15]
        head -= 0x41414141_41414141;
        tail -= 0x41414141_41414141;

        // Calculates masks for a number range check.
        var maskedHead = head & 0x0f0f0f0f_0f0f0f0f;
        var maskedTail = tail & 0x0f0f0f0f_0f0f0f0f;

        // Prepares values for parsing.
        var a = head & 0x00000000_0f0f0f0f;
        var b = head & 0x0f0f0f0f_00000000;
        var c = tail & 0x00000000_0f0f0f0f;
        var d = tail & 0x0f0f0f0f_00000000;
        if (maskedHead != head || maskedTail != tail)
        {
            ThrowInvalidCharacters();
            return default;
        }

        // Reconstructs uint from 4bit segments.
        // 4bit ordering: [8][4] [7][3] [6][2] [5][1] + [8][4] [7][3] [6][2] [5][1]
        return unchecked(a | (b >> 28) | (c << 36) | d);
    }

    /// <summary>
    /// Quickly encodes <see langword="int"/> in a readable, ANCII-compliant string.
    /// </summary>
    /// <param name="value">Value to encode.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static string EncodeToString(int value) => EncodeToString((uint)value);

    /// <summary>
    /// Quickly encodes <see langword="uint"/> in a readable, ANCII-compliant string.
    /// </summary>
    /// <param name="value">Value to encode.</param>
    public static string EncodeToString(uint value)
    {
        Span<byte> bytes = stackalloc byte[UInt32EncodedLength];
        Encode(value, bytes);
        Span<char> chars = stackalloc char[UInt32EncodedLength];
        for (int i = 0; i < bytes.Length; i++)
            chars[i] = (char)bytes[i];
        return new string(chars);
    }

    /// <summary>
    /// Quickly encodes <see langword="long"/> in a readable, ANCII-compliant string.
    /// </summary>
    /// <param name="value">Value to encode.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static string EncodeToString(long value) => EncodeToString((ulong)value);

    /// <summary>
    /// Quickly encodes <see langword="ulong"/> in a readable, ANCII-compliant string.
    /// </summary>
    /// <param name="value">Value to encode.</param>
    public static string EncodeToString(ulong value)
    {
        Span<byte> bytes = stackalloc byte[UInt64EncodedLength];
        Encode(value, bytes);
        Span<char> chars = stackalloc char[UInt64EncodedLength];
        for (int i = 0; i < bytes.Length; i++)
            chars[i] = (char)bytes[i];
        return new string(chars);
    }

    /// <summary>
    /// Quickly encodes <see cref="int"/> into a set of ANCII-compliant bytes at a <paramref name="destination"/>.
    /// </summary>
    /// <param name="value">Value to encode.</param>
    /// <param name="destination">Destination for all the encoded bytes. Needs to be at least <see cref="Int32EncodedLength"/> long</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Encode(int value, Span<byte> destination) => Encode((uint)value, destination);

    /// <summary>
    /// Quickly encodes <see cref="uint"/> into a set of ANCII-compliant bytes at a <paramref name="destination"/>.
    /// </summary>
    /// <param name="value">Value to encode.</param>
    /// <param name="destination">Destination for all the encoded bytes. Needs to be at least <see cref="UInt32EncodedLength"/> long</param>
    public static unsafe void Encode(uint value, Span<byte> destination)
    {
        if (destination.Length < UInt32EncodedLength)
        {
            ThrowDestinationIsTooSmall();
            return;
        }

        ulong a = value & 0x0f0f0f0f;
        ulong b = value & 0xf0f0f0f0;
        ulong result = (b << 28 | a) + 0x41414141_41414141;
        fixed (byte* p = destination)
        {
            *(ulong*)p = result;
        }
    }

    /// <summary>
    /// Quickly encodes <see cref="long"/> into a set of ANCII-compliant bytes at a <paramref name="destination"/>.
    /// </summary>
    /// <param name="value">Value to encode.</param>
    /// <param name="destination">Destination for all the encoded bytes. Needs to be at least <see cref="Int32EncodedLength"/> long</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Encode(long value, Span<byte> destination) => Encode((ulong)value, destination);

    /// <summary>
    /// Quickly encodes <see cref="ulong"/> into a set of ANCII-compliant bytes at a <paramref name="destination"/>.
    /// </summary>
    /// <param name="value">Value to encode.</param>
    /// <param name="destination">Destination for all the encoded bytes. Needs to be at least <see cref="UInt32EncodedLength"/> long</param>
    public static unsafe void Encode(ulong value, Span<byte> destination)
    {
        if (destination.Length < UInt64EncodedLength)
        {
            ThrowDestinationIsTooSmall();
            return;
        }

        ulong a = value & 0x00000000_0f0f0f0f;
        ulong b = value & 0x00000000_f0f0f0f0;
        ulong c = value & 0x0f0f0f0f_00000000;
        ulong d = value & 0xf0f0f0f0_00000000;
        ulong ra = (b << 28) | a;
        ulong rb = (d >> 36) | c;
        ra += 0x41414141_41414141;
        rb += 0x41414141_41414141;
        fixed (byte* p = destination)
        {
            ulong* values = (ulong*)p;
            values[1] = ra;
            values[0] = rb;
        }
    }

    [DoesNotReturn]
    [MethodImpl(MethodImplOptions.NoInlining)]
    static void ThrowInvalidCharacters() =>
        throw new InvalidOperationException($"Input bytes contain invalid values!");

    [DoesNotReturn]
    [MethodImpl(MethodImplOptions.NoInlining)]
    static void ThrowDestinationIsTooSmall() =>
        throw new InvalidOperationException($"Destination span is too small! It needs to be at least {MaxEncodedLength} long.");

    [DoesNotReturn]
    [MethodImpl(MethodImplOptions.NoInlining)]
    static void ThrowUInt16LengthMismatch() =>
        throw new ArgumentException($"Input span should have {UInt16EncodedLength} ANCII characters to be parsed to ushort!");

    [DoesNotReturn]
    [MethodImpl(MethodImplOptions.NoInlining)]
    static void ThrowUInt32LengthMismatch() =>
        throw new ArgumentException($"Input span should have {UInt32EncodedLength} ANCII characters to be parsed to uint!");

    [DoesNotReturn]
    [MethodImpl(MethodImplOptions.NoInlining)]
    static void ThrowUInt64LengthMismatch() =>
        throw new ArgumentException($"Input span should have {UInt64EncodedLength} ANCII characters to be parsed to ulong!");

    [DoesNotReturn]
    [MethodImpl(MethodImplOptions.NoInlining)]
    static void ThrowInt16LengthMismatch() =>
        throw new ArgumentException($"Input span should have {UInt16EncodedLength} ANCII characters to be parsed to short!");

    [DoesNotReturn]
    [MethodImpl(MethodImplOptions.NoInlining)]
    static void ThrowInt32LengthMismatch() =>
        throw new ArgumentException($"Input span should have {UInt32EncodedLength} ANCII characters to be parsed to int!");

    [DoesNotReturn]
    [MethodImpl(MethodImplOptions.NoInlining)]
    static void ThrowInt64LengthMismatch() =>
        throw new ArgumentException($"Input span should have {UInt64EncodedLength} ANCII characters to be parsed to long!");
}
