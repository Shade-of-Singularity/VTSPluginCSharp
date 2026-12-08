using Cysharp.Threading.Tasks;
using System.Runtime.CompilerServices;

namespace VTSPlugin;

/// <summary>
/// Struct for describing a result of a <see cref="UniTask{T}"/>-based request.
/// </summary>
public readonly struct RequestResult(ErrorID errorID, string errorMessage)
{
    /// <summary>
    /// Default successful result.
    /// </summary>
    /// <remarks>
    /// Different from <see langword="default"/>,
    /// since <see cref="VTSPlugin.ErrorID"/> of 0 maps to <see cref="ErrorID.InternalServerError"/>!
    /// </remarks>
    public static RequestResult Successful
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => new(ErrorID.None, string.Empty);
    }
    /// <summary>
    /// Whether request were successful or not.
    /// </summary>
    public readonly bool IsSuccessful
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => ErrorID == ErrorID.None;
    }
    /// <summary>
    /// Whether request have failed or not.
    /// </summary>
    /// <remarks>
    /// <see cref="ErrorID"/> and likely <see cref="ErrorMessage"/> are both set when this value is <see langword="true"/>.
    /// </remarks>
    public readonly bool IsFailed
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => ErrorID != ErrorID.None;
    }
    /// <summary>
    /// ErrorID from the error message.
    /// </summary>
    public readonly ErrorID ErrorID { get; } = errorID;
    /// <remarks>
    /// Error message is allocated as a <see langword="string"/>.
    /// Error messages do not appear unless something goes bad, and if it does - you'll usually log or display it anyway.
    /// So we allocate it. If we won't do it - most likely consumer will.
    /// </remarks>
    public readonly string ErrorMessage { get; } = errorMessage;
}
