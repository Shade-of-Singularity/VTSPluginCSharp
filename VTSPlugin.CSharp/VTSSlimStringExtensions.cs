using System.Runtime.CompilerServices;
using System.Text.Json;
using VTSPlugin.Parsing;

namespace VTSPlugin;

internal static class VTSSlimStringExtensions
{
    /// <summary>
    /// Reads <see cref="JsonTokenType.String"/> as <see cref="VTSSlimString"/>
    /// with 0 heap allocation for later lazy initialization.
    /// </summary>
    /// <remarks>
    /// Can be later read using <see cref="WriteString(Utf8JsonWriter, VTSSlimString)"/> variations.
    /// </remarks>
    public static VTSSlimString GetSlimString(this scoped ref Utf8JsonReader reader, byte[] utf8Bytes)
    {
        if (reader.TokenType != JsonTokenType.String)
            VTSJsonHelpers.ThrowExpectedString(reader.TokenType);

        int start = (int)reader.TokenStartIndex + 1;
        int length = Math.Max(0, reader.ValueSpan.Length - 2);
        return new(utf8Bytes, Math.Min(start, length), length, reader.ValueIsEscaped);
    }

    /// <summary>
    /// Writes <see cref="VTSSlimString"/> to <paramref name="writer"/> as <see cref="JsonTokenType.String"/>
    /// under a provided <paramref name="utf8PropertyName"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void WriteString(this Utf8JsonWriter writer, string propertyName, VTSSlimString str)
    {
        writer.WritePropertyName(propertyName);
        writer.WriteStringValue(str);
    }

    /// <summary>
    /// Writes <see cref="VTSSlimString"/> to <paramref name="writer"/> as <see cref="JsonTokenType.String"/>
    /// under a provided <paramref name="propertyName"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void WriteString(this Utf8JsonWriter writer, ReadOnlySpan<char> propertyName, VTSSlimString str)
    {
        writer.WritePropertyName(propertyName);
        writer.WriteStringValue(str);
    }

    /// <summary>
    /// Writes <see cref="VTSSlimString"/> to <paramref name="writer"/> as <see cref="JsonTokenType.String"/>
    /// under a provided <paramref name="propertyName"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void WriteString(this Utf8JsonWriter writer, JsonEncodedText propertyName, VTSSlimString str)
    {
        writer.WritePropertyName(propertyName);
        writer.WriteStringValue(str);
    }

    /// <summary>
    /// Writes <see cref="VTSSlimString"/> to <paramref name="writer"/> as <see cref="JsonTokenType.String"/>
    /// under a provided <paramref name="propertyName"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void WriteString(this Utf8JsonWriter writer, ReadOnlySpan<byte> utf8PropertyName, VTSSlimString str)
    {
        writer.WritePropertyName(utf8PropertyName);
        writer.WriteStringValue(str);
    }

    /// <summary>
    /// Writes <see cref="VTSSlimString"/> to <paramref name="writer"/> as <see cref="JsonTokenType.String"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void WriteStringValue(this Utf8JsonWriter writer, VTSSlimString str)
    {
        if (str.IsString)
            writer.WriteStringValue(Unsafe.As<string?>(str.obj));
        else
            writer.WriteStringValue(new ReadOnlySpan<byte>(
                array: Unsafe.As<byte[]?>(str.obj),
                start: str.start & VTSSlimString.ContentMask,
                length: str.length & VTSSlimString.ContentMask));
    }
}
