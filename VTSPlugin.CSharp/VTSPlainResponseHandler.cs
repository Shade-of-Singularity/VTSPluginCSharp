using VTSPlugin.Pooling;

namespace VTSPlugin;

/// <summary>
/// <see langword="delegate"/>-based result handler with no data type.
/// </summary>
public sealed class VTSPlainResponseHandler : IVTSResponseHandler
{
    /// <inheritdoc/>
    public bool AllowDispatching => true;
    public VTSErrorResultEventHandler? OnError { get; set; }
    public VTSSuccessResultEventHandler? OnSuccess { get; set; }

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
        if (ErrorID == ErrorID.None)
        {
            OnSuccess?.Invoke();
        }
        else
        {
            OnError?.Invoke(ErrorID, ErrorMessage);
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
        ErrorID = ErrorID.None;
        ErrorMessage = string.Empty;
    }
}
