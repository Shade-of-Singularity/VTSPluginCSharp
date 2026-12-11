using System.CodeDom.Compiler;
using System.Text;

namespace VTSPlugin.Tooling.Requests;

public static class RequestExctractor
{
    public const string DocsURLBase = "https://github.com/DenchiSoft/VTubeStudio";
    public const string MainFilePath = "F:/Projects/DenchiSoft/VTubeStudioDocs/README.md";
    public const string EventsFilePath = "F:/Projects/DenchiSoft/VTubeStudioDocs/Events/README.md";
    public static void ExtractRequests(string outputDirectory)
    {
        Console.WriteLine($"You are about to generate request descriptors, and output them to: {outputDirectory}");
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
            Path.Combine(outputDirectory, "Requests.cs"), FileMode.Create);
        using StreamWriter s = new(stream, leaveOpen: true) { AutoFlush = true };
        using IndentedTextWriter w = new(s);
        w.WriteLine("namespace VTSPlugin.Tooling.Requests;");
        w.WriteLine();
        w.WriteLine("partial class RequestGenerator");
        w.WriteLine('{'); w.Indent++;
        w.WriteLine("public static readonly List<RequestInfo> Requests = [");
        w.Indent++;
        foreach (var r in GetRequests())
        {
            w.WriteLine("new() {"); w.Indent++;
            w.WriteLine($"Name = \"{r.Name}\",");
            w.WriteLine($"DocsLink = \"{r.DocsLink}\",");
            if (r.JsonAPI.Length > "{}".Length)
            {
                w.WriteLine($"JsonAPI = \"\"\"");
                foreach (var l in r.JsonAPI
                    .Split(["\r\n", "\r", "\n"], StringSplitOptions.None))
                    w.WriteLine(l);
                w.WriteLine($"\"\"\",");
            }
            else w.WriteLine($"JsonAPI = \"\"");
            w.Indent--; w.WriteLine("},");
        }
        w.Indent--; w.WriteLine("];");
        w.Indent--; w.WriteLine('}');
    }

    public static void ExtractResponses(string outputDirectory)
    {
        Console.WriteLine($"You are about to generate response descriptors, and output them to: {outputDirectory}");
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
            Path.Combine(outputDirectory, "Responses.cs"), FileMode.Create);
        using StreamWriter s = new(stream, leaveOpen: true) { AutoFlush = true };
        using IndentedTextWriter w = new(s, "    ");
        w.WriteLine("namespace VTSPlugin.Tooling.Requests;");
        w.WriteLine();
        w.WriteLine("partial class ResponseGenerator");
        w.WriteLine('{'); w.Indent++;
        w.WriteLine("public static readonly List<ResponseInfo> Responses = [");
        w.Indent++;
        foreach (var r in GetResponses())
        {
            w.WriteLine("new() {"); w.Indent++;
            w.WriteLine($"Name = \"{r.Name}\",");
            w.WriteLine($"DocsLink = \"{r.DocsLink}\",");
            if (r.JsonAPI.Length > "{}".Length)
            {
                w.WriteLine($"JsonAPI = \"\"\"");
                foreach (var l in r.JsonAPI
                    .Split(["\r\n", "\r", "\n"], StringSplitOptions.None))
                    w.WriteLine(l);
                w.WriteLine($"\"\"\",");
            }
            else w.WriteLine($"JsonAPI = \"\"");
            w.Indent--; w.WriteLine("},");
        }
        w.Indent--; w.WriteLine("];");
        w.Indent--; w.WriteLine('}');
    }

    public static List<RequestGenerator.RequestInfo> GetRequests()
    {
        List<RequestGenerator.RequestInfo> results = [];
        List<string> temp = [];
        temp.AddRange(File.ReadAllLines(MainFilePath));
        temp.AddRange(File.ReadAllLines(EventsFilePath));
        string[] lines = [.. temp];

        for (int i = 0; i < lines.Length; i++)
        {
            if (lines[i].Contains("REQUEST", StringComparison.Ordinal))
            {
                var e = Extract(ref i, lines);
                results.Add(new()
                {
                    Name = e.Name
                    ?? throw new ArgumentException(nameof(e.Name)),
                    DocsLink = e.DocsLink
                    ?? throw new ArgumentException(nameof(e.DocsLink)),
                    JsonAPI = e.JsonAPI
                    ?? throw new ArgumentException(nameof(e.JsonAPI)),
                });
            }
        }

        return results;
    }

    public static List<ResponseGenerator.ResponseInfo> GetResponses()
    {
        List<ResponseGenerator.ResponseInfo> results = [];
        List<string> temp = [];
        temp.AddRange(File.ReadAllLines(MainFilePath));
        temp.AddRange(File.ReadAllLines(EventsFilePath));
        string[] lines = [.. temp];

        for (int i = 0; i < lines.Length; i++)
        {
            if (lines[i].Contains("RESPONSE", StringComparison.Ordinal))
            {
                var e = Extract(ref i, lines);
                results.Add(new()
                {
                    Name = e.Name
                    ?? throw new ArgumentException(nameof(e.Name)),
                    DocsLink = e.DocsLink
                    ?? throw new ArgumentException(nameof(e.DocsLink)),
                    JsonAPI = e.JsonAPI
                    ?? throw new ArgumentException(nameof(e.JsonAPI)),
                });
            }
        }

        return results;
    }

    static readonly StringBuilder Builder = new();
    record struct Entry(string? Name, string? DocsLink, string? JsonAPI);
    static Entry Extract(ref int i, string[] lines)
    {
        string? category = null;
        for (int j = i; j >= 0; j--)
        {
            if (lines[j].TrimStart().StartsWith("### "))
            {
                category = string.Empty;
                break;
            }
            if (lines[j].TrimStart().StartsWith("## "))
            {
                category = lines[j].Replace("#", "").Replace("*", "");
                category = category.Replace("\"", "").Replace("(", "");
                category = category.Replace(")", "");
                category = category.ToLowerInvariant();
                category = category.Trim().Replace(' ', '-');
                break;
            }
        }

        string link = string.Empty;
        if (!string.IsNullOrWhiteSpace(category))
        {
            link = $"{DocsURLBase}#{category}";
        }


        Builder.Clear();
        string? name = null;
        bool hasData = false;
        int indentation = 0;
        for (; i < lines.Length; i++)
        {
            string ctx = lines[i];
            if (ctx.Trim() == "```") // ignores  ```json declarations.
                break;

            ctx = ctx.TrimEnd().Replace("\t", "    ");

            // Fixes missing commas in the request JSONs.
            if (!ctx.EndsWith('}') && !ctx.EndsWith(']')
                && !ctx.EndsWith('[') && !ctx.EndsWith('{')
                && !ctx.EndsWith(':') && !ctx.EndsWith(',')
                && i + 1 < lines.Length)
            {
                string next = lines[i + 1];
                if (!next.EndsWith('}') && !next.EndsWith(']')
                    && !ctx.EndsWith('[') && !ctx.EndsWith('{')
                    && !ctx.EndsWith(':'))
                    ctx = ctx + ",";
            }

            if (ctx.StartsWith('\t'))
                ctx = ctx[1..];
            else if (ctx.StartsWith("    "))
                ctx = ctx[4..];

            const string DataField = "\"data\":";
            if (ctx.Contains(DataField))
            {
                ctx = ctx.Replace(DataField, "").TrimStart();
                hasData = true;
                if (ctx.Contains('{') && ctx.Contains('}'))
                {
                    Builder.Append("{}");
                    break;
                }
            }

            if (hasData)
            {
                if (ctx.TrimEnd().EndsWith('{'))
                {
                    indentation++;
                    Builder.AppendLine(ctx);
                }
                else if (ctx.TrimStart().StartsWith('}'))
                {
                    indentation--;
                    if (indentation == 0)
                    {
                        Builder.Append(ctx);
                        break;
                    }
                    Builder.AppendLine(ctx);
                }
                else if (indentation > 0)
                {
                    Builder.AppendLine(ctx);
                }
            }

            const string MessageTypeProperty = "\"messageType\":";
            if (lines[i].Contains(MessageTypeProperty))
            {
                name = lines[i].Replace(MessageTypeProperty, "");
                name = name.Replace(":", "").Replace(" ", "").Replace(",", "");
                name = name.Replace("\"", "").Replace("\t", "");
            }
        }

        return new(name, link, Builder.ToString());
    }
}
