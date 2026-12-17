using VTSPlugin.Pooling;

namespace VTSPlugin;

/// <inheritdoc cref="VTSStackResponseHandler{TState, TData}"/>
public sealed class VTSStackResponseHandler<TData> : IVTSResponseHandler where TData : struct, IDisposable, allows ref struct
{
    public bool AllowDispatching => true; // Deserialization happens on a main thread, unless dispatcher is missing.
    public VTSDataDeserializer<TData>? Deserializer { get; set; }
    public VTSErrorResultEventHandler? OnError { get; set; }
    public VTSSuccessResultEventHandler<TData>? OnSuccess { get; set; }

    // Deserialization:
    private ErrorID ErrorID;
    private string ErrorMessage = string.Empty;
    private ReadOnlyPoolableSegment<byte> JsonDataPacket;

    public void SetPacket(ReadOnlyPoolableSegment<byte> jsonDataPacket) => JsonDataPacket = jsonDataPacket;
    public void Deserialize()
    {
        // Checks for necessary information early, because this is the only method safely covered by a try-catch block.
        if (Deserializer is null)
            throw new ArgumentNullException(nameof(Deserializer));

        SetSuccess(); // No deserialization happen on a main thread.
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
        try
        {
            if (ErrorID == ErrorID.None)
            {
                var deserializer = Deserializer ?? throw new ArgumentNullException(nameof(Deserializer));

                TData data = default;
                bool hasData = deserializer(JsonDataPacket.Memory.Span, ref data);
                OnSuccess?.Invoke(hasData, in data);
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
            VTSPool.Return(this);
        }
    }

    public void Reset()
    {
        Deserializer = default;
        OnSuccess = default;
        OnError = default;
        ErrorID = ErrorID.None;
        ErrorMessage = string.Empty;
        JsonDataPacket.Dispose();
        JsonDataPacket = default;
    }
}
