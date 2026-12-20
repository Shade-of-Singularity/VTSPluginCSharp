using Cysharp.Threading.Tasks;

namespace VTSPlugin;

/// <summary>
/// Variation of the <see cref="IVTSResponseHandler"/> to handle <see langword="async"/> responses.
/// </summary>
/// <typeparam name="TResult">What the underlying <see langword="async"/> task returns.</typeparam>
public interface IVTSAsyncResponseHandler<TResult> : IVTSResponseHandler
{
    /// <summary>
    /// Task for awaiting request response deserialization.
    /// </summary>
    UniTask<TResult> Task { get; }
}
