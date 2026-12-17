using VTSPlugin.Pooling;

namespace VTSPlugin;

/// <summary>
/// Result handler without a deserializer, for stack-only data processing.
/// Works by provicing you with <see cref="ReadOnlySpan{T}"/> with UTF8-encoded data, instead of an actual packet.
/// </summary>
/// <remarks>
/// Because of stack-only nature of the handler, data field cannot be pre-processed in a background.
/// Additionally, calls are dispatched to a main thread, unless <see cref="IVTSDispatcher"/> is missing.
/// This means that in environments like WPF, Unity or Godot, you will be stealing CPU time from the UI thread.
/// But in single-threaded environments, such as embeeded systems, or Unity WebGL, this might yield better performance.
/// Feel free to experiment with different result handlers, since current API allows to do it with decent ease.
/// (Tips: check using the most frequent calls you have, like parameter value updates which you need to send at least once a second, etc.)
/// </remarks>
public sealed class VTSStackResponseHandler<TState, TData> : IVTSResponseHandler where TData : struct, IDisposable, allows ref struct
{
    public bool AllowDispatching => true; // Deserialization happens on a main thread, unless dispatcher is missing.
    public VTSDataDeserializer<TData>? Deserializer { get; set; }
    public VTSStatefulErrorResultEventHandler<TState>? OnError { get; set; }
    public VTSStatefulSuccessResultEventHandler<TState, TData>? OnSuccess { get; set; }
    public TState? State { get; set; }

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

        if (State is null)
            throw new InvalidOperationException($"{nameof(State)} was not provided!");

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
        var state = State ?? throw new InvalidOperationException($"{nameof(State)} was not provided!");

        try
        {
            if (ErrorID == ErrorID.None)
            {
                var deserializer = Deserializer ?? throw new ArgumentNullException(nameof(Deserializer));

                TData data = default;
                bool hasData = deserializer(JsonDataPacket.Memory.Span, ref data);
                OnSuccess?.Invoke(state, hasData, in data);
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
