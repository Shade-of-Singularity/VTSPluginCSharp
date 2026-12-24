using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text.Json;

namespace VTSPlugin.Parsing;

/// <summary>
/// Helpers functions and exception throwers for parsing JSON data.
/// </summary>
public static class VTSJsonHelpers
{
    /// <exception cref="JsonException">About expected token mismatch.</exception>
    [DoesNotReturn]
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static void ThrowExpectedPropertyName(JsonTokenType token)
    {
        throw new JsonException($"Expected property name token, but got {token}.");
    }

    /// <exception cref="JsonException">About expected token mismatch.</exception>
    [DoesNotReturn]
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static void ThrowExpectedPropertyNameOrEndObject(JsonTokenType token)
    {
        throw new JsonException($"Expected property name or end object tokens, but got {token}.");
    }

    /// <exception cref="JsonException">About expected token mismatch.</exception>
    [DoesNotReturn]
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static void ThrowExpectedNumber(JsonTokenType token)
    {
        throw new JsonException($"Expected a number token, but got {token}.");
    }

    /// <exception cref="JsonException">About expected token mismatch.</exception>
    [DoesNotReturn]
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static void ThrowExpectedBoolean(JsonTokenType token)
    {
        throw new JsonException($"Expected a boolean token, but got {token}.");
    }

    /// <exception cref="JsonException">About expected token mismatch.</exception>
    [DoesNotReturn]
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static void ThrowExpectedObject(JsonTokenType token)
    {
        throw new JsonException($"Expected json object, but got {token}.");
    }

    /// <exception cref="JsonException">About expected token mismatch.</exception>
    [DoesNotReturn]
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static void ThrowExpectedStartObject(JsonTokenType token)
    {
        throw new JsonException($"Expected start object token, but got {token}.");
    }

    /// <exception cref="JsonException">About expected token mismatch.</exception>
    [DoesNotReturn]
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static void ThrowExpectedStartObjectOrNull(JsonTokenType token)
    {
        throw new JsonException($"Expected start object or null tokens, but got {token}.");
    }

    /// <exception cref="JsonException">About expected token mismatch.</exception>
    [DoesNotReturn]
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static void ThrowExpectedEndObject(JsonTokenType token)
    {
        throw new JsonException($"Expected end object token, but got {token}.");
    }

    /// <exception cref="JsonException">About expected token mismatch.</exception>
    [DoesNotReturn]
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static void ThrowExpectedArray(JsonTokenType token)
    {
        throw new JsonException($"Expected array, but got {token}.");
    }

    /// <exception cref="JsonException">About expected token mismatch.</exception>
    [DoesNotReturn]
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static void ThrowExpectedStartArray(JsonTokenType token)
    {
        throw new JsonException($"Expected start array token, but got {token}.");
    }

    /// <exception cref="JsonException">About expected token mismatch.</exception>
    [DoesNotReturn]
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static void ThrowExpectedEndArray(JsonTokenType token)
    {
        throw new JsonException($"Expected end array token, but got {token}.");
    }

    /// <exception cref="JsonException">About expected token mismatch.</exception>
    [DoesNotReturn]
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static void ThrowExpectedString(JsonTokenType token)
    {
        throw new JsonException($"Expected string, but got {token}.");
    }

    /// <exception cref="JsonException">Could not parse data into <paramref name="type"/>.</exception>
    [DoesNotReturn]
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static void ThrowCouldNotParse(Type type)
    {
        throw new JsonException($"Could not parse data into {type.Name}.");
    }

    /// <exception cref="SwitchExpressionException">Switch exception for <paramref name="unmatchedValue"/> value.</exception>
    [DoesNotReturn]
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static T ThrowSwitchExpression<T>(object unmatchedValue) => throw new SwitchExpressionException(unmatchedValue);
}
