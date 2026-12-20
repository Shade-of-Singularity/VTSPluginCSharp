using Cysharp.Threading.Tasks;
using System.Runtime.CompilerServices;
using System.Threading.Tasks.Sources;
using VTSPlugin.Pooling;

namespace VTSPlugin;

/// <summary>
/// <see langword="async"/>-based request response handler.
/// </summary>
/// <remarks>
/// Use <see cref="IsSuccessful"/> to check for the request result.
/// </remarks>
/// Note: Returns the actual handler instead of the result, to optimize <see cref="UniTask{T}"/> struct size.
public sealed class VTSAsyncResponseHandler
    : IUniTaskSource<VTSAsyncResponseHandler>, IVTSAsyncResponseHandler<VTSAsyncResponseHandler>, IVTSResponseHandler, IDisposable
{
    /// <remarks>
    /// <see langword="async"/>-based responses use <see cref="SynchronizationContext"/> and avoid <see cref="IVTSDispatcher"/>
    /// (and so <see cref="AllowDispatching"/> always returns <see langword="false"/>).
    /// </remarks>
    /// <inheritdoc/>
    bool IVTSResponseHandler.AllowDispatching => false;
    /// <summary>
    /// <see cref="UniTask"/> for awaiting a response to a request.
    /// </summary>
    /// <remarks>
    /// Do NOT use yourself! Should be used and returned EXCLUSIVELY in <see cref="VTSRequestSenderExtensions"/>!
    /// </remarks>
    UniTask<VTSAsyncResponseHandler> IVTSAsyncResponseHandler<VTSAsyncResponseHandler>.Task => new(this, Source.Version);

    // Deserialization:
    /// <summary>
    /// <see cref="VTSPlugin.ErrorID"/> from the error message.
    /// </summary>
    public ErrorID ErrorID { get; private set; } = ErrorID.None;
    /// <summary>
    /// Error message from the APIError result, or <see cref="string.Empty"/> if there was nothing.
    /// </summary>
    /// <remarks>
    /// Error message is allocated as a <see langword="string"/>.
    /// Error messages do not appear unless something goes bad, and if it does - you'll usually log or display it anyway.
    /// So we allocate it. If we won't do it - consumer most likely will.
    /// </remarks>
    public string ErrorMessage { get; private set; } = string.Empty;

    // Async:
    private UniTaskCompletionSourceCore<VTSAsyncResponseHandler> Source;
    private short Version;

    /// <summary>
    /// .ctor is private, because <see cref="Create"/> should always be used instead.
    /// </summary>
    private VTSAsyncResponseHandler() { }

    /// <summary>
    /// Whether the request was successful (with no guarantees for whether <see cref="TData"/> was provided or not).
    /// </summary>
    /// <remarks>
    /// Otherwise, <see cref="ErrorID"/> and in most cases <see cref="ErrorMessage"/> are provided.
    /// </remarks>
    /// <returns>
    /// <see langword="true"/> if request was successful.
    /// <see langword="false"/> otherwise.
    /// </returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool IsSuccessful() => ErrorID == ErrorID.None;

    /// <summary>
    /// Retrieves instance of <see cref="VTSAsyncResponseHandler"/> from a pool.
    /// </summary>
    /// <remarks>
    /// Must be returned to the <see cref="VTSPool"/> directly, or by using <see cref="Return"/> or <see cref="Dispose"/>.
    /// (Note: <see cref="VTSPlugin"/> does it for you, unless you directly modified the code to change this)
    /// </remarks>
    public static VTSAsyncResponseHandler Create()
    {
        var handler = VTSPool.Rent<VTSAsyncResponseHandler>(static () => new());
        handler.Version = handler.Source.Version;
        return handler;
    }

    VTSAsyncResponseHandler IUniTaskSource<VTSAsyncResponseHandler>.GetResult(short token) => Source.GetResult(token);
    VTSAsyncResponseHandler IValueTaskSource<VTSAsyncResponseHandler>.GetResult(short token) => Source.GetResult(token);
    void IUniTaskSource.GetResult(short token) => ((IValueTaskSource)this).GetResult(token);
    UniTaskStatus IUniTaskSource<VTSAsyncResponseHandler>.GetStatus(short token) => Source.GetStatus(token);
    UniTaskStatus IUniTaskSource.GetStatus(short token) => Source.GetStatus(token);
    UniTaskStatus IUniTaskSource.UnsafeGetStatus() => Source.UnsafeGetStatus();
    void IUniTaskSource<VTSAsyncResponseHandler>.OnCompleted(Action<object> continuation, object state, short token) => Source.OnCompleted(continuation, state, token);
    void IUniTaskSource.OnCompleted(Action<object> continuation, object state, short token) => Source.OnCompleted(continuation, state, token);

    /// <inheritdoc/>
    void IVTSResponseHandler.SetPacket(ReadOnlyPoolableSegment<byte> jsonDataPacket) => jsonDataPacket.Dispose(); // Unnecessary.

    /// <inheritdoc/>
    void IVTSResponseHandler.Deserialize() { } // Nothing to deserialize.

    /// <inheritdoc/>
    void IVTSResponseHandler.SetError(ErrorID errorID, string errorMessage)
    {
        if (Version == Source.Version)
        {
            ErrorID = errorID;
            ErrorMessage = errorMessage;

            // Calls after packet disposal just in case packet is observed by other threads.
            Source.TrySetResult(this);
        }
    }

    /// <inheritdoc/>
    void IVTSResponseHandler.SetSuccess()
    {
        if (Version == Source.Version)
        {
            ErrorID = ErrorID.None;
            ErrorMessage = string.Empty;

            // Calls after packet disposal just in case packet is observed by other threads.
            Source.TrySetResult(this);
        }
    }

    /// <inheritdoc/>
    void IVTSResponseHandler.Invoke() { } // Nothing to invoke nor return.

    /// <inheritdoc/>
    void IVTSResponseHandler.Process(ReadOnlyPoolableSegment<byte> jsonDataPacket)
    {
        ErrorID = ErrorID.None;
        jsonDataPacket.Dispose(); // Unnecessary.
    }

    /// <remarks>
    /// Also returns this <see cref="VTSAsyncResponseHandler{TData}"/> to the <see cref="VTSPool"/> to be reused later.
    /// </remarks>
    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Dispose() => ((IVTSPoolable)this).Return();

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    void IVTSPoolable.Return()
    {
        if (Version == Source.Version)
            VTSPool.Return(this);
    }

    /// <inheritdoc/>
    void IVTSPoolable.Reset()
    {
        ErrorID = ErrorID.None;
        ErrorMessage = string.Empty;
        Source.Reset();
    }
}
