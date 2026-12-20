using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using VTSPlugin.Parsing;

namespace VTSPlugin.Structs;

/// <summary>
/// Mode in which injected parameter values are applied.
/// </summary>
/// <remarks>
/// API docs: https://github.com/DenchiSoft/VTubeStudio#feeding-in-data-for-default-or-custom-parameters
/// </remarks>
[JsonConverter(typeof(VTSParameterInjectionModeJsonConverter))]
public enum VTSParameterInjectionMode
{
    /// <summary>
    /// Value is overwritten completely, or partially if weight value is specified.
    /// </summary>
    /// <remarks>
    /// Only one plugin can control such a parameter at once.
    /// API returns error when multiple parameters try to set the same parameter.
    /// </remarks>
    [JsonPropertyName("set")] Set = 0,
    /// <summary>
    /// Value is modified additively. Weight parameter is ignored.
    /// </summary>
    /// <remarks>
    /// Multiple plugins can add values to the same parameter.
    /// </remarks>
    [JsonPropertyName("add")] Add = 1,
}

/// <summary>
/// Converter for <see cref="VTSParameterInjectionMode"/>.
/// </summary>
public sealed class VTSParameterInjectionModeJsonConverter : JsonConverter<VTSParameterInjectionMode>
{
    /// <inheritdoc/>
    public override VTSParameterInjectionMode Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        return reader.GetParameterInjectionMode();
    }

    /// <inheritdoc/>
    public override void Write(Utf8JsonWriter writer, VTSParameterInjectionMode value, JsonSerializerOptions options)
    {
        writer.WriteValue(value);
    }
}


partial class VTSJsonParsers // ParameterInjectionMode
{
    public static VTSParameterInjectionMode GetParameterInjectionMode(this scoped ref Utf8JsonReader reader)
    {
        if (reader.TokenType != JsonTokenType.String)
            VTSJsonHelpers.ThrowExpectedString(reader.TokenType);

        if (TryParse(reader.ValueSpan, out var mode))
            return mode;

        VTSJsonHelpers.ThrowCouldNotParse(typeof(VTSParameterInjectionMode));
        return default;
    }

    public static bool TryParse(ReadOnlySpan<byte> bytes, out VTSParameterInjectionMode mode)
    {
        if (bytes.SequenceEqual("set"u8))
        {
            mode = VTSParameterInjectionMode.Set;
            return true;
        }
        else if (bytes.SequenceEqual("add"u8))
        {
            mode = VTSParameterInjectionMode.Add;
            return true;
        }
        mode = default;
        return false;
    }

    public static void WriteValue(this Utf8JsonWriter writer, VTSParameterInjectionMode mode) => writer.WriteRawValue(mode switch
    {
        VTSParameterInjectionMode.Set => "\"set\""u8,
        VTSParameterInjectionMode.Add => "\"add\""u8,
        _ => throw new SwitchExpressionException(mode),
    }, skipInputValidation: true);
}