namespace VTSPlugin.SourceGen.DataFiles;

/// <inheritdoc/>
public sealed class DataInfoEqualityComparer : IEqualityComparer<DataInfo>
{
    public static readonly DataInfoEqualityComparer Instance = new();
    private DataInfoEqualityComparer() { }

    /// <inheritdoc/>
    public int GetHashCode(DataInfo obj) => obj.TypeName is null ? 0 : obj.TypeName.GetHashCode();

    /// <inheritdoc/>
    public bool Equals(DataInfo x, DataInfo y)
    {
        return x.TypeName is not null && y.TypeName is not null && x.TypeName == y.TypeName;
    }
}

