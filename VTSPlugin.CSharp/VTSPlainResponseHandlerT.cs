using VTSPlugin.Pooling;

namespace VTSPlugin;

/// <summary>
/// <see langword="delegate"/>-based result handler with no data type.
/// </summary>
public sealed class VTSPlainResponseHandlerT<TState> : IVTSResponseHandler
{
    public bool AllowDispatching => true;
    public VTSStatefulErrorResultEventHandler<TState>? OnError { get; set; }
    public VTSStatefulSuccessResultEventHandler<TState>? OnSuccess { get; set; }
    public TState? State { get; set; }

    // Deserialization:
    private ErrorID ErrorID;
    private string ErrorMessage = string.Empty;

    public void SetPacket(ReadOnlyPoolableSegment<byte> jsonDataPacket) => jsonDataPacket.Dispose(); // Packet data isn't needed.
    public void Deserialize()
    {
        // Checks for necessary information early, because this is the only method safely covered by a try-catch block.
        if (State is null)
            throw new InvalidOperationException($"{nameof(State)} was not provided!");

        SetSuccess();
    }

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
        catch (Exception ex)
        {
            OnError?.Invoke(state, ErrorID.DeserializationException, ex.Message);
        }
        finally
        {
            VTSPool.Return(this); // Releases all the resources later, so data can reference JsonDataPacket's memory directly.
        }
    }

    public void Reset()
    {
        OnSuccess = default;
        OnError = default;
        State = default;
        ErrorID = ErrorID.None;
        ErrorMessage = string.Empty;
    }
}