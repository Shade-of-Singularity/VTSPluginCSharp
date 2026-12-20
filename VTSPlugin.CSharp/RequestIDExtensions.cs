using System.Runtime.CompilerServices;
using System.Text.Json;
using VTSPlugin.Parsing;

namespace VTSPlugin;

/// <summary>
/// Useful extensions for working with <see cref="RequestID"/>s.
/// </summary>
public static class RequestIDExtensions
{
    /// <summary>
    /// Reads <see cref="RequestID"/> from the <see cref="Utf8JsonReader"/>.
    /// </summary>
    /// <exception cref="InvalidOperationException">Cannot read <see cref="RequestID"/> from current <see cref="Utf8JsonReader.ValueSpan"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static RequestID GetRequestID(ref this Utf8JsonReader reader) => new(QuickEncode.GetUInt64(reader.ValueSpan));

    /// <summary>
    /// Writes <see cref="RequestID"/> value to the <see cref="Utf8JsonWriter"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void WriteRequestIDValue(this Utf8JsonWriter writer, RequestID requestID)
    {
        if (writer is null)
            throw new ArgumentNullException(nameof(writer));

        WriteRequestIDValueInternal(writer, requestID);
    }

    /// <summary>
    /// Writes <see cref="RequestID"/> value to the <see cref="Utf8JsonWriter"/>.
    /// </summary>
    /// <inheritdoc cref=" Utf8JsonWriter.WritePropertyName(string)"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void WriteRequestID(this Utf8JsonWriter writer, string propertyName, RequestID requestID)
    {
        if (writer is null)
            throw new ArgumentNullException(nameof(writer));

        writer.WritePropertyName(propertyName);
        WriteRequestIDValueInternal(writer, requestID);
    }

    /// <summary>
    /// Writes <see cref="RequestID"/> value to the <see cref="Utf8JsonWriter"/>.
    /// </summary>
    /// <inheritdoc cref=" Utf8JsonWriter.WritePropertyName(JsonEncodedText)"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void WriteRequestID(this Utf8JsonWriter writer, JsonEncodedText propertyName, RequestID requestID)
    {
        if (writer is null)
            throw new ArgumentNullException(nameof(writer));

        writer.WritePropertyName(propertyName);
        WriteRequestIDValueInternal(writer, requestID);
    }

    /// <summary>
    /// Writes <see cref="RequestID"/> value to the <see cref="Utf8JsonWriter"/>.
    /// </summary>
    /// <inheritdoc cref=" Utf8JsonWriter.WritePropertyName(ReadOnlySpan{byte})"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void WriteRequestID(this Utf8JsonWriter writer, ReadOnlySpan<byte> utf8PropertyName, RequestID requestID)
    {
        if (writer is null)
            throw new ArgumentNullException(nameof(writer));

        writer.WritePropertyName(utf8PropertyName);
        WriteRequestIDValueInternal(writer, requestID);
    }

    /// <summary>
    /// Writes <see cref="RequestID"/> value to the <see cref="Utf8JsonWriter"/>.
    /// </summary>
    /// <inheritdoc cref=" Utf8JsonWriter.WritePropertyName(ReadOnlySpan{char})"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void WriteRequestID(this Utf8JsonWriter writer, ReadOnlySpan<char> propertyName, RequestID requestID)
    {
        if (writer is null)
            throw new ArgumentNullException(nameof(writer));

        writer.WritePropertyName(propertyName);
        WriteRequestIDValueInternal(writer, requestID);
    }

    /// <summary>
    /// Writes <see cref="RequestID"/> value to the <see cref="Utf8JsonWriter"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static void WriteRequestIDValueInternal(this Utf8JsonWriter writer, RequestID requestID)
    {
        Span<byte> bytes = stackalloc byte[QuickEncode.Int64EncodedLength + 2];
        bytes[0] = (byte)'"';
        bytes[QuickEncode.Int64EncodedLength + 1] = (byte)'"';
        QuickEncode.Encode(requestID.ID, bytes[1..^1]);
        writer.WriteRawValue(bytes, skipInputValidation: true);
    }
}