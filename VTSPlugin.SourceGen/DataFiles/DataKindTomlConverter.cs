using Tomlyn.Serialization;

namespace VTSPlugin.SourceGen.DataFiles;

/// <summary>
/// Converter for <see cref="DataKind"/>.
/// </summary>
public sealed class DataKindTomlConverter : TomlConverter<DataKind>
{
    /// <inheritdoc/>
    public override DataKind Read(TomlReader reader)
    {
        var value = reader.GetString();
        if (value.Equals(nameof(DataKind.Standard), StringComparison.OrdinalIgnoreCase))
            return DataKind.Standard;
        if (value.Equals(nameof(DataKind.Bound), StringComparison.OrdinalIgnoreCase))
            return DataKind.Bound;
        if (value.Equals(nameof(DataKind.Slim), StringComparison.OrdinalIgnoreCase))
            return DataKind.Slim;
        throw new InvalidDataException($"Cannot parse ({value}) to {nameof(DataKind)}!");
    }

    /// <inheritdoc/>
    public override void Write(TomlWriter writer, DataKind value) => writer.WriteStringValue(value switch
    {
        DataKind.Standard => "standard",
        DataKind.Bound => "bound",
        DataKind.Slim => "slim",
        _ => "standard",
    });
}