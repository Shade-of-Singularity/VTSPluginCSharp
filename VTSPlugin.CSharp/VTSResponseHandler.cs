using System.Text.Json;
using VTSPlugin.Pooling;

namespace VTSPlugin;

public sealed class VTSModernHandler<TData> : IVTSResponseHandler where TData : struct, IEquatable<TData>, IVTSJsonDeserializable, IDisposable
{
    public bool AllowDispatching => true;
    public VTSErrorResultEventHandler? OnError { get; set; }
    public VTSSuccessResultEventHandler<TData>? OnSuccess { get; set; }

    private TData Data;
    private bool HasData;
    private ErrorID ErrorID;
    private string ErrorMessage = string.Empty;
    private ReadOnlyPoolableSegment<byte> JsonDataPacket;

    public void SetPacket(ReadOnlyPoolableSegment<byte> jsonDataPacket) => JsonDataPacket = jsonDataPacket;
    public void Deserialize()
    {
        var memory = JsonDataPacket.Memory;
        if (memory.Length < VTSAPI.MinimumJSONPacketDataLength)
            return;

        Utf8JsonReader reader = new(memory.Span, VTSAPI.JsonReaderOptions);
        Data.Deserialize(ref reader);
        HasData = true;
    }

    // Note: Set by caller on exception.
    public void SetError(ErrorID errorID, string errorMessage)
    {
        ErrorID = errorID;
        ErrorMessage = errorMessage;
        JsonDataPacket.Dispose(); // Release ASAP so it can be reused.
        JsonDataPacket = default;
    }

    // Note: Set by caller on no exception.
    public void SetSuccess()
    {
        ErrorID = ErrorID.None;
        JsonDataPacket.Dispose(); // Release ASAP so it can be reused.
        JsonDataPacket = default;
    }

    public void InvokeAndReturn()
    {
        var data = Data;

        try
        {
            if (ErrorID == ErrorID.None)
            {
                OnSuccess?.Invoke(HasData, ref data);
            }
            else
            {
                OnError?.Invoke(ErrorID, ErrorMessage);
            }
        }
        catch (Exception ex)
        {
            VTSAPI.Logger.LogException(ex);
        }
        finally
        {
            data.Dispose();
            if (VTSAPI.PerformancePreset == VTSPerformancePreset.Memory)
                VTSPool.Return(this);
        }
    }

    /// <summary>
    /// Should reset all fields, even non-reference ones, per convention.
    /// </summary>
    public void Reset()
    {
        Data = default;
        HasData = false;
        ErrorID = ErrorID.None;
        ErrorMessage = string.Empty;
        JsonDataPacket.Dispose();
        JsonDataPacket = default;
    }
}

/// <summary>
/// <see langword="delegate"/>-based result handler.
/// </summary>
/// <typeparam name="TData">Data, deserialized from a received packed.</typeparam>
public sealed class VTSResponseHandler<TData> : IVTSResponseHandler where TData : struct, IDisposable
{
    public bool AllowDispatching => true;
    public VTSDataDeserializer<TData>? Deserializer { get; set; }
    public VTSErrorResultEventHandler? OnError { get; set; }
    public VTSSuccessResultEventHandler<TData>? OnSuccess { get; set; }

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
        var data = Data;

        try
        {
            if (ErrorID == ErrorID.None)
            {
                OnSuccess?.Invoke(HasData, in data);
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
        ErrorID = ErrorID.None;
        ErrorMessage = string.Empty;
        JsonDataPacket.Dispose();
        JsonDataPacket = default;
    }
}
