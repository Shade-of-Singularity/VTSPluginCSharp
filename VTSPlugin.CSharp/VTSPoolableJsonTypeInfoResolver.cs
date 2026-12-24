using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using VTSPlugin.Pooling;

namespace VTSPlugin;

/// <summary>
/// Implementation that will use object instances pooled from <see cref="VTSPool"/> for any object with <see cref="VTSJsonConstructibleWithAttribute"/>.
/// </summary
[Obsolete("Retired because we cannot ensure that the caller will dispose json constructible instances properly", error: true)]
internal sealed class VTSPoolableJsonTypeInfoResolver : DefaultJsonTypeInfoResolver
{
    /// <summary>
    /// Static instance to use in all VTS Json deserializers, that require pooling.
    /// </summary>
    public static readonly VTSPoolableJsonTypeInfoResolver Instance = new();

    /// <summary>
    /// .ctor is private because <see cref="Instance"/> should always be used instead.
    /// </summary>
    private VTSPoolableJsonTypeInfoResolver() { }

    /// <inheritdoc/>
    public override JsonTypeInfo GetTypeInfo(Type type, JsonSerializerOptions options)
    {
        JsonTypeInfo info = base.GetTypeInfo(type, options);
        if (type.IsDefined(typeof(VTSJsonConstructibleWithAttribute), false))
        {
            try
            {
                var attribute = type.GetCustomAttribute<VTSJsonConstructibleWithAttribute>(inherit: false)!;
                var method = type.GetMethod(attribute.MethodName, VTSJsonConstructibleWithAttribute.MethodBindingFlags);
                if (method is null)
                {
                    if (IVTSLogger.Default.ShouldLogError())
                        IVTSLogger.Default.LogError($"Type {type.Name} has {nameof(VTSJsonConstructibleWithAttribute)}, but no method can be found!");
                }
                else if (method.ReturnType != typeof(object))
                {
                    if (IVTSLogger.Default.ShouldLogError())
                        IVTSLogger.Default.LogError($"JSON constructor method '{method.Name}' should have 'object' as its return value!");
                }
                else if (method.ContainsGenericParameters)
                {
                    if (IVTSLogger.Default.ShouldLogError())
                        IVTSLogger.Default.LogError($"JSON constructor method '{method.Name}' cannot have generic parameters!");
                }
                else if (method.GetParameters().Length != 0)
                {
                    if (IVTSLogger.Default.ShouldLogError())
                        IVTSLogger.Default.LogError($"JSON constructor method '{method.Name}' should not have any parameters!");
                }
                else
                {
#if NET5_0_OR_GREATER
                    info.CreateObject = method.CreateDelegate<Func<object>>();
#else
                    info.CreateObject = (Func<object>)method.CreateDelegate(typeof(Func<object>));
#endif
                }
            }
            catch (Exception ex)
            {
                IVTSLogger.Default.LogException(ex, $"[{nameof(VTSPoolableJsonTypeInfoResolver)}]");
            }
        }
        return info;
    }
}
