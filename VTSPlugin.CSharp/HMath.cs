// DarkJune, Shade of Singularity (SoG), 2026.

using System.Runtime.CompilerServices;

namespace VTSPlugin;

/// <summary>
/// Provides highest-performance imlementations for math functions.
/// </summary>
public static class HMath
{
    /// <summary>
    /// Branchless <see cref="Math.Abs(float)"/>
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int Abs(int value)
    {
        int mask = value >> 31;
        value ^= mask;
        value -= mask;
        return value;
    }

    /// <summary>
    /// Branchless <see cref="Math.Abs"/>
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static long Abs(long value)
    {
        long mask = value >> 63;
        value ^= mask;
        value -= mask;
        return value;
    }

    /// <summary>
    /// Branchless <see cref="Math.Abs"/>
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static unsafe float Abs(float value)
    {
        int v = *(int*)&value;
        int mask = v >> 31;
        v ^= mask;
        v -= mask;
        return *&v;
    }

    /// <summary>
    /// Branchless <see cref="Math.Abs"/>
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static unsafe double Abs(double value)
    {
        long v = *(long*)&value;
        long mask = v >> 63;
        v ^= mask;
        v -= mask;
        return *&v;
    }



    /// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===<![CDATA[
    /// .
    /// .                                                   Clamp
    /// .
    /// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===]]>
    /// <summary>
    /// Branchless <see cref="Math.Clamp"/>
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int Clamp(int value, int min, int max) => Min(max, Max(min, value));

    /// <summary>
    /// Branchless <see cref="Math.Clamp"/>
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static uint Clamp(uint value, uint min, uint max) => Min(max, Max(min, value));

    /// <summary>
    /// Branchless <see cref="Math.Clamp"/>
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static long Clamp(long value, long min, long max) => Min(max, Max(min, value));

    /// <summary>
    /// Branchless <see cref="Math.Clamp"/>
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ulong Clamp(ulong value, ulong min, ulong max) => Min(max, Max(min, value));

    /// <summary>
    /// Branchless <see cref="Math.Clamp"/>
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static float Clamp(float value, float min, float max) => Min(max, Max(min, value));

    /// <summary>
    /// Branchless <see cref="Math.Clamp"/>
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static double Clamp(double value, double min, double max) => Min(max, Max(min, value));



    /// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===<![CDATA[
    /// .
    /// .                                                   Clamp01
    /// .
    /// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===]]>
    /// <summary>
    /// Branchless <see cref="UnityEngine.Mathf.Clamp01"/>
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static float Clamp01(float value) => Min(1, Max(0, value));

    /// <summary>
    /// Branchless <see cref="UnityEngine.Mathf.Clamp01"/>
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static double Clamp01(double value) => Min(1, Max(0, value));



    /// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===<![CDATA[
    /// .
    /// .                                                    Min
    /// .
    /// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===]]>
    /// <summary>
    /// Branchless <see cref="Math.Min"/>
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int Min(int a, int b)
    {
        int difference = a - b;
        int signMask = difference >> 31;
        return b + (difference & signMask);
    }

    /// <summary>
    /// Branchless <see cref="Math.Min"/>
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static uint Min(uint a, uint b) => b + (a - b);

    /// <summary>
    /// Branchless <see cref="Math.Min"/>
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static long Min(long a, long b)
    {
        long difference = a - b;
        long signMask = difference >> 63;
        return b + (difference & signMask);
    }

    /// <summary>
    /// Branchless <see cref="Math.Min"/>
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ulong Min(ulong a, ulong b) => b + (a - b);

    /// <summary>
    /// Branchless <see cref="Math.Min"/>
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static unsafe float Min(float a, float b)
    {
        int aa = *(int*)&a;
        int bb = *(int*)&b;
        int difference = aa - bb;
        int signMask = difference >> 31;
        int result = bb + (difference & signMask);
        return *&result;
    }

    /// <summary>
    /// Branchless <see cref="Math.Min"/>
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static unsafe double Min(double a, double b)
    {
        long aa = *(long*)&a;
        long bb = *(long*)&b;
        long difference = aa - bb;
        long signMask = difference >> 63;
        long result = bb + (difference & signMask);
        return *&result;
    }



    /// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===<![CDATA[
    /// .
    /// .                                                    Max
    /// .
    /// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===]]>
    /// <summary>
    /// Branchless <see cref="Math.Max"/>
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int Max(int a, int b)
    {
        int difference = a - b;
        int signMask = difference >> 31;
        return a - (difference & signMask);
    }

    /// <summary>
    /// Branchless <see cref="Math.Max"/>
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static uint Max(uint a, uint b) => a - (a - b);

    /// <summary>
    /// Branchless <see cref="Math.Max"/>
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static long Max(long a, long b)
    {
        long difference = a - b;
        long signMask = difference >> 63;
        return a - (difference & signMask);
    }

    /// <summary>
    /// Branchless <see cref="Math.Max"/>
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ulong Max(ulong a, ulong b) => a - (a - b);

    /// <summary>
    /// Branchless <see cref="Math.Min"/>
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static unsafe float Max(float a, float b)
    {
        int aa = *(int*)&a;
        int bb = *(int*)&b;
        int difference = aa - bb;
        int signMask = difference >> 31;
        int result = aa - (difference & signMask);
        return *&result;
    }

    /// <summary>
    /// Branchless <see cref="Math.Min"/>
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static unsafe double Max(double a, double b)
    {
        long aa = *(long*)&a;
        long bb = *(long*)&b;
        long difference = aa - bb;
        long signMask = difference >> 63;
        long result = aa - (difference & signMask);
        return *&result;
    }
}
