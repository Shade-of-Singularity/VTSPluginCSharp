using Cysharp.Threading.Tasks;
using System.Buffers;
using VTSPlugin.Pooling;

namespace VTSPlugin;

/// <summary>
/// Interface contract for all possible request response handlers.
/// </summary>
/// TODO: Review in all handlers, how and where try-catch blocks are used.
///  For example, in <see cref="VTSStackResponseHandler{TState, TData}"/>, Deserialization and result handling should be in different try-catch blocks,
///  such as we can report <see cref="ErrorID.DeserializationException"/> to the error output, instead of not firing neither events.
public interface IVTSResponseHandler : IVTSPoolable
{
    /// <summary>
    /// Whether <see cref="InvokeAndReturn"/> can be dispatched with <see cref="IVTSDispatcher"/>.
    /// </summary>
    /// <remarks>
    /// When set to <see langword="false"/>, or when caller is missing <see cref="IVTSDispatcher"/> -
    ///  <see cref="InvokeAndReturn"/> will run right after <see cref="Deserialize"/> on the same thread.
    /// </remarks>
    bool AllowDispatching { get; }
    /// <summary>
    /// Provides handler with information about a specific packet, and describes its location in memory.
    /// </summary>
    /// <param name="jsonDataPacket">UTF8-encoded JSON Data packet from the request. It has to be disposed as soon as possible.</param>
    void SetPacket(ReadOnlyPoolableSegment<byte> jsonDataPacket);
    /// <summary>
    /// Deserializes packet data, previously provided with <see cref="SetPacket(IMemoryOwner{byte}, ReadOnlyMemory{byte})"/>.
    /// </summary>
    /// <exception cref="Exception">If deserialization throws an exception (please report them to us if it comes from <see cref="VTSPlugin"/>)</exception>
    void Deserialize();
    /// <summary>
    /// Sets result to an error.
    /// </summary>
    /// <remarks>
    /// <paramref name="errorID"/> has to be non-<see cref="ErrorID.None"/>.
    /// Otherwise, <see langword="delegate"/>-based result handlers will treat it as a successful result instead.
    /// <para>
    /// <paramref name="errorMessage"/> is a string, so the message can be safely used in <see cref="UniTask"/>-based result handlers.
    /// Previously, hybrid between <see cref="ReadOnlyMemory{T}"/> and <see langword="string"/> were used,
    /// but it could point to an invalid memory location after packet disposal.
    /// </para>
    /// </remarks>
    void SetError(ErrorID errorID, string errorMessage);
    /// <summary>
    /// Sets result to a default result.
    /// </summary>
    void SetSuccess();
    /// <summary>
    /// Fires success/error callbacks based on inputs.
    /// </summary>
    /// <remarks>
    /// Returns instance to <see cref="VTSHandlers{T}"/> immediately after a call.
    /// </remarks>
    void InvokeAndReturn();
    /// <summary>
    /// Processes entire data packet in one go, without storing anything in temporary fields.
    /// </summary>
    /// <remarks>
    /// Called only when <see cref="VTSAPI.IsMultithreaded"/> is <see langword="false"/>
    /// </remarks>
    void ProcessAndReturn(ReadOnlyPoolableSegment<byte> jsonDataPacket);
}
