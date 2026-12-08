using VTSPlugin.Pooling;

namespace VTSPlugin;

/// <inheritdoc cref="VTSStackResultHandler{TState, TData}"/>
public sealed class VTSStackResultHandler<TData> : IVTSResultHandler where TData : struct, IDisposable
{
    public bool AllowDispatching => true; // Deserialization happens on a main thread, unless dispatcher is missing.
    public VTSDataDeserializer<TData>? Deserializer { get; set; }
    public VTSErrorResultEventHandler? OnError { get; set; }
    public VTSSuccessResultEventHandler<TData>? OnSuccess { get; set; }

    // Deserialization:
    private ErrorID ErrorID;
    private string ErrorMessage = string.Empty;
    private ReadOnlyPoolableMemory<byte> JsonDataPacket;

    public void SetPacket(ReadOnlyPoolableMemory<byte> jsonDataPacket) => JsonDataPacket = jsonDataPacket;
    public void Deserialize() => SetSuccess(); // No deserialization happen on a main thread.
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
        if (Deserializer is null)
            throw new ArgumentNullException(nameof(Deserializer));

        try
        {
            if (ErrorID == ErrorID.None)
            {
                TData data = default;
                bool hasData = Deserializer(JsonDataPacket.Memory.Span, ref data);
                OnSuccess?.Invoke(hasData, in data);
            }
            else
            {
                OnError?.Invoke(ErrorID, ErrorMessage);
            }
        }
        finally
        {
            VTSPool.Return(this);
        }
    }

    public void Reset()
    {
        ErrorID = ErrorID.None;
        ErrorMessage = string.Empty;
        JsonDataPacket.Dispose();
        JsonDataPacket = default;
    }
}
