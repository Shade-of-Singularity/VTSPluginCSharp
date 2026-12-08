using Cysharp.Threading.Tasks;
using System.Threading.Tasks.Sources;
using VTSPlugin.Pooling;

namespace VTSPlugin;

public sealed class VTSUniTaskAutoResetResultHandler : IUniTaskSource<RequestResult>, IVTSResultHandler
{
    public bool AllowDispatching => false; // UniTask doesn't use Dispatcher and relies on SyncronizationContext to dispatch await yields instead.
    public UniTask<RequestResult> Task => new(this, Source.Version);

    private UniTaskCompletionSourceCore<RequestResult> Source;
    private short Version;

    /// <summary>
    /// .ctor is private, because <see cref="Create"/> should always be used instead.
    /// </summary>
    private VTSUniTaskAutoResetResultHandler() { }

    /// <summary>
    /// Retrieves instance of <see cref="VTSUniTaskAutoResetResultHandler"/> from a pool.
    /// </summary>
    /// <remarks>
    /// Provided instance will be automatically returned back to pool after <see cref="Task"/> yields a result.
    /// </remarks>
    public static VTSUniTaskAutoResetResultHandler Create()
    {
        var handler = VTSPool.Rent<VTSUniTaskAutoResetResultHandler>(static () => new());
        handler.Version = handler.Source.Version;
        return handler;
    }

    // TODO: Check if it returns to the pool. Because I don't think it does.
    RequestResult IUniTaskSource<RequestResult>.GetResult(short token) => Source.GetResult(token);
    RequestResult IValueTaskSource<RequestResult>.GetResult(short token)
    {
        try
        {
            return Source.GetResult(token);
        }
        finally
        {
            VTSPool.Return(this);
        }
    }

    void IUniTaskSource.GetResult(short token) => ((IValueTaskSource)this).GetResult(token);
    UniTaskStatus IUniTaskSource<RequestResult>.GetStatus(short token) => Source.GetStatus(token);
    UniTaskStatus IUniTaskSource.GetStatus(short token) => Source.GetStatus(token);
    UniTaskStatus IUniTaskSource.UnsafeGetStatus() => Source.UnsafeGetStatus();
    void IUniTaskSource<RequestResult>.OnCompleted(Action<object> continuation, object state, short token) => Source.OnCompleted(continuation, state, token);
    void IUniTaskSource.OnCompleted(Action<object> continuation, object state, short token) => Source.OnCompleted(continuation, state, token);

    public void SetPacket(ReadOnlyPoolableMemory<byte> jsonDataPacket) => jsonDataPacket.Dispose(); // Packet data isn't needed.
    public void Deserialize() => SetSuccess();
    public void SetError(ErrorID errorID, string errorMessage)
    {
        if (Version == Source.Version)
            Source.TrySetResult(new RequestResult(errorID, errorMessage));
    }

    public void SetSuccess()
    {
        if (Version == Source.Version)
            Source.TrySetResult(RequestResult.Successful);
    }

    public void InvokeAndReturn() { } // Nothing to invoke nor return.
    public void Reset() => Source.Reset(); // Called after task yields a result.
}
