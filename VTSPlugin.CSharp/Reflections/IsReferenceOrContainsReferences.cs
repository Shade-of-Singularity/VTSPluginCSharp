using System.Reflection;
using System.Runtime.CompilerServices;

namespace VTSPlugin.Reflections;

/// <summary>
/// Evaluates whether a type <typeparamref name="T"/> is a reference, or contains any reference types.
/// Used in all pools and buffers to identify whether buffers should be cleared before returning then to pools.
/// </summary>
public static class IsReferenceOrContainsReferences<T>
#if NET9_0_OR_GREATER
    where T : allows ref struct
#endif
{
    public static bool Result
#if NETSTANDARD2_0
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get;
    } = HasReferences(Nesting ??= [with(TypeEqualityComparer.Instance)], typeof(T));
    [ThreadStatic] static HashSet<Type>? Nesting;
    static bool HasReferences(HashSet<Type> nesting, Type type)
    {
        // Note: we might consider making it a non-recursive function later.
        if (!type.IsValueType)
            goto ReferencesFound; // It's a reference in itself.

        if (nesting.Add(type))
            goto ReferencesFound; // Only references can contain themselves.

        foreach (var field in type.GetRuntimeFields())
        {
            if (field.IsStatic) continue;
            if (HasReferences(nesting, field.FieldType))
                goto ReferencesFound;
        }

        nesting.Remove(type);
        return false;

        ReferencesFound:
        nesting.Clear();
        return true;
    }
#else
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => RuntimeHelpers.IsReferenceOrContainsReferences<T>();
    }
#endif
}
