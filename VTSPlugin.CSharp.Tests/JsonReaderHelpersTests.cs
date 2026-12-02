using System.Text;
using System.Text.Json;

namespace VTSPlugin.Tests;

[TestClass]
public sealed class JsonReaderHelpersTests
{
    [TestMethod]
    public void ValueMemory()
    {
        const string Json = """{ "value": "test" }""";
        ReadOnlyMemory<byte> memory = Encoding.UTF8.GetBytes(Json);
        Utf8JsonReader reader = new(memory.Span);
        reader.Read(); // Detects StartObject token.
        reader.Read(); // Detects PropertyName token.
        reader.Read(); // Detects String token.
        Assert.IsTrue(reader.ValueMemory(memory).Span.SequenceEqual(Encoding.UTF8.GetBytes("test")));
    }
}
