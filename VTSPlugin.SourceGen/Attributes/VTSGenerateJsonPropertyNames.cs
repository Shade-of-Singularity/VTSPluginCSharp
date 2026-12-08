namespace VTSPlugin.SourceGen.Attributes;

/// <summary>
/// Used by the internal generator for JsonPropertyNames static classes.
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct)]
public sealed class VTSGenerateJsonPropertyNames : Attribute
{
    public Type? NamesProvider { get; set; }
    public VTSGenerateJsonPropertyNames() { }
    public VTSGenerateJsonPropertyNames(Type provider) => NamesProvider = provider;
}
