using System.Runtime.CompilerServices;

namespace VTSPlugin;

/// <summary>
/// Helpful extensions when working with <see cref="IVTSEndPoint"/>s.
/// </summary>
public static class VTSEndPointExtensions
{
    const long TicksTo100Nanoseconds = 1000;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static TimeSpan TimeSinceLastKeepAlive(this IVTSEndPoint ep) => TimeSinceLastKeepAlive(ep, (uint)Environment.TickCount);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static TimeSpan TimeSinceLastKeepAlive(this IVTSEndPoint ep, uint tickNow) => new(TicksSinceLastKeepAlive(ep, tickNow) * TicksTo100Nanoseconds);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static uint TicksSinceLastKeepAlive(this IVTSEndPoint ep) => TicksSinceLastKeepAlive(ep, (uint)Environment.TickCount);
    public static uint TicksSinceLastKeepAlive(this IVTSEndPoint ep, uint tickNow)
    {
        uint last = ep.LastKeepAliveTick;
        return last < tickNow
            ? Math.Max(0, tickNow - last)
            : Math.Max(0, int.MaxValue - last - tickNow);
    }
}
