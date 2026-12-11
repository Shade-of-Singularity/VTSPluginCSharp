using System.CodeDom.Compiler;
using System.Runtime.CompilerServices;
using System.Text.Json;

namespace VTSPlugin.Tooling.Requests;

public static class CommonGenerator
{
    public static string KindAsString(JsonValueKind kind, JsonElement value) => kind switch
    {
        JsonValueKind.Undefined => "object?",
        JsonValueKind.Object => "object?",
        JsonValueKind.Array => "object?[]",
        JsonValueKind.String => "string?",
        JsonValueKind.Number => value.TryGetSingle(out _) ? "float" : "int",
        JsonValueKind.True => "bool",
        JsonValueKind.False => "bool",
        JsonValueKind.Null => "object?",
        _ => throw new SwitchExpressionException(kind),
    };

    public static string GetPropertyName(string name)
    {
        if (name.StartsWith("api", StringComparison.OrdinalIgnoreCase))
            return "API" + name[3..];
        if (name.StartsWith("ndi", StringComparison.OrdinalIgnoreCase))
            return "NDI" + name[3..];
        if (name.StartsWith("vts", StringComparison.OrdinalIgnoreCase))
            return "VTS" + name[3..];
        if (name.StartsWith("id", StringComparison.Ordinal))
            return "ID" + name[2..];
        return name[..1].ToUpperInvariant() + name[1..];
    }

    public static void GenerateJsonPropertyNames(string outputDirectory)
    {
        Console.WriteLine($"You are about to generate json property names, and output them to: {outputDirectory}");
        Console.Write($"Are you sure? (y/n) ");
        string? line = Console.ReadLine()?.ToLowerInvariant();
        if (line is null || (!line.StartsWith('y') && !line.StartsWith('n')))
        {
            Console.WriteLine($"Invalid input: {line}");
            Console.WriteLine($"Press any key to exit...");
            Console.ReadKey();
            return;
        }

        if (line.StartsWith('n')) return;

        outputDirectory = Path.Combine(outputDirectory, "JsonPropertyNames");
        Directory.CreateDirectory(outputDirectory);
        HashSet<string> check = [
            // Excludes fields, which were manually added since they are very important.
            "active", "port", "instanceID", "errorID", "message",
            "eventName", "subscribe", "config", "subscribedEventCount", "subscribedEvents"
        ];
        List<(string name, string value)> names = [];
        foreach (var item in RequestGenerator.Requests)
        {
            if (item.JsonAPI.Length > 2)
            {
                JsonDocument doc = JsonDocument.Parse(item.JsonAPI, new() { AllowTrailingCommas = true, CommentHandling = JsonCommentHandling.Skip });
                Analyze(check, names, doc.RootElement);
            }
        }

        foreach (var item in ResponseGenerator.Responses)
        {
            if (item.JsonAPI.Length > 2)
            {
                JsonDocument doc = JsonDocument.Parse(item.JsonAPI, new() { AllowTrailingCommas = true, CommentHandling = JsonCommentHandling.Skip });
                Analyze(check, names, doc.RootElement);
            }
        }

        using StringWriter s = new();
        s.WriteLine("#region Common Property Names");
        foreach (var (name, value) in names)
        {
            s.WriteLine($"""public const string {name} = "{value}";""");
        }
        s.WriteLine("#endregion");

        s.WriteLine();
        s.WriteLine("#region UTF8 ReadOnlyMemory blocks");
        foreach (var (name, _) in names)
        {
            s.WriteLine();
            s.WriteLine($$"""/// <inheritdoc cref="{{name}}"/>""");
            s.WriteLine($"""public static readonly ReadOnlyMemory<byte> {name}Bytes = Encoding.GetBytes({name});""");
        }
        s.WriteLine("#endregion");

        File.WriteAllText($"{outputDirectory}/JsonPropertyNames.cs", s.ToString());

        // Simplifications:
        static void Analyze(HashSet<string> check, List<(string name, string value)> names, JsonElement element)
        {
            switch (element.ValueKind)
            {
                case JsonValueKind.Object:
                    foreach (var p in element.EnumerateObject())
                    {
                        Register(check, names, p.Name);
                        Analyze(check, names, p.Value);
                    }
                    break;
                case JsonValueKind.Array:
                    foreach (var p in element.EnumerateArray())
                    {
                        Analyze(check, names, p);
                    }
                    break;

                case JsonValueKind.Undefined:
                case JsonValueKind.String:
                case JsonValueKind.Number:
                case JsonValueKind.True:
                case JsonValueKind.False:
                case JsonValueKind.Null:
                    break;

                default: throw new SwitchExpressionException(element.ValueKind);
            }

            static void Register(HashSet<string> check, List<(string name, string value)> names, string name)
            {
                if (check.Add(name))
                    names.Add((name: GetPropertyName(name), name));
            }
        }
    }

    public static void GenerateMessageTypes(string outputDirectory)
    {
        Console.WriteLine($"You are about to generate message types, and output them to: {outputDirectory}");
        Console.Write($"Are you sure? (y/n) ");
        string? line = Console.ReadLine()?.ToLowerInvariant();
        if (line is null || (!line.StartsWith('y') && !line.StartsWith('n')))
        {
            Console.WriteLine($"Invalid input: {line}");
            Console.WriteLine($"Press any key to exit...");
            Console.ReadKey();
            return;
        }

        if (line.StartsWith('n')) return;

        outputDirectory = Path.Combine(outputDirectory, "MessageTypes");
        Directory.CreateDirectory(outputDirectory);
        HashSet<string> check = ["APIError"]; // Excludes fields, which were manually added since they are very important.
        List<string> names = [];
        foreach (var item in RequestGenerator.Requests)
        {
            if (check.Add(item.Name))
                names.Add(item.Name);
        }

        foreach (var item in ResponseGenerator.Responses)
        {
            if (check.Add(item.Name))
                names.Add(item.Name);
        }

        using StringWriter s = new();
        s.WriteLine("#region Common Property Names");
        foreach (var name in names)
        {
            s.WriteLine($"""public const string {name} = "{name}";""");
        }
        s.WriteLine("#endregion");

        s.WriteLine();
        s.WriteLine("#region UTF8 ReadOnlyMemory blocks");
        foreach (var name in names)
        {
            s.WriteLine();
            s.WriteLine($$"""/// <inheritdoc cref="{{name}}"/>""");
            s.WriteLine($"""public static readonly ReadOnlyMemory<byte> {name}Bytes = Encoding.GetBytes({name});""");
        }
        s.WriteLine("#endregion");

        File.WriteAllText($"{outputDirectory}/MessageTypes.cs", s.ToString());
    }
    public static void ExtractEventNames(string outputDirectory)
    {
        Console.WriteLine($"You are about to generate event names, and output them to: {outputDirectory}");
        Console.Write($"Are you sure? (y/n) ");
        string? line = Console.ReadLine()?.ToLowerInvariant();
        if (line is null || (!line.StartsWith('y') && !line.StartsWith('n')))
        {
            Console.WriteLine($"Invalid input: {line}");
            Console.WriteLine($"Press any key to exit...");
            Console.ReadKey();
            return;
        }

        if (line.StartsWith('n')) return;

        outputDirectory = Path.Combine(outputDirectory, "Descriptors");
        Directory.CreateDirectory(outputDirectory);
        using FileStream stream = File.Open(
            Path.Combine(outputDirectory, "EventNames.cs"), FileMode.Create);
        using StreamWriter s = new(stream, leaveOpen: true) { AutoFlush = true };
        using IndentedTextWriter w = new(s);
        List<string> temp = [];
        temp.AddRange(File.ReadAllLines(RequestExctractor.MainFilePath));
        temp.AddRange(File.ReadAllLines(RequestExctractor.EventsFilePath));
        string[] lines = [.. temp];
        List<string> names = [];
        foreach (var str in lines)
        {
            const string EventNameProperty = "\"eventName\":";
            if (str.Contains(EventNameProperty))
            {
                names.Add(str.Replace(EventNameProperty, "").Trim().Replace("\"", "").Replace(",", ""));
            }
        }

        s.WriteLine("#region Common Event Names");
        foreach (var name in names)
        {
            s.WriteLine($"""public const string {name} = "{name}";""");
        }
        s.WriteLine("#endregion");

        s.WriteLine();
        s.WriteLine("#region UTF8 ReadOnlyMemory blocks");
        foreach (var name in names)
        {
            s.WriteLine();
            s.WriteLine($$"""/// <inheritdoc cref="{{name}}"/>""");
            s.WriteLine($"""public static readonly ReadOnlyMemory<byte> {name}Bytes = Encoding.GetBytes({name});""");
        }
        s.WriteLine("#endregion");
    }
}
