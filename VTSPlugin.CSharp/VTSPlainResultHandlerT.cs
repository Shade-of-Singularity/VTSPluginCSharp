using VTSPlugin.Pooling;

namespace VTSPlugin;

/// <summary>
/// <see langword="delegate"/>-based result handler with no data type.
/// </summary>
public sealed class VTSPlainResultHandlerT<TState> : IVTSResultHandler
{
    public bool AllowDispatching => true;
    public VTSStatefulErrorResultEventHandler<TState>? OnError { get; set; }
    public VTSStatefulSuccessResultEventHandler<TState>? OnSuccess { get; set; }
    public TState? State { get; set; }

    // Deserialization:
    private ErrorID ErrorID;
    private string ErrorMessage = string.Empty;

    public void SetPacket(ReadOnlyPoolableMemory<byte> jsonDataPacket) => jsonDataPacket.Dispose(); // Packet data isn't needed.
    public void Deserialize() => SetSuccess();
    public void SetError(ErrorID errorID, string errorMessage)
    {
        ErrorID = errorID;
        ErrorMessage = errorMessage;
    }

    public void SetSuccess()
    {
        ErrorID = ErrorID.None;
        ErrorMessage = string.Empty;
    }

    public void InvokeAndReturn()
    {
        var state = State ?? throw new InvalidOperationException($"{nameof(State)} was not provided!");

        try
        {
            if (ErrorID == ErrorID.None)
            {
                OnSuccess?.Invoke(state);
            }
            else
            {
                OnError?.Invoke(state, ErrorID, ErrorMessage);
            }
        }
        finally
        {
            VTSPool.Return(this); // Releases all the resources later, so data can reference JsonDataPacket's memory directly.
        }
    }

    public void Reset()
    {
        OnSuccess = null;
        OnError = null;
        State = default;
        ErrorID = ErrorID.None;
        ErrorMessage = string.Empty;
    }
}