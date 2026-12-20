using System.Runtime.CompilerServices;
using System.Text.Json;
using VTSPlugin.Pooling;

namespace VTSPlugin;

/// <summary>
/// <see langword="delegate"/>-based request result handler.
/// </summary>
/// <typeparam name="TData">Data, deserialized from a received packed.</typeparam>
public sealed class VTSResponseHandler<TData> : IVTSResponseHandler
    where TData : IEquatable<TData>, IVTSJsonDeserializable, IDisposable, new()
{
    /// <inheritdoc/>
    public bool AllowDispatching => true;
    public VTSErrorResultEventHandler? OnError { get; set; }
    public VTSSuccessResultEventHandler<TData>? OnSuccess { get; set; }

    // Deserialization:
    private TData? Data;
    private bool HasData;
    private ErrorID ErrorID;
    private string ErrorMessage = string.Empty;
    private ReadOnlyPoolableSegment<byte> JsonDataPacket;

    /// <inheritdoc/>
    public void SetPacket(ReadOnlyPoolableSegment<byte> jsonDataPacket) => JsonDataPacket = jsonDataPacket;

    /// <inheritdoc/>
    public void Deserialize()
    {
        if (JsonDataPacket.Count < VTSAPI.MinimumJSONPacketDataLength)
            return;

        Data ??= new();
        Utf8JsonReader reader = new(JsonDataPacket.Span, VTSAPI.JsonReaderOptions);
        Data.Deserialize(ref reader);
        HasData = true;
    }

    /// <inheritdoc/>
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

    /// <inheritdoc/>
    public void SetSuccess()
    {
        ErrorID = ErrorID.None;
        ErrorMessage = string.Empty;

        // We can dispose memory early, because there are no plans at storing raw memory segments in TData instances.
        JsonDataPacket.Dispose();
        JsonDataPacket = default;
    }

    /// <inheritdoc/>
    public void Invoke()
    {
        if (ErrorID == ErrorID.None)
        {
            OnSuccess?.Invoke(HasData, in Data!);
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
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Return() => VTSPool.Return(this);

    /// <inheritdoc/>
    public void Reset()
    {
        OnSuccess = null;
        OnError = null;
        Data?.Dispose();
        Data = default;
        HasData = false;
        ErrorID = ErrorID.None;
        ErrorMessage = string.Empty;
        JsonDataPacket.Dispose();
        JsonDataPacket = default;
    }
}
