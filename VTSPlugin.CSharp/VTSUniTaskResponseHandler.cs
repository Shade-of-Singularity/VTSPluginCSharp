using Cysharp.Threading.Tasks;
using System.Threading.Tasks.Sources;
using VTSPlugin.Pooling;

namespace VTSPlugin;

public sealed class VTSUniTaskResponseHandler : IUniTaskSource<VTSResponse>, IVTSResponseHandler
{
    /// <inheritdoc/>
    public bool AllowDispatching => false; // UniTask doesn't use Dispatcher and relies on SynchronizationContext to dispatch await yields instead.
    /// <summary>
    /// <see cref="UniTask"/> for awaiting a response to a request.
    /// </summary>
    public UniTask<VTSResponse> Task => new(this, Source.Version);

    private UniTaskCompletionSourceCore<VTSResponse> Source;
    private short Version;

    /// <summary>
    /// .ctor is private, because <see cref="Create"/> should always be used instead.
    /// </summary>
    private VTSUniTaskResponseHandler() { }

    /// <summary>
    /// Retrieves instance of <see cref="VTSUniTaskResponseHandler"/> from a pool.
    /// </summary>
    /// <remarks>
    /// Provided instance will be automatically returned back to pool after <see cref="Task"/> yields a result.
    /// </remarks>
    public static VTSUniTaskResponseHandler Create()
    {
        var handler = VTSPool.Rent<VTSUniTaskResponseHandler>(static () => new());
        handler.Version = handler.Source.Version;
        return handler;
    }

    VTSResponse IUniTaskSource<VTSResponse>.GetResult(short token) => Source.GetResult(token);
    VTSResponse IValueTaskSource<VTSResponse>.GetResult(short token) => Source.GetResult(token);
    void IUniTaskSource.GetResult(short token) => ((IValueTaskSource)this).GetResult(token);
    UniTaskStatus IUniTaskSource<VTSResponse>.GetStatus(short token) => Source.GetStatus(token);
    UniTaskStatus IUniTaskSource.GetStatus(short token) => Source.GetStatus(token);
    UniTaskStatus IUniTaskSource.UnsafeGetStatus() => Source.UnsafeGetStatus();
    void IUniTaskSource<VTSResponse>.OnCompleted(Action<object> continuation, object state, short token) => Source.OnCompleted(continuation, state, token);
    void IUniTaskSource.OnCompleted(Action<object> continuation, object state, short token) => Source.OnCompleted(continuation, state, token);

    /// <inheritdoc/>
    public void SetPacket(ReadOnlyPoolableSegment<byte> jsonDataPacket) => jsonDataPacket.Dispose(); // Unnecessary.

    /// <inheritdoc/>
    public void Deserialize() { }

    /// <inheritdoc/>
    public void SetError(ErrorID errorID, string errorMessage)
    {
        if (Version == Source.Version)
            Source.TrySetResult(new VTSResponse(errorID, errorMessage));
    }

    /// <inheritdoc/>
    public void SetSuccess()
    {
        if (Version == Source.Version)
            Source.TrySetResult(VTSResponse.Successful);
    }

    /// <inheritdoc/>
    public void Invoke() { } // Nothing to invoke nor return.

    /// <inheritdoc/>
    public void Process(ReadOnlyPoolableSegment<byte> jsonDataPacket)
    {
        jsonDataPacket.Dispose();
        VTSResponseHandlerHelpers.ThrowSinglethreadedWorkflowNotSupported(GetType());
    }

    /// <inheritdoc/>
    public void Return() => VTSPool.Return(this);

    /// <inheritdoc/>
    public void Reset() => Source.Reset();
}
