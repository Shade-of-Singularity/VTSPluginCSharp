using System.Runtime.CompilerServices;

namespace VTSPlugin.Parsing;

/// <summary>
/// Provides ways to compact any numbers into readable chars - compact Base256.
/// </summary>
public static class Base64
{
    public const int MaxSpanLength = 12;



    /// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===<![CDATA[
    /// .
    /// .                                               Private Fields
    /// .
    /// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===]]>
    private static readonly char[] toBase = [
        // 0 - 9:
        '0', '1', '2', '3', '4', '5', '6', '7', '8', '9',

        // 11 - 60:
        'a', 'b', 'c', 'd', 'e', 'f', 'g', 'h', 'i', 'j',
        'k', 'l', 'm', 'n', 'o', 'p', 'q', 'r', 's', 't',
        'u', 'v', 'w', 'x', 'y', 'z', 'A', 'B', 'C', 'D',
        'E', 'F', 'G', 'H', 'I', 'J', 'K', 'L', 'M', 'N',
        'O', 'P', 'Q', 'R', 'S', 'T', 'U', 'V', 'W', 'X',

        // 61 - 64.
        'Y', 'Z', '-', '+',
    ];

    // TODO: Test if everything works as expected.
    private static readonly uint[] toUInt = [
        // 0 - 39:
        // Mostly non-readable characters.
        // -1  -2  -3  -4  -5  -6  -7  -8  -9
        0,  0,  0,  0,  0,  0,  0,  0,  0,  0,
        0,  0,  0,  0,  0,  0,  0,  0,  0,  0,
        0,  0,  0,  0,  0,  0,  0,  0,  0,  0,
        0,  0,  0,  0,  0,  0,  0,  0,  0,  0,

        // 40 - 79:
        //
        // -1  -2  -3  -4  -5  -6  -7  -8  -9
        0,  0,  0, 63,  0, 62,  0,  0,  0,  1,
        2,  3,  4,  5,  6,  7,  8,  9,  0,  0,
        0,  0,  0,  0,  0, 36, 37, 38, 39, 40,
       41, 42, 43, 44, 45, 46, 47, 48, 49, 50,
        
        // 80 - 119:
        //
        // -1  -2  -3  -4  -5  -6  -7  -8  -9
       51, 52, 53, 54, 55, 56, 57, 58, 59, 60,
        0,  0,  0,  0,  0,  0,  0, 10, 11, 12,
       13, 14, 15, 16, 17, 18, 19, 20, 21, 22,
       23, 24, 25, 26, 27, 28, 29, 30, 31, 32,
        
        // 120 - 159:
        //
        // -1  -2  -3  -4  -5  -6  -7  -8  -9
       33, 34, 35,
    ];



    /// Byte:   8  + 4 = 12
    /// Short:  16 + 2 = 18
    /// Int:    32 + 4 = 36
    /// Long:   64 + 2 = 66
    /// - - - - - - - - - -
    /// Total free: 2 bits.
    /// Total states to encode: 4.
    /// (+2 bits in Byte and Long)



    /// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===<![CDATA[
    /// .
    /// .                                            Advanced bit-packing
    /// . TODO: Add Stream writing.
    /// .
    /// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===]]>
    public enum ValueHeader : byte
    {
        /// <summary>
        /// Encodes <see cref="byte"/> and <see cref="sbyte"/>
        /// </summary>
        /// <remarks>
        /// Has 4 free bits for a header, but only 2 is used.
        /// </remarks>
        Byte = 0b00,

        /// <summary>
        /// Encodes <see cref="ushort"/> and <see cref="short"/>
        /// </summary>
        /// <remarks>
        /// Has 2 free bits for a header.
        /// </remarks>
        Short = 0b01,

        /// <summary>
        /// Encodes <see cref="uint"/> and <see cref="int"/>
        /// </summary>
        /// <remarks>
        /// Has 4 free bits for a header, but only 2 is used.
        /// </remarks>
        Int = 0b10,

        /// <summary>
        /// Encodes <see cref="ulong"/> and <see cref="long"/>
        /// </summary>
        /// <remarks>
        /// Has 2 free bits for a header.
        /// </remarks>
        Long = 0b11,
    }

    /// <summary>
    /// Stores variables in chunks.
    /// Uses excess bit you get with Base64 to store if next chunk exist or not.
    /// </summary>
    /// <exception cref="ArgumentException"><paramref name="chars"/> is smaller than <see cref="MaxSpanLength"/></exception>
    public static void Pack(ulong value, Span<char> chars, out int writtenLength)
    {
        if (chars.Length < MaxSpanLength)
            throw new ArgumentException($"{nameof(chars)} should have length of {MaxSpanLength} or larger!");

        // Root defines header.
        byte root = (byte)((value & 0b000000_000000_000000_000000_000000_000000_000000_000000_000000_000000_1111uL) << 2);
        byte bit0 = (byte)((value & 0b000000_000000_000000_000000_000000_000000_000000_000000_000000_111111_0000uL) >> 4);
        byte bit1 = (byte)((value & 0b000000_000000_000000_000000_000000_000000_000000_000000_111111_000000_0000uL) >> 10);
        byte bit2 = (byte)((value & 0b000000_000000_000000_000000_000000_000000_000000_111111_000000_000000_0000uL) >> 16);
        byte bit3 = (byte)((value & 0b000000_000000_000000_000000_000000_000000_111111_000000_000000_000000_0000uL) >> 22);
        byte bit4 = (byte)((value & 0b000000_000000_000000_000000_000000_111111_000000_000000_000000_000000_0000uL) >> 28);
        byte bit5 = (byte)((value & 0b000000_000000_000000_000000_111111_000000_000000_000000_000000_000000_0000uL) >> 34);
        byte bit6 = (byte)((value & 0b000000_000000_000000_111111_000000_000000_000000_000000_000000_000000_0000uL) >> 40);
        byte bit7 = (byte)((value & 0b000000_000000_111111_000000_000000_000000_000000_000000_000000_000000_0000uL) >> 46);
        byte bit8 = (byte)((value & 0b000000_111111_000000_000000_000000_000000_000000_000000_000000_000000_0000uL) >> 52);
        byte bit9 = (byte)((value & 0b111111_000000_000000_000000_000000_000000_000000_000000_000000_000000_0000uL) >> 58);

        root |= (byte)ValueHeader.Long;
        chars[0] = toBase[root];
        chars[1] = toBase[bit0];
        chars[2] = toBase[bit1];
        chars[3] = toBase[bit2];
        chars[4] = toBase[bit3];
        chars[5] = toBase[bit4];
        chars[6] = toBase[bit5];
        chars[7] = toBase[bit6];
        chars[8] = toBase[bit7];
        chars[9] = toBase[bit8];
        chars[10] = toBase[bit9];

        /// TODO: Actually reduce Base64 space usage based on a size of variable.
        writtenLength = 11;
    }

    /// <inheritdoc cref="Pack(ulong, Span{char}, out int)"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Pack(long value, Span<char> chars, out int writtenLength)
    {
        Pack(unchecked((ulong)value), chars, out writtenLength);
    }

    /// <inheritdoc cref="Pack(ulong, Span{char}, out int)"/>
    public static void Pack(uint value, Span<char> chars, out int writtenLength)
    {
        if (chars.Length < 6)
            throw new ArgumentException($"{nameof(chars)} should have length of {6} or larger!");

        // Root defines header.
        byte root = (byte)((value & 0b0000_000000_000000_000000_000000_1111u) << 2);
        byte bit0 = (byte)((value & 0b0000_000000_000000_000000_111111_0000u) >> 4);
        byte bit1 = (byte)((value & 0b0000_000000_000000_111111_000000_0000u) >> 10);
        byte bit2 = (byte)((value & 0b0000_000000_111111_000000_000000_0000u) >> 16);
        byte bit3 = (byte)((value & 0b0000_111111_000000_000000_000000_0000u) >> 22);
        byte bit4 = (byte)((value & 0b1111_000000_000000_000000_000000_0000u) >> 28);

        root |= (byte)ValueHeader.Int;

        chars[0] = toBase[root];
        chars[1] = toBase[bit0];
        chars[2] = toBase[bit1];
        chars[3] = toBase[bit2];
        chars[4] = toBase[bit3];
        chars[5] = toBase[bit4];
        writtenLength = 6;
    }

    /// <inheritdoc cref="Pack(ulong, Span{char}, out int)"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Pack(int value, Span<char> chars, out int writtenLength)
    {
        Pack(unchecked((uint)value), chars, out writtenLength);
    }

    /// <inheritdoc cref="Pack(ulong, Span{char}, out int)"/>
    public static void Pack(ushort value, Span<char> chars, out int writtenLength)
    {
        if (chars.Length < 3)
            throw new ArgumentException($"{nameof(chars)} should have length of {3} or larger!");

        // Root defines header.
        byte root = (byte)((value & 0b000000_000000_1111u) << 2);
        byte bit0 = (byte)((value & 0b000000_111111_0000u) >> 4);
        byte bit1 = (byte)((value & 0b111111_000000_0000u) >> 10);

        root |= (byte)ValueHeader.Int;

        chars[0] = toBase[root];
        chars[1] = toBase[bit0];
        chars[2] = toBase[bit1];
        writtenLength = 3;
    }

    /// <inheritdoc cref="Pack(ulong, Span{char}, out int)"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Pack(short value, Span<char> chars, out int writtenLength)
    {
        Pack(unchecked((ushort)value), chars, out writtenLength);
    }

    /// <inheritdoc cref="Pack(ulong, Span{char}, out int)"/>
    public static void Pack(byte value, Span<char> chars, out int writtenLength)
    {
        if (chars.Length < 2)
            throw new ArgumentException($"{nameof(chars)} should have length of {2} or larger!");

        // Root defines header.
        byte root = (byte)((value & 0b0000_1111u) << 2);
        byte bit0 = (byte)((value & 0b1111_0000u) >> 4);

        Span<char> span = stackalloc char[2];
        root |= (byte)ValueHeader.Int;

        span[0] = toBase[root];
        span[1] = toBase[bit0];
        writtenLength = 2;
    }

    /// <inheritdoc cref="Pack(ulong, Span{char}, out int)"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Pack(sbyte value, Span<char> chars, out int writtenLength)
    {
        Pack(unchecked((byte)value), chars, out writtenLength);
    }

    /// <summary>
    /// Unpacks long (or lower) value from <paramref Identifier="str"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static long UnpackLong(ReadOnlySpan<char> str) => unchecked((long)Unpack(str));

    /// <summary>
    /// Unpacks ulong (or lower) value from <paramref Identifier="str"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ulong UnpackULong(ReadOnlySpan<char> str) => unchecked(Unpack(str));

    /// <summary>
    /// Unpacks any type of value with any <see cref="ValueHeader"/>, but returns it as ulong.
    /// </summary>
    public static ulong Unpack(ReadOnlySpan<char> str)
    {
        int length = str.Length;
        switch (length)
        {
            case 0: return 0;
            case 1: return toUInt[str[0]] >> 2;
        }

        // str here has at least 2 chars.
        ReadOnlySpan<char> span;
        uint root = toUInt[str[0]];
        uint bit0, bit1, bit2, bit3, bit4;
        ulong bit5, bit6, bit7, bit8, bit9;
        ValueHeader header = (ValueHeader)(root & 0b11);

        // Note: Maybe instead read header and call method based on it instead?
        // Then specific methods can be made more raw - requiring additional checks.
        root >>= 2;
        switch (header)
        {
            case ValueHeader.Byte: return (ushort)(root | (toUInt[str[1]] << 4));

            case ValueHeader.Short:
                if (length < 3)
                {
                    // Has only [2] chars.
                    goto case ValueHeader.Byte;
                }

                span = str.Slice(1, 2);
                bit0 = toUInt[span[0]] << 4;
                bit1 = toUInt[span[1]] << 10;
                return root | bit0 | bit1;

            case ValueHeader.Int:
                if (length < 6)
                {
                    // Has only [2-5] chars.
                    span = str.Slice(0, length);
                    int offset = 4;
                    int i = 1;
                    while (i < length)
                    {
                        root |= toUInt[span[i++]] << offset;
                        offset += 6;
                    }

                    return root;
                }

                span = str.Slice(1, 5);
                bit0 = toUInt[span[0]] << 4;
                bit1 = toUInt[span[1]] << 10;
                bit2 = toUInt[span[2]] << 16;
                bit3 = toUInt[span[3]] << 22;
                bit4 = toUInt[span[4]] << 28;
                return root | bit0 | bit1 | bit2 | bit3 | bit4;

            case ValueHeader.Long:
                if (length < 11)
                {
                    // Has only [2-10] chars.
                    span = str.Slice(0, length);
                    int offset = 4;
                    int i = 1;
                    bit5 = root;
                    while (i < length)
                    {
                        bit5 |= toUInt[span[i++]] << offset;
                        offset += 6;
                    }

                    return bit5;
                }

                span = str.Slice(1, 10);
                bit0 = toUInt[span[0]] << 4;
                bit1 = toUInt[span[1]] << 10;
                bit2 = toUInt[span[2]] << 16;
                bit3 = toUInt[span[3]] << 22;
                bit4 = toUInt[span[4]] << 28;
                root |= bit0 | bit1 | bit2 | bit3 | bit4;
                bit5 = toUInt[span[5]] << 34;
                bit6 = toUInt[span[6]] << 40;
                bit7 = toUInt[span[7]] << 46;
                bit8 = toUInt[span[8]] << 52;
                bit9 = toUInt[span[9]] << 58;
                bit5 |= bit6 | bit7 | bit8 | bit9;
                return root | bit5;

            default:
                throw new SwitchExpressionException(header);
        }
    }

    /// <summary>
    /// Unpacks int (or lower) value from <paramref Identifier="str"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int UnpackInt(ReadOnlySpan<char> str) => unchecked((int)UnpackUInt(str));

    /// <summary>
    /// Unpacks uint (or lower) value from <paramref Identifier="str"/>.
    /// </summary>
    public static uint UnpackUInt(ReadOnlySpan<char> str)
    {
        int length = str.Length;
        switch (length)
        {
            case 0: return 0;
            case 1: return toUInt[str[0]] >> 2;
        }

        // str here has at least 2 chars.
        ReadOnlySpan<char> span;
        uint root = toUInt[str[0]];
        uint bit0, bit1, bit2, bit3, bit4;
        ValueHeader header = (ValueHeader)(root & 0b11);

        root >>= 2;
        switch (header)
        {
            case ValueHeader.Byte: return (ushort)(root | (toUInt[str[1]] << 4));
            case ValueHeader.Short:
                if (length < 3)
                {
                    // Has only [2] chars.
                    goto case ValueHeader.Byte;
                }

                span = str.Slice(1, 2);
                bit0 = toUInt[span[0]] << 4;
                bit1 = toUInt[span[1]] << 10;
                return root | bit0 | bit1;

            case ValueHeader.Int:
                if (length < 6)
                {
                    // Has only [2-5] chars.
                    span = str[..length];
                    int offset = 4;
                    int i = 1;
                    while (i < length)
                    {
                        root |= toUInt[span[i++]] << offset;
                        offset += 6;
                    }

                    return root;
                }

                span = str.Slice(1, 5);
                bit0 = toUInt[span[0]] << 4;
                bit1 = toUInt[span[1]] << 10;
                bit2 = toUInt[span[2]] << 16;
                bit3 = toUInt[span[3]] << 22;
                bit4 = toUInt[span[4]] << 28;
                return root | bit0 | bit1 | bit2 | bit3 | bit4;

            case ValueHeader.Long:
                throw new FormatException($"Base64 header is {ValueHeader.Long}, but was expected (u)int by {nameof(UnpackUInt)}.");
            default:
                throw new SwitchExpressionException(header);
        }
    }

    /// <summary>
    /// Unpacks short (or lower) value from <paramref Identifier="str"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static short UnpackShort(ReadOnlySpan<char> str) => unchecked((short)UnpackUShort(str));

    /// <summary>
    /// Unpacks ushort (or lower) value from <paramref Identifier="str"/>.
    /// </summary>
    public static ushort UnpackUShort(ReadOnlySpan<char> str)
    {
        int length = str.Length;
        switch (length)
        {
            case 0: return 0;
            case 1: return (ushort)(toUInt[str[0]] >> 2);
        }

        // str here has at least 2 chars.
        ReadOnlySpan<char> span;
        uint root = toUInt[str[0]];
        uint bit0, bit1;
        ValueHeader header = (ValueHeader)(root & 0b11);

        root >>= 2;
        switch (header)
        {
            case ValueHeader.Byte: return (ushort)(root | (toUInt[str[1]] << 4));
            case ValueHeader.Short:
                if (length < 3)
                {
                    // Has only [2] chars.
                    goto case ValueHeader.Byte;
                }

                span = str.Slice(1, 2);
                bit0 = toUInt[span[0]] << 4;
                bit1 = toUInt[span[1]] << 10;
                return (ushort)(root | bit0 | bit1);

            case ValueHeader.Int:
                throw new FormatException($"Base64 header is {ValueHeader.Int}, but was expected (u)short by {nameof(UnpackUShort)}.");
            case ValueHeader.Long:
                throw new FormatException($"Base64 header is {ValueHeader.Long}, but was expected (u)short by {nameof(UnpackUShort)}.");
            default:
                throw new SwitchExpressionException(header);
        }
    }

    /// <summary>
    /// Unpacks sbyte value from <paramref Identifier="str"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static sbyte UnpackSByte(ReadOnlySpan<char> str) => unchecked((sbyte)UnpackByte(str));

    /// <summary>
    /// Unpacks byte value from <paramref Identifier="str"/>.
    /// </summary>
    public static byte UnpackByte(ReadOnlySpan<char> str)
    {
        switch (str.Length)
        {
            case 0: return 0;
            case 1: return (byte)(toUInt[str[0]] >> 2);
        }

        // str here has at least 2 chars.
        uint root = toUInt[str[0]];
        return (ValueHeader)(root & 0b11) switch
        {
            ValueHeader.Short => throw new FormatException($"Base64 header is {ValueHeader.Short}, but was expected (s)byte by {nameof(UnpackByte)}."),
            ValueHeader.Int => throw new FormatException($"Base64 header is {ValueHeader.Int}, but was expected (s)byte by {nameof(UnpackByte)}."),
            ValueHeader.Long => throw new FormatException($"Base64 header is {ValueHeader.Long}, but was expected (s)byte by {nameof(UnpackByte)}."),
            _ => (byte)((root >> 2) | (toUInt[str[1]] << 4)),
        };
    }




    /// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===<![CDATA[
    /// .
    /// .                                               byte Methods
    /// .                     Note: Order is inverted (from 2 to 1) to make output more readable.
    /// .
    /// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===]]>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void SByte(sbyte input, Span<char> span, out int writtenLength) => Byte(unchecked((byte)input), span, out writtenLength);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static sbyte ToSByte(string str) => unchecked((sbyte)ToByte(str));
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static sbyte ToSByte(char n2, char n1) => unchecked((sbyte)ToByte(n2, n1));
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static sbyte ToSByte(int n2, int n1) => unchecked((sbyte)ToByte(n2, n1));
    public static void Byte(byte input, Span<char> span, out int writtenLength)
    {
        uint code = input & 0b11_111111u;
        if (span.Length < 2)
            throw new ArgumentException("Output span should be at least 2 characters long!");

        uint value1 = code & 0b00_111111u;
        uint value2 = code & 0b11_000000u;

        value2 >>= 6;

        span[0] = toBase[value2];
        span[1] = toBase[value1];
        writtenLength = 2;
    }

    public static byte ToByte(ReadOnlySpan<byte> span)
    {
        if (span.Length < 2)
            throw new ArgumentException("Input span should be at least 2 characters long!");

        uint value1 = toUInt[span[1]];
        uint value2 = toUInt[span[0]];

        value2 <<= 6;

        return (byte)(value1 | value2);
    }

    public static byte ToByte(ReadOnlySpan<char> span)
    {
        if (span.Length < 2)
            throw new ArgumentException("Input span should be at least 2 characters long!");

        uint value1 = toUInt[span[1]];
        uint value2 = toUInt[span[0]];

        value2 <<= 6;

        return (byte)(value1 | value2);
    }

    public static byte ToByte(char n2, char n1)
    {
        uint value1 = toUInt[n2];
        uint value2 = toUInt[n1];

        value2 <<= 6;

        return (byte)(value1 | value2);
    }

    // Same as the one above, but with integers instead of chars.
    public static byte ToByte(int n2, int n1)
    {
        uint value1 = toUInt[n2];
        uint value2 = toUInt[n1];

        value2 <<= 6;

        return (byte)(value1 | value2);
    }





    /// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===<![CDATA[
    /// .
    /// .                                               ushort Methods
    /// .                     Note: Order is inverted (from 4 to 1) to make output more readable.
    /// .
    /// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===]]>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Short(short input, Span<char> chars, out int writtenLength) => UShort(unchecked((ushort)input), chars, out writtenLength);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static short ToShort(string str) => unchecked((short)ToUShort(str));
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static short ToShort(char n3, char n2, char n1) => unchecked((short)ToUShort(n3, n2, n1));
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static short ToShort(int n3, int n2, int n1) => unchecked((short)ToUShort(n3, n2, n1));
    public static void UShort(ushort input, Span<char> span, out int writtenLength)
    {
        uint code = input & 0b111111_111111_111111u;
        if (span.Length < 3)
            throw new ArgumentException("Output span should be at least 3 characters long!");

        uint value1 = code & 0b000000_000000_111111u;
        uint value2 = code & 0b000000_111111_000000u;
        uint value3 = code & 0b111111_000000_000000u;

        value2 >>= 6;
        value3 >>= 12;

        span[0] = toBase[value3];
        span[1] = toBase[value2];
        span[2] = toBase[value1];
        writtenLength = 3;
    }

    public static ushort ToUShort(ReadOnlySpan<byte> span)
    {
        if (span.Length < 3)
            throw new ArgumentException("Input span should be at least 3 characters long!");

        uint value1 = toUInt[span[2]];
        uint value2 = toUInt[span[1]];
        uint value3 = toUInt[span[0]];

        value2 <<= 6;
        value3 <<= 12;

        return (ushort)(value1 | value2 | value3);
    }

    public static ushort ToUShort(ReadOnlySpan<char> span)
    {
        if (span.Length < 3)
            throw new ArgumentException("Input span should be at least 3 characters long!");

        uint value1 = toUInt[span[2]];
        uint value2 = toUInt[span[1]];
        uint value3 = toUInt[span[0]];

        value2 <<= 6;
        value3 <<= 12;

        return (ushort)(value1 | value2 | value3);
    }

    public static ushort ToUShort(char n3, char n2, char n1)
    {
        uint value1 = toUInt[n3];
        uint value2 = toUInt[n2];
        uint value3 = toUInt[n1];

        value2 <<= 6;
        value3 <<= 12;

        return (ushort)(value1 | value2 | value3);
    }

    // Same as the one above, but with integers instead of chars.
    public static ushort ToUShort(int n3, int n2, int n1)
    {
        uint value1 = toUInt[n3];
        uint value2 = toUInt[n2];
        uint value3 = toUInt[n1];

        value2 <<= 6;
        value3 <<= 12;

        return (ushort)(value1 | value2 | value3);
    }





    /// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===<![CDATA[
    /// .
    /// .                                               uint Formatting
    /// .                     Note: Order is inverted (from 8 to 1) to make output more readable.
    /// .
    /// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===]]>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Int(int input, Span<char> span, out int writtenLength) => UInt(unchecked((uint)input), span, out writtenLength);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int ToInt(ReadOnlySpan<char> span) => unchecked((int)ToUInt(span));
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int ToInt(char n6, char n5, char n4, char n3, char n2, char n1) => unchecked((int)ToUInt(n6, n5, n4, n3, n2, n1));
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int ToInt(int n6, int n5, int n4, int n3, int n2, int n1) => unchecked((int)ToUInt(n6, n5, n4, n3, n2, n1));
    public static void UInt(uint input, Span<char> span, out int writtenLength)
    {
        uint code = input & 0b11_111111_111111_111111_111111_111111u;
        if (span.Length < 6)
            throw new ArgumentException("Output span should be at least 6 characters long!");

        uint value1 = code & 0b00_000000_000000_000000_000000_111111u;
        uint value2 = code & 0b00_000000_000000_000000_111111_000000u;
        uint value3 = code & 0b00_000000_000000_111111_000000_000000u;
        uint value4 = code & 0b00_000000_111111_000000_000000_000000u;
        uint value5 = code & 0b00_111111_000000_000000_000000_000000u;
        uint value6 = code & 0b11_000000_000000_000000_000000_000000u;

        value2 >>= 6;
        value3 >>= 12;
        value4 >>= 18;
        value5 >>= 24;
        value6 >>= 30;

        span[0] = toBase[value6];
        span[1] = toBase[value5];
        span[2] = toBase[value4];
        span[3] = toBase[value3];
        span[4] = toBase[value2];
        span[5] = toBase[value1];
        writtenLength = 6;
    }

    public static uint ToUInt(ReadOnlySpan<byte> span)
    {
        if (span.Length < 6)
            throw new ArgumentException("Input span should be at least 6 characters long!");

        uint value1 = toUInt[span[5]];
        uint value2 = toUInt[span[4]];
        uint value3 = toUInt[span[3]];
        uint value4 = toUInt[span[2]];
        uint value5 = toUInt[span[1]];
        uint value6 = toUInt[span[0]];

        value2 <<= 6;
        value3 <<= 12;
        value4 <<= 18;
        value5 <<= 24;
        value6 <<= 30;

        return value1 | value2 | value3 | value4 | value5 | value6;
    }

    public static uint ToUInt(ReadOnlySpan<char> span)
    {
        if (span.Length < 6)
            throw new ArgumentException("Input span should be at least 6 characters long!");

        uint value1 = toUInt[span[5]];
        uint value2 = toUInt[span[4]];
        uint value3 = toUInt[span[3]];
        uint value4 = toUInt[span[2]];
        uint value5 = toUInt[span[1]];
        uint value6 = toUInt[span[0]];

        value2 <<= 6;
        value3 <<= 12;
        value4 <<= 18;
        value5 <<= 24;
        value6 <<= 30;

        return value1 | value2 | value3 | value4 | value5 | value6;
    }

    public static uint ToUInt(char hex6, char hex5, char hex4,
                              char hex3, char hex2, char hex1)
    {
        uint value1 = toUInt[hex6];
        uint value2 = toUInt[hex5];
        uint value3 = toUInt[hex4];
        uint value4 = toUInt[hex3];
        uint value5 = toUInt[hex2];
        uint value6 = toUInt[hex1];

        value2 <<= 6;
        value3 <<= 12;
        value4 <<= 18;
        value5 <<= 24;
        value6 <<= 30;

        return value1 | value2 | value3 | value4 | value5 | value6;
    }

    // Same as the one above, but with integers instead of chars.
    public static uint ToUInt(int hex6, int hex5, int hex4,
                              int hex3, int hex2, int hex1)
    {
        uint value1 = toUInt[hex6];
        uint value2 = toUInt[hex5];
        uint value3 = toUInt[hex4];
        uint value4 = toUInt[hex3];
        uint value5 = toUInt[hex2];
        uint value6 = toUInt[hex1];

        value2 <<= 6;
        value3 <<= 12;
        value4 <<= 18;
        value5 <<= 24;
        value6 <<= 30;

        return value1 | value2 | value3 | value4 | value5 | value6;
    }





    /// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===<![CDATA[
    /// .
    /// .                                              ulong Formatting
    /// .                     Note: Order is inverted (from 11 to 1) to make output more readable.
    /// .
    /// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===]]>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Long(long input, Span<char> span, out int writtenLength) => ULong(unchecked((ulong)input), span, out writtenLength);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static string Long(long input)
    {
        Span<char> chars = stackalloc char[MaxSpanLength];
        ULong(unchecked((ulong)input), chars, out int writtenLength);
        return new string(chars[..writtenLength]);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static long ToLong(ReadOnlySpan<char> span) => unchecked((long)ToULong(span));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static long ToLong(char n11, char n10, char n9, char n8, char n7, char n6, char n5, char n4, char n3, char n2, char n1)
    {
        return unchecked((long)ToULong(n11, n10, n9, n8, n7, n6, n5, n4, n3, n2, n1));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static long ToLong(int n11, int n10, int n9, int n8, int n7, int n6, int n5, int n4, int n3, int n2, int n1)
    {
        return unchecked((long)ToULong(n11, n10, n9, n8, n7, n6, n5, n4, n3, n2, n1));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static string ULong(ulong input)
    {
        Span<char> chars = stackalloc char[MaxSpanLength];
        ULong(input, chars, out int writtenLength);
        return new string(chars[..writtenLength]);
    }

    public static void ULong(ulong input, Span<char> span, out int writtenLength)
    {
        ulong code = input & 0b1111_111111_111111_111111_111111_111111_111111_111111_111111_111111_111111uL;
        if (span.Length < 11)
            throw new ArgumentException("Output span should be at least 11 characters long!");

        ulong value1 = code & 0b0000_000000_000000_000000_000000_000000_000000_000000_000000_000000_111111uL;
        ulong value2 = code & 0b0000_000000_000000_000000_000000_000000_000000_000000_000000_111111_000000uL;
        ulong value3 = code & 0b0000_000000_000000_000000_000000_000000_000000_000000_111111_000000_000000uL;
        ulong value4 = code & 0b0000_000000_000000_000000_000000_000000_000000_111111_000000_000000_000000uL;
        ulong value5 = code & 0b0000_000000_000000_000000_000000_000000_111111_000000_000000_000000_000000uL;
        ulong value6 = code & 0b0000_000000_000000_000000_000000_111111_000000_000000_000000_000000_000000uL;
        ulong value7 = code & 0b0000_000000_000000_000000_111111_000000_000000_000000_000000_000000_000000uL;
        ulong value8 = code & 0b0000_000000_000000_111111_000000_000000_000000_000000_000000_000000_000000uL;
        ulong value9 = code & 0b0000_000000_111111_000000_000000_000000_000000_000000_000000_000000_000000uL;
        ulong value10 = code & 0b0000_111111_000000_000000_000000_000000_000000_000000_000000_000000_000000uL;
        ulong value11 = code & 0b1111_000000_000000_000000_000000_000000_000000_000000_000000_000000_000000uL;

        value2 >>= 6;
        value3 >>= 12;
        value4 >>= 18;
        value5 >>= 24;
        value6 >>= 30;
        value7 >>= 36;
        value8 >>= 42;
        value9 >>= 48;
        value10 >>= 54;
        value11 >>= 60;

        span[0] = toBase[value11];
        span[1] = toBase[value10];
        span[2] = toBase[value9];
        span[3] = toBase[value8];
        span[4] = toBase[value7];
        span[5] = toBase[value6];
        span[6] = toBase[value5];
        span[7] = toBase[value4];
        span[8] = toBase[value3];
        span[9] = toBase[value2];
        span[10] = toBase[value1];
        writtenLength = 11;
    }

    public static ulong ToULong(ReadOnlySpan<byte> span)
    {
        // Native equivilent:
        //Span<byte> bytes = stackalloc byte[8];
        //Base64.DecodeFromUtf8(response.RequestID, bytes, out _, out int written, true);
        //ulong requestID = MemoryMarshal.Cast<byte, ulong>(bytes)[0];

        if (span.Length < 11)
            throw new ArgumentException("Input span should be at least 11 characters long!");

        ulong value1 = toUInt[span[10]];
        ulong value2 = toUInt[span[9]];
        ulong value3 = toUInt[span[8]];
        ulong value4 = toUInt[span[7]];
        ulong value5 = toUInt[span[6]];
        ulong value6 = toUInt[span[5]];
        ulong value7 = toUInt[span[4]];
        ulong value8 = toUInt[span[3]];
        ulong value9 = toUInt[span[2]];
        ulong value10 = toUInt[span[1]];
        ulong value11 = toUInt[span[0]];

        value2 <<= 6;
        value3 <<= 12;
        value4 <<= 18;
        value5 <<= 24;
        value6 <<= 30;
        value7 <<= 36;
        value8 <<= 42;
        value9 <<= 48;
        value10 <<= 54;
        value11 <<= 60;

        return value1 | value2 | value3 | value4 | value5 | value6 | value7 | value8 | value9 | value10 | value11;
    }

    public static ulong ToULong(ReadOnlySpan<char> span)
    {
        if (span.Length < 11)
            throw new ArgumentException("Input span should be at least 11 characters long!");

        ulong value1 = toUInt[span[10]];
        ulong value2 = toUInt[span[9]];
        ulong value3 = toUInt[span[8]];
        ulong value4 = toUInt[span[7]];
        ulong value5 = toUInt[span[6]];
        ulong value6 = toUInt[span[5]];
        ulong value7 = toUInt[span[4]];
        ulong value8 = toUInt[span[3]];
        ulong value9 = toUInt[span[2]];
        ulong value10 = toUInt[span[1]];
        ulong value11 = toUInt[span[0]];

        value2 <<= 6;
        value3 <<= 12;
        value4 <<= 18;
        value5 <<= 24;
        value6 <<= 30;
        value7 <<= 36;
        value8 <<= 42;
        value9 <<= 48;
        value10 <<= 54;
        value11 <<= 60;

        return value1 | value2 | value3 | value4 | value5 | value6 | value7 | value8 | value9 | value10 | value11;
    }

    public static ulong ToULong(char n11, char n10, char n9, char n8, char n7, char n6, char n5, char n4, char n3, char n2, char n1)
    {
        uint value1 = toUInt[n11];
        uint value2 = toUInt[n10];
        uint value3 = toUInt[n9];
        uint value4 = toUInt[n8];
        uint value5 = toUInt[n7];
        uint value6 = toUInt[n6];
        uint value7 = toUInt[n5];
        uint value8 = toUInt[n4];
        uint value9 = toUInt[n3];
        uint value10 = toUInt[n2];
        uint value11 = toUInt[n1];

        value2 >>= 6;
        value3 >>= 12;
        value4 >>= 18;
        value5 >>= 24;
        value6 >>= 30;
        value7 >>= 36;
        value8 >>= 42;
        value9 >>= 48;
        value10 >>= 54;
        value11 >>= 60;

        return value1 | value2 | value3 | value4 | value5 | value6 | value7 | value8 | value9 | value10 | value11;
    }

    // Same as the one above, but with integers instead of chars.
    public static ulong ToULong(int n11, int n10, int n9, int n8, int n7, int n6, int n5, int n4, int n3, int n2, int n1)
    {
        uint value1 = toUInt[n11];
        uint value2 = toUInt[n10];
        uint value3 = toUInt[n9];
        uint value4 = toUInt[n8];
        uint value5 = toUInt[n7];
        uint value6 = toUInt[n6];
        uint value7 = toUInt[n5];
        uint value8 = toUInt[n4];
        uint value9 = toUInt[n3];
        uint value10 = toUInt[n2];
        uint value11 = toUInt[n1];

        value2 >>= 6;
        value3 >>= 12;
        value4 >>= 18;
        value5 >>= 24;
        value6 >>= 30;
        value7 >>= 36;
        value8 >>= 42;
        value9 >>= 48;
        value10 >>= 54;
        value11 >>= 60;

        return value1 | value2 | value3 | value4 | value5 | value6 | value7 | value8 | value9 | value10 | value11;
    }
}
