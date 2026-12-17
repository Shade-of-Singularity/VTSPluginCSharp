using System.Runtime.InteropServices;
using System.Text.Json;

namespace VTSPlugin;

/// <summary>
/// Data unit without any data, which can be used in workflows, expecting no data.
/// </summary>
/// <remarks>
/// Used for testing purposes. Should not be exposed to API.
/// </remarks>
[StructLayout(LayoutKind.Sequential, Size = 1)]
internal readonly struct DataUnit : IEquatable<DataUnit>, IVTSJsonSerializable, IVTSJsonDeserializable, IDisposable
{
    public static readonly DataUnit Default = default;
    public void Deserialize(scoped ref Utf8JsonReader reader) { }
    public void Serialize(Utf8JsonWriter writer)
    {
        writer.WriteStartObject();
        writer.WriteEndObject();
    }
    public void Dispose() { }
    public bool Equals(DataUnit other) => true;
    public override bool Equals(object? obj) => obj is DataUnit;
    public static bool operator ==(DataUnit left, DataUnit right) => left.Equals(right);
    public static bool operator !=(DataUnit left, DataUnit right) => !left.Equals(right);
    public override int GetHashCode() => 0;
}
