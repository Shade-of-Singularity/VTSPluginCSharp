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
        JsonValueKind.Array => "object?[]?",
        JsonValueKind.String => "string?",
        JsonValueKind.Number => value.TryGetInt32(out _) ? "int" : "float",
        JsonValueKind.True => "bool",
        JsonValueKind.False => "bool",
        JsonValueKind.Null => "object?",
        _ => throw new SwitchExpressionException(kind),
    };

    public static string GetPropertyName(string name)
    {
        if (name.StartsWith("api", StringComparison.OrdinalIgnoreCase))
            return "API" + name[3..].Trim();
        if (name.StartsWith("ndi", StringComparison.OrdinalIgnoreCase))
            return "NDI" + name[3..].Trim();
        if (name.StartsWith("vts", StringComparison.OrdinalIgnoreCase))
            return "VTS" + name[3..].Trim();
        if (name.StartsWith("id", StringComparison.Ordinal))
            return "ID" + name[2..].Trim();
        return name[..1].ToUpperInvariant() + name[1..].Trim();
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
            if (item.JsonAPI.Length >= VTSAPI.MinimumJSONPacketDataLength)
            {
                JsonDocument doc = JsonDocument.Parse(item.JsonAPI, new() { AllowTrailingCommas = true, CommentHandling = JsonCommentHandling.Skip });
                Analyze(check, names, doc.RootElement);
            }
        }

        foreach (var item in ResponseGenerator.Responses)
        {
            if (item.JsonAPI.Length >= VTSAPI.MinimumJSONPacketDataLength)
            {
                JsonDocument doc = JsonDocument.Parse(item.JsonAPI, new() { AllowTrailingCommas = true, CommentHandling = JsonCommentHandling.Skip });
                Analyze(check, names, doc.RootElement);
            }
        }

        foreach (var item in EventGenerator.Configs)
        {
            if (item.JsonAPI.Length >= VTSAPI.MinimumJSONPacketDataLength)
            {
                JsonDocument doc = JsonDocument.Parse(item.JsonAPI, new() { AllowTrailingCommas = true, CommentHandling = JsonCommentHandling.Skip });
                Analyze(check, names, doc.RootElement);
            }
        }

        foreach (var item in EventGenerator.Events)
        {
            if (item.JsonAPI.Length >= VTSAPI.MinimumJSONPacketDataLength)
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
        temp.AddRange(File.ReadAllLines(RequestExtractor.MainFilePath));
        temp.AddRange(File.ReadAllLines(RequestExtractor.EventsFilePath));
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

    public static void WriteEqualityBoilerplate(IndentedTextWriter w, JsonDocument doc, string str, bool isClass)
    {
        bool isFirst;
        string readonlyToken = isClass ? "" : "readonly ";
        w.WriteLine($$"""/// <inheritdoc/>""");
        w.WriteLine($$"""public {{readonlyToken}}override string ToString() => this.ToLoggingString();""");

        w.WriteLine();
        w.WriteLine($$"""/// <inheritdoc/>""");
        w.WriteLine($$"""// TODO: Review hash code generation.""");
        w.Write($$"""public {{readonlyToken}}override int GetHashCode() => HashCode.Combine(""");
        isFirst = true;
        foreach (var item in doc.RootElement.EnumerateObject())
        {
            string name = GetPropertyName(item.Name);
            if (isFirst)
            {
                isFirst = false;
                w.Write(name);
            }
            else
            {
                w.Write(", ");
                w.Write(name);
            }
        }
        w.WriteLine($$""");""");

        if (isClass)
        {
            WriteClassEquality(w, doc, str);
        }
        else
        {
            WriteStructEquality(w, doc, str);
        }

        w.WriteLine();
        w.WriteLine($$"""/// <inheritdoc/>""");
        w.WriteLine($$"""[MethodImpl(MethodImplOptions.AggressiveInlining)]""");
        w.WriteLine($$"""public static bool operator ==({{str}} left, {{str}} right) => left.Equals(right);""");

        w.WriteLine();
        w.WriteLine($$"""/// <inheritdoc/>""");
        w.WriteLine($$"""[MethodImpl(MethodImplOptions.AggressiveInlining)]""");
        w.WriteLine($$"""public static bool operator !=({{str}} left, {{str}} right) => !left.Equals(right);""");
    }

    static void WriteClassEquality(IndentedTextWriter w, JsonDocument doc, string str)
    {
        w.WriteLine();
        w.WriteLine($$"""/// <inheritdoc/>""");
        w.WriteLine($$"""public override bool Equals(object? obj) => Equals(obj as {{str}});""");

        w.WriteLine();
        w.WriteLine($$"""/// <inheritdoc/>""");
        w.Write($$"""public bool Equals({{str}}? other)""");
        w.WriteLine('{'); w.Indent++;
        w.WriteLine($$"""// TODO: Review equality generation.""");
        w.Write($$"""return other is not null""");
        w.Indent++;
        // Non-array items first.
        foreach (var item in doc.RootElement.EnumerateObject())
        {
            if (item.Value.ValueKind == JsonValueKind.Array)
                continue;

            string name = GetPropertyName(item.Name);
            w.WriteLine();
            w.Write($$"""&& other.{{name}} == {{name}}""");
        }
        // Array items next.
        foreach (var item in doc.RootElement.EnumerateObject())
        {
            if (item.Value.ValueKind != JsonValueKind.Array)
                continue;

            string name = GetPropertyName(item.Name);
            w.WriteLine();
            w.Write($$"""&& other.{{name}}.SafeSequenceEqual({{name}})""");
        }
        w.Write(';');
        w.Indent--;
        w.Indent--;
        w.WriteLine();
        w.WriteLine('}');
    }

    static void WriteStructEquality(IndentedTextWriter w, JsonDocument doc, string str)
    {
        bool isFirst;
        w.WriteLine();
        w.WriteLine($$"""/// <inheritdoc/>""");
        w.WriteLine($$"""public readonly override bool Equals(object? obj) => obj is {{str}} e && Equals(e);""");

        w.WriteLine();
        w.WriteLine($$"""/// <inheritdoc/>""");
        w.Write($$"""public readonly bool Equals({{str}} other)""");
        w.WriteLine('{'); w.Indent++;
        w.WriteLine($$"""// TODO: Review equality generation.""");
        isFirst = true;
        // Non-arrays and array length comparisons first.
        foreach (var item in doc.RootElement.EnumerateObject())
        {
            string name = GetPropertyName(item.Name);
            if (isFirst)
            {
                isFirst = false;
                if (item.Value.ValueKind == JsonValueKind.Array)
                    w.Write($$"""return other.{{name}}.Length == {{name}}.Length""");
                else
                    w.Write($$"""return other.{{name}} == {{name}}""");
                w.Indent++;
            }
            else
            {
                w.WriteLine();
                if (item.Value.ValueKind == JsonValueKind.Array)
                    w.Write($$"""&& other.{{name}}.Length == {{name}}.Length""");
                else
                    w.Write($$"""&& other.{{name}} == {{name}}""");
            }
        }
        // Array item comparisons next.
        foreach (var item in doc.RootElement.EnumerateObject())
        {
            if (item.Value.ValueKind != JsonValueKind.Array)
                continue;

            string name = GetPropertyName(item.Name);
            if (isFirst)
            {
                isFirst = false;
                w.Write($$"""return other.{{name}}.SequenceEqual({{name}})""");
                w.Indent++;
            }
            else
            {
                w.WriteLine();
                w.Write($$"""&& other.{{name}}.SequenceEqual({{name}})""");
            }
        }
        w.Write(';');
        if (!isFirst) w.Indent--;
        w.Indent--;
        w.WriteLine();
        w.WriteLine('}');
    }
}
