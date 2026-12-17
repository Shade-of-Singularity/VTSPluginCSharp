namespace VTSPlugin.Tooling;

public readonly ref struct PacketMeta
{
    public const string NameKey = "{name}";
    public string[] Usings { get; init; }
    public string? Namespace { get; init; }
    public bool IsNamespaceFileScoped { get; init; }
    public string ClassNameFormat { get; init; }
    public string StructNameFormat { get; init; }
}
