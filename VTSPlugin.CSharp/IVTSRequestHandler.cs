using System.Text.Json;
using VTSPlugin.Pooling;

namespace VTSPlugin;

/// <summary>
/// Interface contract for all possible request handlers for serializing and sending packets.
/// </summary>
public interface IVTSRequestHandler : IVTSPoolable
{
    IVTSSocket? Socket { get; set; }
    IVTSRequestProcessor? Processor { get; set; }
    /// <summary>
    /// Serializes the data into a <paramref name="writer"/>, and immediately releases any unmanaged resources.
    /// </summary>
    /// <remarks>
    /// If this method throws - caller is expected to automatically use <see cref="IVTSResponseHandler.SetError(ErrorID, string)"/>
    ///  on a response handler, associated with a RequestID, provided in a <paramref name="header"/>.
    /// </remarks>
    /// <exception cref="Exception">Literally any serialization exception.</exception>
    /// <param name="header">Information about a header, which has to be written right.</param>
    /// <param name="writer">An empty UTF8 Json writer.</param>
    void SerializeAndReturn(scoped ref readonly VTSMemoryRequestHeader header, Utf8JsonWriter writer);
}

/// <summary>
/// Interface for standardizing struct serialization.
/// </summary>
public interface IVTSJsonSerializable
{
    /// <summary>
    /// Serializes this instance into a <paramref name="writer"/>.
    /// </summary>
    void Serialize(Utf8JsonWriter writer);
}

public sealed class VTSRequestHandler<TData> : IVTSRequestHandler where TData : IVTSJsonSerializable
{
    public IVTSSocket? Socket { get; set; }
    public IVTSRequestProcessor? Processor { get; set; }

    // Serialization:
    TData? Data;
    bool HasData;
    public void SetData<Y>(Y data) where Y : class, TData
    {
        Data = data;
        HasData = data is not null;
    }
    public void SetData(bool hasData, TData data)
    {
        Data = data;
        HasData = hasData && data is not null;
    }

    public void SerializeAndReturn(scoped ref readonly VTSMemoryRequestHeader header, Utf8JsonWriter writer)
    {
        header.Begin(writer);
        if (HasData)
            Data!.Serialize(writer);
        header.End(writer);
    }

    public void Reset()
    {
        Socket = null;
        Processor = null;
        Data = default;
        HasData = default;
    }
}

public sealed class VTSRequestHandler : IVTSRequestHandler
{
    public IVTSSocket? Socket { get; set; }
    public IVTSRequestProcessor? Processor { get; set; }
    public void SerializeAndReturn(scoped ref readonly VTSMemoryRequestHeader header, Utf8JsonWriter writer)
    {
        header.Begin(writer);
        header.End(writer);
    }

    public void Reset()
    {
        Socket = null;
        Processor = null;
    }
}