using VTSPlugin.Pooling;

namespace VTSPlugin;

/// <summary>
/// <see langword="delegate"/>-based result handler with no data type.
/// </summary>
public sealed class VTSPlainResponseHandlerT<TState> : IVTSResponseHandler
{
    /// <inheritdoc/>
    public bool AllowDispatching => true;
    public VTSStatefulErrorResultEventHandler<TState>? OnError { get; set; }
    public VTSStatefulSuccessResultEventHandler<TState>? OnSuccess { get; set; }
    public TState? State { get; set; }

    // Deserialization:
    private ErrorID ErrorID;
    private string ErrorMessage = string.Empty;

    /// <inheritdoc/>
    public void SetPacket(ReadOnlyPoolableSegment<byte> jsonDataPacket) => jsonDataPacket.Dispose(); // Unnecessary.

    /// <inheritdoc/>
    public void Deserialize() { }

    /// <inheritdoc/>
    public void SetError(ErrorID errorID, string errorMessage)
    {
        ErrorID = errorID;
        ErrorMessage = errorMessage;
    }

    /// <inheritdoc/>
    public void SetSuccess()
    {
        ErrorID = ErrorID.None;
        ErrorMessage = string.Empty;
    }

    /// <inheritdoc/>
    public void Invoke()
    {
        var state = State ?? throw new InvalidOperationException($"{nameof(State)} was not provided!");
        if (ErrorID == ErrorID.None)
        {
            OnSuccess?.Invoke(state);
        }
        else
        {
            OnError?.Invoke(state, ErrorID, ErrorMessage);
        }
    }

    /// <inheritdoc/>
    public void Process(ReadOnlyPoolableSegment<byte> jsonDataPacket)
    {
        jsonDataPacket.Dispose();
        VTSResponseHandlerHelpers.ThrowSinglethreadedWorkflowNotSupported(GetType());
    }

    /// <inheritdoc/>
    public void Return() => VTSPool.Return(this);

    /// <inheritdoc/>
    public void Reset()
    {
        OnSuccess = null;
        OnError = null;
        State = default;
        ErrorID = ErrorID.None;
        ErrorMessage = string.Empty;
    }
}