using System.Runtime.CompilerServices;

namespace VTSPlugin;

internal static class BitwiseHelpers
{
#if !NETSTANDARD
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
#endif
    public static int RoundUpToPoT(int v)
    {
#if NETSTANDARD
        if (v < 2) return 2;

        v--;
        v |= v >> 1;
        v |= v >> 2;
        v |= v >> 4;
        v |= v >> 8;
        v |= v >> 16;
        return v + 1;
#else
        return (int)System.Numerics.BitOperations.RoundUpToPowerOf2((uint)v);
#endif
    }
}
