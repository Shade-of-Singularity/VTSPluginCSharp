using Tomlyn.Serialization;

namespace VTSPlugin.SourceGen.DataFiles;

/// <summary>
/// Type of template to use for the data type.
/// </summary>
[TomlConverter(typeof(DataKindTomlConverter))]
public enum DataKind
{
    /// <summary>
    /// <see langword="struct"/>-based low-allocation variation for single-threaded processing.
    /// </summary>
    Standard,
    /// <summary>
    /// <see langword="class"/>-based type, which can traverse thread boundary without object packing.
    /// </summary>
    Bound,
    /// <summary>
    /// <see langword="struct"/>-based zero-allocation variation of the type for main-thread processing.
    /// </summary>
    Slim,
}