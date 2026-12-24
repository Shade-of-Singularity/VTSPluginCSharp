using System.Runtime.CompilerServices;

namespace VTSPlugin;

internal static class BitwiseHelpers
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int RoundUpToPoT(int v)
    {
#if NET6_0_OR_GREATER
        return (int)System.Numerics.BitOperations.RoundUpToPowerOf2((uint)v);
#else
        // Software fallback where PoT is not supported.
        if (v < 2) return 2;

        v--;
        v |= v >> 1;
        v |= v >> 2;
        v |= v >> 4;
        v |= v >> 8;
        v |= v >> 16;
        return v + 1;
#endif
    }
}
