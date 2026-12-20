using Cysharp.Threading.Tasks;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Threading.Tasks.Sources;
using VTSPlugin.Pooling;

namespace VTSPlugin;

/// <summary>
/// <see langword="async"/>-based request response handler.
/// </summary>
/// <remarks>
/// Use <see cref="HasData()"/>, <see cref="HasData(out TData)"/>, or <see cref="IsSuccessful"/> to check for the request result.
/// </remarks>
/// Note: Returns the actual handler instead of the result, to optimize <see cref="UniTask{T}"/> struct size.
public sealed class VTSAsyncResponseHandler<TData>
    : IUniTaskSource<VTSAsyncResponseHandler<TData>>, IVTSAsyncResponseHandler<VTSAsyncResponseHandler<TData>>, IDisposable
    where TData : IEquatable<TData>, IVTSJsonDeserializable, IDisposable, new()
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
    UniTask<VTSAsyncResponseHandler<TData>> IVTSAsyncResponseHandler<VTSAsyncResponseHandler<TData>>.Task => new(this, Source.Version);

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
    /// <summary>
    /// <see cref="TData"/>, deserialized from the packet, or <see langword="default"/>.
    /// </summary>
    /// <remarks>
    /// Use <see cref="HasData"/> method variations before referring to this property!
    /// </remarks>
    public TData? Data { get; private set; }

    // Locals:
    private UniTaskCompletionSourceCore<VTSAsyncResponseHandler<TData>> Source;
    private short Version;
    private ReadOnlyPoolableSegment<byte> JsonDataPacket;
    private bool m_HasData;

    /// <summary>
    /// .ctor is private, because <see cref="Create"/> should always be used instead.
    /// </summary>
    private VTSAsyncResponseHandler() { }

    /// <summary>
    /// Whether the request was successful and <see cref="TData"/> was provided.
    /// </summary>
    /// <returns>
    /// <see langword="true"/> if request was successful, and <see cref="TData"/> was successfully deserialized from the packet.
    /// <see langword="false"/> otherwise.
    /// </returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [MemberNotNullWhen(true, nameof(Data))]
    public bool HasData() => m_HasData;

    /// <summary>
    /// Whether the request was successful and <see cref="TData"/> was provided.
    /// </summary>
    /// <remarks>
    /// Immediately provides you with a local <paramref name="data"/> as well, so you can easily reference it in your methods.
    /// </remarks>
    /// <param name="data"><see cref="Data"/>, deserialized from the packet.</param>
    /// <returns>
    /// <see langword="true"/> if request was successful, and <see cref="TData"/> was successfully deserialized from the packet.
    /// <see langword="false"/> otherwise.
    /// </returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [MemberNotNullWhen(true, nameof(Data))]
    public bool HasData(out TData data)
    {
        data = Data!;
        return m_HasData;
    }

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
    /// Retrieves instance of <see cref="VTSAsyncResponseHandler{TData}"/> from a pool.
    /// </summary>
    /// <remarks>
    /// Must be returned to the <see cref="VTSPool"/> directly, or by using <see cref="Return"/> or <see cref="Dispose"/>.
    /// (Note: <see cref="VTSPlugin"/> does it for you, unless you directly modified the code to change this)
    /// </remarks>
    public static VTSAsyncResponseHandler<TData> Create()
    {
        var handler = VTSPool.Rent<VTSAsyncResponseHandler<TData>>(static () => new());
        handler.Version = handler.Source.Version;
        return handler;
    }

    VTSAsyncResponseHandler<TData> IUniTaskSource<VTSAsyncResponseHandler<TData>>.GetResult(short token) => Source.GetResult(token);
    VTSAsyncResponseHandler<TData> IValueTaskSource<VTSAsyncResponseHandler<TData>>.GetResult(short token) => Source.GetResult(token);
    void IUniTaskSource.GetResult(short token) => ((IValueTaskSource)this).GetResult(token);
    UniTaskStatus IUniTaskSource<VTSAsyncResponseHandler<TData>>.GetStatus(short token) => Source.GetStatus(token);
    UniTaskStatus IUniTaskSource.GetStatus(short token) => Source.GetStatus(token);
    UniTaskStatus IUniTaskSource.UnsafeGetStatus() => Source.UnsafeGetStatus();
    void IUniTaskSource<VTSAsyncResponseHandler<TData>>.OnCompleted(Action<object> continuation, object state, short token) => Source.OnCompleted(continuation, state, token);
    void IUniTaskSource.OnCompleted(Action<object> continuation, object state, short token) => Source.OnCompleted(continuation, state, token);

    /// <inheritdoc/>
    void IVTSResponseHandler.SetPacket(ReadOnlyPoolableSegment<byte> jsonDataPacket) => JsonDataPacket = jsonDataPacket;

    /// <inheritdoc/>
    void IVTSResponseHandler.Deserialize()
    {
        if (Version != Source.Version
            || JsonDataPacket.Count < VTSAPI.MinimumJSONPacketDataLength) // Package too small for deserialization.
        {
            Data = default;
            m_HasData = false;
            return;
        }

        TData data = new();
        Utf8JsonReader reader = new(JsonDataPacket.Span, VTSAPI.JsonReaderOptions);
        data.Deserialize(ref reader);
        Data = data;
        m_HasData = true;
    }

    /// <inheritdoc/>
    void IVTSResponseHandler.SetError(ErrorID errorID, string errorMessage)
    {
        if (Version == Source.Version)
        {
            Data = default;
            m_HasData = false;
            ErrorID = errorID;
            ErrorMessage = errorMessage;

            // Deserialization is complete. No need to keep it around anymore.
            JsonDataPacket.Dispose();
            JsonDataPacket = default;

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

            // Deserialization is complete. No need to keep it around anymore.
            JsonDataPacket.Dispose();
            JsonDataPacket = default;

            // Calls after packet disposal just in case packet is observed by other threads.
            Source.TrySetResult(this);
        }
    }

    /// <inheritdoc/>
    void IVTSResponseHandler.Invoke() { } // Nothing to invoke nor return.

    /// <inheritdoc/>
    void IVTSResponseHandler.Process(ReadOnlyPoolableSegment<byte> jsonDataPacket)
    {
        if (Version == Source.Version
            && ErrorID == ErrorID.None // Caller have used SetError.
            && jsonDataPacket.Count >= VTSAPI.MinimumJSONPacketDataLength) // Package too small for deserialization.
        {
            try
            {
                TData data = new();
                Utf8JsonReader reader = new(jsonDataPacket.Span, VTSAPI.JsonReaderOptions);
                data.Deserialize(ref reader);
                Data = data;
                m_HasData = true;
                // Success!
            }
            catch (Exception ex)
            {
                // Failure!
                VTSAPI.Logger.LogException(ex);
                ErrorID = ErrorID.DeserializationException;
                ErrorMessage = ex.Message;
                m_HasData = false;
                Data = default;
            }
            Source.TrySetResult(this);
        }
        else
        {
            m_HasData = false;
            Data = default;
        }
        jsonDataPacket.Dispose();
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
        m_HasData = false;
        Data = default;
        ErrorID = default;
        ErrorMessage = string.Empty;
        JsonDataPacket.Dispose();
        JsonDataPacket = default;
        Source.Reset();
    }
}
