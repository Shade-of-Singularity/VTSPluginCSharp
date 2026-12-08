using Cysharp.Threading.Tasks;
using System.Threading.Tasks.Sources;
using VTSPlugin.Pooling;

namespace VTSPlugin;

public sealed class VTSUniTaskAutoResetResultHandler<TData> : IUniTaskSource<RequestResult<TData>>, IVTSResultHandler where TData : IDisposable
{
    public bool AllowDispatching => false; // UniTask doesn't use Dispatcher and relies on SyncronizationContext to dispatch await yields instead.
    public UniTask<RequestResult<TData>> Task => new(this, Source.Version);
    public VTSDataDeserializer<TData>? Deserializer { get; set; }

    private UniTaskCompletionSourceCore<RequestResult<TData>> Source;
    private short Version;

    // Deserialization:
    private ReadOnlyPoolableMemory<byte> JsonDataPacket;

    /// <summary>
    /// .ctor is private, because <see cref="Create"/> should always be used instead.
    /// </summary>
    private VTSUniTaskAutoResetResultHandler() { }

    /// <summary>
    /// Retrieves instance of <see cref="VTSUniTaskAutoResetResultHandler{TData}"/> from a pool.
    /// </summary>
    /// <remarks>
    /// Provided instance will be automatically returned back to pool after <see cref="Task"/> yields a result.
    /// </remarks>
    public static VTSUniTaskAutoResetResultHandler<TData> Create()
    {
        var handler = VTSPool.Rent<VTSUniTaskAutoResetResultHandler<TData>>(static () => new());
        handler.Version = handler.Source.Version;
        return handler;
    }

    // TODO: Check if it returns to the pool. Because I don't think it does.
    RequestResult<TData> IUniTaskSource<RequestResult<TData>>.GetResult(short token) => Source.GetResult(token);
    RequestResult<TData> IValueTaskSource<RequestResult<TData>>.GetResult(short token)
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
    UniTaskStatus IUniTaskSource<RequestResult<TData>>.GetStatus(short token) => Source.GetStatus(token);
    UniTaskStatus IUniTaskSource.GetStatus(short token) => Source.GetStatus(token);
    UniTaskStatus IUniTaskSource.UnsafeGetStatus() => Source.UnsafeGetStatus();
    void IUniTaskSource<RequestResult<TData>>.OnCompleted(Action<object> continuation, object state, short token) => Source.OnCompleted(continuation, state, token);
    void IUniTaskSource.OnCompleted(Action<object> continuation, object state, short token) => Source.OnCompleted(continuation, state, token);

    public void SetPacket(ReadOnlyPoolableMemory<byte> jsonDataPacket) => JsonDataPacket = jsonDataPacket;
    public void Deserialize()
    {
        if (Version != Source.Version)
            return;

        if (Deserializer is null)
            throw new ArgumentNullException(nameof(Deserializer));

        if (JsonDataPacket.IsEmpty)
        {
            SetSuccess();
            return;
        }

        // Errors here have to be handled by the caller (usually IVTSPacketProcessor).
        // This is because IVTSProcessor will also have a logger attached to it.
        TData? result = default;
        bool hasData = Deserializer(JsonDataPacket.Memory.Span, ref result);
        SetSuccess(hasData, in result);
    }

    public void SetError(ErrorID errorID, string errorMessage)
    {
        if (Version == Source.Version)
        {
            Source.TrySetResult(new RequestResult<TData>(errorID, errorMessage));

            // We can dispose memory early, because there are no plans at storing raw memory segments in TData instances.
            JsonDataPacket.Dispose();
            JsonDataPacket = default;
        }
    }

    public void SetSuccess()
    {
        if (Version == Source.Version)
        {
            Source.TrySetResult(RequestResult<TData>.Successful);

            // We can dispose memory early, because there are no plans at storing raw memory segments in TData instances.
            JsonDataPacket.Dispose();
            JsonDataPacket = default;
        }
    }

    public void SetSuccess(bool hasData, ref readonly TData? data)
    {
        if (Version == Source.Version)
        {
            Source.TrySetResult(new RequestResult<TData>(hasData, data));

            // We can dispose memory early, because there are no plans at storing raw memory segments in TData instances.
            JsonDataPacket.Dispose();
            JsonDataPacket = default;
        }
    }

    public void InvokeAndReturn() { } // Nothing to invoke nor return.
    public void Reset() => Source.Reset(); // Called after task yields a result.
}
