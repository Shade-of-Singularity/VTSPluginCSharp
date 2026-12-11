namespace VTSPlugin.Tooling.Requests;

public static partial class EventGenerator
{
    public readonly struct EventInfo
    {
        public string Name { get; init; }
        public string JsonAPI { get; init; }
        public string DocsLink { get; init; }
    }

    public readonly struct EventConfigInfo
    {
        public string Name { get; init; }
        public string JsonAPI { get; init; }
        public string DocsLink { get; init; }
    }

    public static void GenerateEventConfigs(string outputDirectory)
    {

    }

    public static void GenerateEventCallbacks(string outputDirectory)
    {

    }
}
