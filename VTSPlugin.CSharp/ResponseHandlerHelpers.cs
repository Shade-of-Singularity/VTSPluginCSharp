using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace VTSPlugin;

/// <summary>
/// Helpers for working with <see cref="IVTSResponseHandler"/>s.
/// </summary>
public static class VTSResponseHandlerHelpers
{
    [DoesNotReturn]
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static void ThrowMultithreadedWorkflowNotSupported(Type type)
    {
        throw new InvalidOperationException($"Type ({type.Name}) does not support regular multithreading workflow.");
    }

    [DoesNotReturn]
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static void ThrowSinglethreadedWorkflowNotSupported(Type type)
    {
        throw new InvalidOperationException($"Type ({type.Name}) does not support regular singlethreading workflow.");
    }
}
