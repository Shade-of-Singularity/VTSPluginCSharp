namespace VTSPlugin.SourceGen.Attributes;

/// <summary>
/// While analyzers are enabled, generates 5 request sending methods:
/// 1. <see langword="async"/>-based request handler.
/// 2. Stateless <see langword="delegate"/>-based request handler.
/// 3. Stateful <see langword="delegate"/>-based request handler.
/// 4. Stateless stack-only <see langword="delegate"/>-based request handler.
/// 5. Stateful
/// </summary>
[AttributeUsage(AttributeTargets.Method)]
public sealed class VTSGenerateRequestAPIMethods(string deserializerName, string dataStructName) : Attribute
{
    public string? DeserializerName { get; set; } = deserializerName;
    public string? DataStructName { get; set; } = dataStructName;
}
