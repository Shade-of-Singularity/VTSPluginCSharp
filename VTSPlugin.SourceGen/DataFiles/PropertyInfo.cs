using Tomlyn.Serialization;

namespace VTSPlugin.SourceGen.DataFiles;

/// <summary>
/// Describes JSON property's underlying data type, used to represent it in C# code.
/// </summary>
public sealed class PropertyInfo
{
    /// <summary>
    /// Name of the property.
    /// </summary>
    /// <remarks>
    /// If not provided - resolved from the Json property name.
    /// </remarks>
    [TomlPropertyName("name")] public string? Name { get; set; }
    /// <summary>
    /// Name of the data type.
    /// </summary>
    /// <remarks>
    /// Full name disambiguation (i.e. VTSPlugin.Structs.MyDataType) might work, but is not tested yet.
    /// </remarks>
    [TomlPropertyName("type")] public string? Type { get; set; }
    /// <summary>
    /// Whether <see cref="Type"/> is a reference type, and thus should support nullability.
    /// </summary>
    [TomlPropertyName("isReference")] public bool IsReference { get; set; }
    /// <summary>
    /// Whether this property is an array property in the Json data.
    /// </summary>
    [TomlPropertyName("isArray")] public bool IsArray { get; set; }
    /// <summary>
    /// XAML description for the property.
    /// </summary>
    [TomlPropertyName("about")] public string? About { get; set; }
    /// <summary>
    /// Reader function to use for reading this type.
    /// </summary>
    /// <remarks>
    /// Supports <see cref="string.Format(string, object, object, object)"/>:
    /// <para>{0} - generic type of the property</para>
    /// <para>{1} - C# property name</para>
    /// <para>{2} - UTF8 C# property name: <c>"myProperty"u8</c></para>
    /// </remarks>
    [TomlPropertyName("reader")] public string? Reader { get; set; }
    /// <summary>
    /// Writer function to use for writing this type.
    /// </summary>
    /// <remarks>
    /// Supports <see cref="string.Format(string, object, object, object)"/>:
    /// <para>{0} - generic type of the property</para>
    /// <para>{1} - C# property name</para>
    /// <para>{2} - UTF8 C# property name: <c>"myProperty"u8</c></para>
    /// </remarks>
    [TomlPropertyName("writer")] public string? Writer { get; set; }
    /// <summary>
    /// Whether to ignore writing value if writing its default value, or a zero length collection.
    /// </summary>
    [TomlPropertyName("optional")] public bool Optional { get; set; }
    /// <summary>
    /// What default value does this property holds.
    /// Deserialized based on value kind.
    /// </summary>
    /// <remarks>
    /// If not provided, but <see cref="Optional"/> is set - default to <see langword="default"/>.
    /// Additionally, incompatible with json objects. Those always use <see langword="default"/>, and fail at compile time.
    /// </remarks>
    [TomlPropertyName("default")] public string? DefaultValue { get; set; }
}
