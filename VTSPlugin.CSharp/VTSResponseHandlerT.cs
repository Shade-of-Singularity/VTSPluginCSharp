using VTSPlugin.Pooling;

namespace VTSPlugin;

/// <summary>
/// Stateful <see langword="delegate"/>-based result handler.
/// </summary>
/// <typeparam name="TState">State to provide to delegates.</typeparam>
/// <typeparam name="TData">Data, deserialized from a received packed.</typeparam>
public sealed class VTSResponseHandler<TState, TData> : IVTSResponseHandler where TData : struct, IDisposable
{
    public bool AllowDispatching => true;
    public VTSDataDeserializer<TData>? Deserializer { get; set; }
    public VTSStatefulErrorResultEventHandler<TState>? OnError { get; set; }
    public VTSStatefulSuccessResultEventHandler<TState, TData>? OnSuccess { get; set; }
    public TState? State { get; set; }

    // Deserialization:
    private TData Data;
    private bool HasData;
    private ErrorID ErrorID;
    private string ErrorMessage = string.Empty;
    private ReadOnlyPoolableSegment<byte> JsonDataPacket;

    public void SetPacket(ReadOnlyPoolableSegment<byte> jsonDataPacket) => JsonDataPacket = jsonDataPacket;
    public void Deserialize()
    {
        // Checks for necessary information early, because this is the only method safely covered by a try-catch block.
        if (Deserializer is null)
            throw new ArgumentNullException(nameof(Deserializer));

        if (State is null)
            throw new InvalidOperationException($"{nameof(State)} was not provided!");

        if (JsonDataPacket.IsEmpty)
        {
            SetSuccess();
            return;
        }

        // Errors here have to be handled by the caller (usually IVTSPacketProcessor).
        // This is because IVTSProcessor will also have a logger attached to it.
        TData result = default;
        bool hasData = Deserializer(JsonDataPacket.Memory.Span, ref result);
        SetSuccess(hasData, in result);
    }

    public void SetError(ErrorID errorID, string errorMessage)
    {
        Data = default;
        HasData = false;
        ErrorID = errorID;
        ErrorMessage = errorMessage;

        // We can dispose memory early, because there are no plans at storing raw memory segments in TData instances.
        JsonDataPacket.Dispose();
        JsonDataPacket = default;
    }

    public void SetSuccess()
    {
        Data = default;
        HasData = false;
        ErrorID = ErrorID.None;
        ErrorMessage = string.Empty;

        // We can dispose memory early, because there are no plans at storing raw memory segments in TData instances.
        JsonDataPacket.Dispose();
        JsonDataPacket = default;
    }

    public void SetSuccess(bool hasData, ref readonly TData data)
    {
        Data = data;
        HasData = hasData;
        ErrorID = ErrorID.None;
        ErrorMessage = string.Empty;

        // We can dispose memory early, because there are no plans at storing raw memory segments in TData instances.
        JsonDataPacket.Dispose();
        JsonDataPacket = default;
    }

    public void InvokeAndReturn()
    {
        var state = State ?? throw new InvalidOperationException($"{nameof(State)} was not provided!");
        var data = Data;

        // TODO: Review exception handling architecture.
        try
        {
            if (ErrorID == ErrorID.None)
            {
                OnSuccess?.Invoke(state, HasData, in data);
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
            data.Dispose();
            VTSPool.Return(this); // Releases all the resources later, so data can reference JsonDataPacket's memory directly.
        }
    }

    public void Reset()
    {
        Deserializer = null;
        OnSuccess = null;
        OnError = null;
        Data = default;
        HasData = default;
        State = default;
        ErrorID = ErrorID.None;
        ErrorMessage = string.Empty;
        JsonDataPacket.Dispose();
        JsonDataPacket = default;
    }
}
