namespace VTSPlugin.Attributes;

/// <summary>
/// Instructs VTSPlugin.SourceGen library to generate request method variations:
/// <para>1. <see langword="async"/>-based request.</para>
/// <para>2. <see langword="delegate"/>-based stateless request.</para>
/// <para>3. <see langword="delegate"/>-based stateful request.</para>
/// VTSPlugin.SourceGen should be referenced as analyzer for this to take effect.
/// </summary>
/// <param name="dataName">Name of the data class</param>
[AttributeUsage(AttributeTargets.Method)]
public sealed class VTSGenerateRequestAPIMethodsAttribute() : Attribute
{
    /// <summary>
    /// Type of the response class/struct, which the request should expect.
    /// </summary>
    /// <remarks>
    /// If not provided - generated method will be plain - missing a data field.
    /// If response will have one - it will be ignored.
    /// </remarks>
    public Type? ResponseType { get; set; }
}
