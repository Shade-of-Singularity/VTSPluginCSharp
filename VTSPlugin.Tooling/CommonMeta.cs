using System.Text.Json;

namespace VTSPlugin.Tooling;

/// <summary>
/// Common information both struct and a class shares.
/// This is usually information about inner objects, and whether said objects
///  should be implemented as a shared struct, or as two separate declaration - struct and a class.
/// </summary>
public readonly ref struct CommonMeta
{
    public JsonDocument RootDoc { get; init; }
    public Dictionary<string, FieldKind> KindLookup { get; init; }
}
