using VTSPlugin.Pooling;

namespace VTSPlugin;

/// <summary>
/// <see langword="delegate"/>-based result handler with no data type.
/// </summary>
public sealed class VTSPlainResponseHandler : IVTSResponseHandler
{
    public bool AllowDispatching => true;
    public VTSErrorResultEventHandler? OnError { get; set; }
    public VTSSuccessResultEventHandler? OnSuccess { get; set; }

    // Deserialization:
    private ErrorID ErrorID;
    private string ErrorMessage = string.Empty;

    public void SetPacket(ReadOnlyPoolableSegment<byte> jsonDataPacket) => jsonDataPacket.Dispose(); // Packet data isn't needed.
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
        try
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
        catch (Exception ex)
        {
            OnError?.Invoke(ErrorID.DeserializationException, ex.Message);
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
        ErrorID = ErrorID.None;
        ErrorMessage = string.Empty;
    }
}
