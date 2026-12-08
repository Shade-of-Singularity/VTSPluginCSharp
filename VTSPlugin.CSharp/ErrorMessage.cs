using System.Text;

/// Notes:
/// 1. VTSPlugin will use INotifyPropertyChanged in WPF.
/// 2. Default implementation for each target environment should already be either concurrent or not.

namespace VTSPlugin;

/// <summary>
/// Wrapper around different messages that can occur in stack-only deserialization.
/// </summary>
/// <remarks>
/// For stack-only operations, usually only <see cref="utf8"/> is set.
/// For normal operations, usually <see cref="message"/> is set instead.
/// </remarks>
public readonly ref struct ErrorMessage(string? message, ReadOnlySpan<byte> utf8)
{
    public readonly string? message = message;
    public readonly ReadOnlySpan<byte> utf8 = utf8;
    public override string ToString() => message ?? Encoding.UTF8.GetString(utf8);
    public static implicit operator ErrorMessage(ReadOnlySpan<byte> utf8) => new(null, utf8);
    public static implicit operator ErrorMessage(string message) => new(message, default);
    public static implicit operator ErrorMessage(MemoryErrorMessage m) => new(m.message, m.utf8.Span);
}
