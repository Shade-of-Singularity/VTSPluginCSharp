using Tomlyn.Serialization;

namespace VTSPlugin.Tooling;

/// <summary>
/// Settings, common between all generators.
/// </summary>
public sealed class CommonSettings
{
    public static readonly CommonSettings Default = new()
    {
        Usings = [
            "System.Runtime.CompilerServices",
            "System.Text.Json.Serialization",
            "VTSPlugin.Pooling",
        ],
        Namespace = "VTSPlugin",
        UseFileScopedNamespace = true,
    };

    [TomlSingleOrArray]
    [TomlPropertyName("usings")]
    public string[]? Usings { get; set; }

    [TomlPropertyName("namespace")]
    public string? Namespace { get; set; }

    [TomlPropertyName("useFileScopedNamespace")]
    public bool UseFileScopedNamespace { get; set; }
}