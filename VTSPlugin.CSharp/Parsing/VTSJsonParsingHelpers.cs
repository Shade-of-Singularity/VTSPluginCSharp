using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text.Json;

namespace VTSPlugin.Parsing;

/// <summary>
/// Helpers functions and exception throwers for parsing JSON data.
/// </summary>
public static class VTSJsonParsingHelpers
{
    /// <exception cref="JsonException">About expected token mismatch.</exception>
    [DoesNotReturn]
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static void ThrowExpectedNumber(JsonTokenType token) => throw new JsonException($"Expected number, but got {token}.");

    /// <exception cref="JsonException">About expected token mismatch.</exception>
    [DoesNotReturn]
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static void ThrowExpectedBoolean(JsonTokenType token) => throw new JsonException($"Expected boolean, but got {token}.");

    /// <exception cref="JsonException">About expected token mismatch.</exception>
    [DoesNotReturn]
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static void ThrowExpectedObject(JsonTokenType token) => throw new JsonException($"Expected json object, but got {token}.");

    /// <exception cref="JsonException">About expected token mismatch.</exception>
    [DoesNotReturn]
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static void ThrowExpectedArray(JsonTokenType token) => throw new JsonException($"Expected array, but got {token}.");

    /// <exception cref="JsonException">About expected token mismatch.</exception>
    [DoesNotReturn]
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static void ThrowExpectedString(JsonTokenType token) => throw new JsonException($"Expected string, but got {token}.");
}
