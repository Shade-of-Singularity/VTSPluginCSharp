using System.Runtime.CompilerServices;
using System.Text.Json;
using VTSPlugin.Pooling;

namespace VTSPlugin;

/// <summary>
/// Analog for <see cref="VTSResponseHandler{TState, TData}"/>, but entire deserialization process happens on a single thread.
/// </summary>
/// <remarks>
/// Used when <see cref="VTSAPI.IsMultithreaded"/> is set to <see langword="false"/>.
/// </remarks>
public sealed class VTSStackResponseHandler<TState, TData> : IVTSResponseHandler
    where TData : struct, IEquatable<TData>, IVTSJsonDeserializable, IDisposable
#if NET9_0_OR_GREATER
    , allows ref struct
#endif
{
    /// <inheritdoc/>
    public bool AllowDispatching => true; // Deserialization happens on a main thread, unless dispatcher is missing.
    public VTSStatefulErrorResultEventHandler<TState>? OnError { get; set; }
    public VTSStatefulSuccessResultEventHandler<TState, TData>? OnSuccess { get; set; }
    public TState? State { get; set; }

    // Deserialization:
    private ErrorID ErrorID;
    private string ErrorMessage = string.Empty;
    private ReadOnlyPoolableSegment<byte> JsonDataPacket;

    /// <inheritdoc/>
    public void SetPacket(ReadOnlyPoolableSegment<byte> jsonDataPacket) => JsonDataPacket = jsonDataPacket;

    /// <inheritdoc/>
    public void Deserialize() => VTSResponseHandlerHelpers.ThrowMultithreadedWorkflowNotSupported(GetType());

    /// <inheritdoc/>
    public void SetError(ErrorID errorID, string errorMessage)
    {
        ErrorID = errorID;
        ErrorMessage = errorMessage;
    }

    /// <inheritdoc/>
    public void SetSuccess() => ErrorID = ErrorID.None;

    /// <inheritdoc/>
    public void Invoke() => VTSResponseHandlerHelpers.ThrowMultithreadedWorkflowNotSupported(GetType());

    /// <inheritdoc/>
    public void Process(ReadOnlyPoolableSegment<byte> jsonDataPacket)
    {
        JsonDataPacket = jsonDataPacket; // Disposed in Reset method.
        var state = State ?? throw new InvalidOperationException($"{nameof(State)} was not provided!");
        if (ErrorID != ErrorID.None)
        {
            OnError?.Invoke(state, ErrorID, ErrorMessage);
            return;
        }

        TData data;
        bool hasData;
        ErrorID errorID = ErrorID.None;
        string errorMessage = string.Empty;
        if (JsonDataPacket.Count >= VTSAPI.MinimumJSONPacketDataLength)
        {
            try
            {
                data = new();
                Utf8JsonReader reader = new(jsonDataPacket.Span, VTSAPI.JsonReaderOptions);
                data.Deserialize(ref reader);
                hasData = true;
            }
            catch (Exception ex)
            {
                VTSAPI.Logger.LogException(ex);
                errorID = ErrorID.DeserializationException;
                errorMessage = ex.Message;
                data = default;
                hasData = false;
            }
        }
        else
        {
            data = default;
            hasData = false;
        }

        if (errorID == ErrorID.None)
        {
            OnSuccess?.Invoke(state, hasData, in data);
        }
        else
        {
            OnError?.Invoke(state, errorID, errorMessage);
        }
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Return() => VTSPool.Return(this);

    /// <inheritdoc/>
    public void Reset()
    {
        OnSuccess = default;
        OnError = default;
        State = default;
        ErrorID = ErrorID.None;
        ErrorMessage = string.Empty;
        JsonDataPacket.Dispose();
        JsonDataPacket = default;
    }
}
