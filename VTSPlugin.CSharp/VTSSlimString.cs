using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace VTSPlugin;

/// <summary>
/// Raw UTF8 string from the JSON message.
/// Takes only 16 bytes, which is insane in my opinion.
/// Optimized to do as much deserialization job as possible on a background thread,
///  and then do as little job as possible on the actual main thread.
/// Implementation is inspired by <see cref="ReadOnlyMemory{T}"/>.
/// </summary>
/// <remarks>
/// It can be, in theory, further optimized by re-encoding the string into UTF16 bytes in-place, reusing the same buffer.
/// And then restoring the string directly from that buffer.
/// </remarks>
internal readonly struct VTSSlimString
{
    internal const int SignFlag = int.MinValue;
    internal const int ContentMask = int.MaxValue;

    /// <summary>
    /// Whether the string has no bytes.
    /// </summary>
    public bool IsEmpty
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => (length & ContentMask) == 0;
    }

    /// <summary>
    /// Whether string starts in the underlying byte array.
    /// </summary>
    /// <remarks>
    /// Always 0 for <see langword="string"/>s.
    /// </remarks>
    public int Start
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => start & ContentMask;
    }

    /// <summary>
    /// Length of the raw byte segment used for this string.
    /// </summary>
    /// <remarks>
    /// Not the actual length of the resulting <see langword="string"/>!
    /// Only its UTF8 representation (remember, in C#, <see langword="string"/>s are UTF16).
    /// </remarks>
    public int Length
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => length & ContentMask;
    }

    /// <summary>
    /// Whether underlying value type is a <see langword="string"/>.
    /// </summary>
    /// <remarks>
    /// <see cref="AsString"/> can be used right after this method.
    /// </remarks>
    public bool IsString
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => (start & SignFlag) == default;
    }

    /// <summary>
    /// Whether underlying value type is a <see langword="string"/>.
    /// </summary>
    /// <remarks>
    /// <see cref="AsBytes"/> can be used right after this method.
    /// </remarks>
    public bool IsBytesArray
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => (start & SignFlag) != default;
    }

    /// <summary>
    /// Whether the <see langword="string"/> had to be escaped during deserialization.
    /// </summary>
    /// <remarks>
    /// See also: <seealso cref="Utf8JsonReader.ValueIsEscaped"/>.
    /// Remark: I feel like this value is redundant - raw bytes will always have a non-escaped value.
    /// For us it means that we can simply check if there is a '\' in the text to determine if we should uscape the string.
    /// </remarks>
    public bool ValueIsEscaped
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => length < 0;
    }

    /// <summary>
    /// Either <see langword="byte"/> array, or <see langword="string"/>.
    /// </summary>
    internal readonly object? obj;
    /// <summary>
    /// Index as which the range starts. 0 for <see langword="string"/>s.
    /// </summary>
    /// <remarks>
    /// Sign bit is used as flag.
    /// When set - <see cref="obj"/> is a <see langword="byte"/> array.
    /// When not set - <see cref="obj"/> is a <see langword="string"/>.
    /// </remarks>
    internal readonly int start;
    /// <summary>
    /// Length of the byte segment this string describes.
    /// </summary>
    /// <remarks>
    /// Sign bit is used as flag.
    /// When set - <see cref="obj"/> is a <see langword="byte"/> array of escaped UTF8 bytes.
    /// When not set - <see cref="obj"/> is a <see langword="byte"/> array of unescaped UTF8 bytes.
    /// </remarks>
    internal readonly int length;

    /// <summary>
    /// Constructs <see cref="VTSSlimString"/> from <see langword="string"/>.
    /// </summary>
    /// <remarks>
    /// This allows for reusing <see cref="VTSSlimString"/> in structs, meant for both serialization and deserialization.
    /// </remarks>
    public VTSSlimString(string? str)
    {
        start = 0;
        obj = str;
        length = str is null ? 0 : str.Length;
    }

    /// <summary>
    /// Constructs <see cref="VTSSlimString"/> from the underlying byte array segment, used by a packet during deserialization.
    /// </summary>
    /// <param name="utf8Bytes">Byte array to deserialize per request.</param>
    /// <param name="start">Index at which raw UTF8 string resides.</param>
    /// <param name="length">Length of the raw UTF8 string.</param>
    /// <param name="isValueEscaped">Whether UTF8 string in <paramref name="utf8Bytes"/> was escaped.</param>
    public VTSSlimString(byte[]? utf8Bytes, int start, int length, bool isValueEscaped)
    {
        if (utf8Bytes is null) obj = null;
        else
        {
            if (start < 0)
                throw new ArgumentOutOfRangeException(nameof(start), "Start cannot be negative");
            if (length < 0)
                throw new ArgumentOutOfRangeException(nameof(length), "Length cannot be negative");
            if (utf8Bytes.Length < start + length)
                throw new ArgumentOutOfRangeException(nameof(utf8Bytes), "Start + Length range is beyond array's range.");
            this.start = SignFlag | start; // Negative means it's an array.
            this.length = isValueEscaped ? SignFlag | length : length; // Negative means value is escaped.
            obj = utf8Bytes;
        }
    }

    /// <summary>
    /// Casts underlying <see langword="object"/> to <see langword="string"/> and returns it.
    /// </summary>
    /// <remarks>
    /// If <see cref="IsString"/> is <see langword="false"/> - throws <see cref="InvalidOperationException"/>.
    /// </remarks>
    /// <exception cref="InvalidOperationException">
    /// Underlying <see langword="object"/> is <see langword="byte"/> array, but operation requires <see langword="string"/>.
    /// </exception>
    /// Note: for utmost performance, method is reimplemented in <see cref="VTSSlimStringExtensions.WriteStringValue"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public string? AsString()
    {
        // Should use specifically negated version of its own function.
        // This is so after inlining, JIT can notice two consecutive checks for the same thing.
        // This should, hopefully, reduce around 10-15 cycles, after JIT optimization.
        if (!IsString)
            ThrowIsNotString();
        return Unsafe.As<string?>(obj);
    }

    /// <summary>
    /// Casts underlying <see langword="object"/> to <see langword="byte"/> array and returns it.
    /// </summary>
    /// <remarks>
    /// If <see cref="IsBytesArray"/> is <see langword="false"/> - throws <see cref="InvalidOperationException"/>.
    /// </remarks>
    /// <exception cref="InvalidOperationException">
    /// Underlying <see langword="object"/> is <see langword="string"/>, but operation requires <see langword="byte"/> array.
    /// </exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public byte[]? AsBytes()
    {
        // Should use specifically negated version of its own function.
        // This is so after inlining, JIT can notice two consecutive checks for the same thing.
        // This should, hopefully, reduce around 10-15 cycles, after JIT optimization.
        if (!IsBytesArray)
            ThrowIsNotByteArray();
        return Unsafe.As<byte[]?>(obj);
    }

    /// <summary>
    /// Casts underlying <see langword="object"/> to <see langword="byte"/> array,
    ///  and returns a slice of it this <see cref="VTSSlimString"/> describes.
    /// </summary>
    /// <remarks>
    /// If <see cref="IsBytesArray"/> is <see langword="false"/> - throws <see cref="InvalidOperationException"/>.
    /// </remarks>
    /// <exception cref="InvalidOperationException">
    /// Underlying <see langword="object"/> is <see langword="string"/>, but operation requires <see langword="byte"/> array.
    /// </exception>
    /// Note: for utmost performance, method is reimplemented in <see cref="VTSSlimStringExtensions.WriteStringValue"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlySpan<byte> AsSpan()
    {
        // Should use specifically negated version of its own function.
        // This is so after inlining, JIT can notice two consecutive checks for the same thing.
        // This should, hopefully, reduce around 10-15 cycles, after JIT optimization.
        if (!IsBytesArray)
            ThrowIsNotByteArray();
        return new(Unsafe.As<byte[]?>(obj), start & ContentMask, length & ContentMask);
    }

    [DoesNotReturn]
    [MethodImpl(MethodImplOptions.NoInlining)]
    static void ThrowIsNotByteArray() => throw new InvalidOperationException($"{nameof(VTSSlimString)} is not a byte array!");

    [DoesNotReturn]
    [MethodImpl(MethodImplOptions.NoInlining)]
    static void ThrowIsNotString() => throw new InvalidOperationException($"{nameof(VTSSlimString)} is not a string!");

    /// <inheritdoc/>
    public override string ToString()
    {
        if (ValueIsEscaped) // We will need to reimplement what's under Utf8JsonReader.GetString().
            throw new NotSupportedException("Nah, escaped strings are not supported yet");
        if (IsString)
            return Unsafe.As<string>(obj);

        // Good-old fast re-encoding.
        return VTSAPI.Encoding.GetString(
            Unsafe.As<byte[]>(obj),
            index: start & ContentMask,
            count: length & ContentMask);
    }

    /// <summary>
    /// Directly converts <paramref name="str"/> into <see cref="VTSSlimString"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator VTSSlimString(string str) => new(str);
}
