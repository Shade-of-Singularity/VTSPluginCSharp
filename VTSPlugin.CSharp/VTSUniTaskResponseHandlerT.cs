using Cysharp.Threading.Tasks;
using System.Text.Json;
using System.Threading.Tasks.Sources;
using VTSPlugin.Pooling;

namespace VTSPlugin;

public sealed class VTSUniTaskResponseHandler<TData> : IUniTaskSource<VTSResponse<TData>>, IVTSResponseHandler
    where TData : IEquatable<TData>, IVTSJsonDeserializable, IDisposable, new()
{
    /// <inheritdoc/>
    public bool AllowDispatching => false; // UniTask doesn't use Dispatcher and relies on SynchronizationContext to dispatch await yields instead.
    /// <summary>
    /// <see cref="UniTask"/> for awaiting a response to a request.
    /// </summary>
    public UniTask<VTSResponse<TData>> Task => new(this, Source.Version);

    private UniTaskCompletionSourceCore<VTSResponse<TData>> Source;
    private short Version;

    // Deserialization:
    private ReadOnlyPoolableSegment<byte> JsonDataPacket;

    /// <summary>
    /// .ctor is private, because <see cref="Create"/> should always be used instead.
    /// </summary>
    private VTSUniTaskResponseHandler() { }

    /// <summary>
    /// Retrieves instance of <see cref="VTSUniTaskResponseHandler{TData}"/> from a pool.
    /// </summary>
    /// <remarks>
    /// Must be returned to the <see cref="VTSPool"/> directly, or by using <see cref="Return"/>.
    /// (Note: <see cref="VTSPlugin"/> does it for you, unless you directly modified the code to change this)
    /// </remarks>
    public static VTSUniTaskResponseHandler<TData> Create()
    {
        var handler = VTSPool.Rent<VTSUniTaskResponseHandler<TData>>(static () => new());
        handler.Version = handler.Source.Version;
        return handler;
    }

    VTSResponse<TData> IUniTaskSource<VTSResponse<TData>>.GetResult(short token) => Source.GetResult(token);
    VTSResponse<TData> IValueTaskSource<VTSResponse<TData>>.GetResult(short token) => Source.GetResult(token);
    void IUniTaskSource.GetResult(short token) => ((IValueTaskSource)this).GetResult(token);
    UniTaskStatus IUniTaskSource<VTSResponse<TData>>.GetStatus(short token) => Source.GetStatus(token);
    UniTaskStatus IUniTaskSource.GetStatus(short token) => Source.GetStatus(token);
    UniTaskStatus IUniTaskSource.UnsafeGetStatus() => Source.UnsafeGetStatus();
    void IUniTaskSource<VTSResponse<TData>>.OnCompleted(Action<object> continuation, object state, short token) => Source.OnCompleted(continuation, state, token);
    void IUniTaskSource.OnCompleted(Action<object> continuation, object state, short token) => Source.OnCompleted(continuation, state, token);

    /// <inheritdoc/>
    public void SetPacket(ReadOnlyPoolableSegment<byte> jsonDataPacket) => JsonDataPacket = jsonDataPacket;

    /// <inheritdoc/>
    public void Deserialize()
    {
        if (Version != Source.Version)
            return;

        if (JsonDataPacket.Count < VTSAPI.MinimumJSONPacketDataLength)
            return;

        TData? data = new();
        Utf8JsonReader reader = new(JsonDataPacket.Span, VTSAPI.JsonReaderOptions);
        data.Deserialize(ref reader);
        Source.TrySetResult(new VTSResponse<TData>(hasData: true, data));
    }

    /// <inheritdoc/>
    public void SetError(ErrorID errorID, string errorMessage)
    {
        if (Version == Source.Version)
        {
            Source.TrySetResult(new VTSResponse<TData>(errorID, errorMessage));

            // We can dispose memory early, because there are no plans at storing raw memory segments in TData instances.
            JsonDataPacket.Dispose();
            JsonDataPacket = default;
        }
    }

    /// <inheritdoc/>
    public void SetSuccess()
    {
        if (Version == Source.Version)
        {
            JsonDataPacket.Dispose();
            JsonDataPacket = default;
        }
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
    public void Reset() => Source.Reset(); // Called after task yields a result.
}
