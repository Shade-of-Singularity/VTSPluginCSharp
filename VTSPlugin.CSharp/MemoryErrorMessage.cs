using System.Text;

namespace VTSPlugin;

/// <summary>
/// Wrapper around different messages that can occur in packet deserialization.
/// Can use either <see cref="string"/> or not yet re-encoded <see cref="ReadOnlyMemory{T}"/> as input.
/// </summary>
public readonly struct MemoryErrorMessage(string? message, ReadOnlyMemory<byte> utf8)
{
    public readonly string? message = message;
    public readonly ReadOnlyMemory<byte> utf8 = utf8;
    public readonly override string ToString() => message ?? Encoding.UTF8.GetString(utf8.Span);
    public static implicit operator MemoryErrorMessage(ReadOnlyMemory<byte> utf8) => new(default, utf8);
    public static implicit operator MemoryErrorMessage(string message) => new(message, ReadOnlyMemory<byte>.Empty);
}
