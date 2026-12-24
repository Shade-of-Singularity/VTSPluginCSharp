namespace VTSPlugin;

/// <summary>
/// Deserializes a data field from <paramref name="utf8Json"/> into an actual <typeparamref name="TData"/> type.
/// </summary>
/// <remarks>
/// When <typeparamref name="TData"/> is stack-only, it will usually be consumed immediately after deserialization
///  due to stack-only nature of the data itself.
/// </remarks>
/// <typeparam name="TData">Data type to deserialize to.</typeparam>
/// <param name="utf8Json">Data field from a packet header, assumed to be in UTF8 format, unless somebody hijacks the connection.</param>
/// <param name="result">Result of deserialization.</param>
/// <returns>Whether <typeparamref name="TData"/> was provided in <paramref name="utf8Json"/> or not.</returns>
public delegate bool VTSDataDeserializer<TData>(ReadOnlySpan<byte> utf8Json, scoped ref TData? result)
#if NET9_0_OR_GREATER
    where TData : allows ref struct
#endif
    ;
public delegate void VTSStatefulErrorResultEventHandler<TState>(TState state, ErrorID errorID, string message);
public delegate void VTSStatefulSuccessResultEventHandler<TState, TData>(TState state, bool hasData, scoped ref readonly TData data)
#if NET9_0_OR_GREATER
    where TData : allows ref struct
#endif
    ;
public delegate void VTSStatefulSuccessResultEventHandler<TState>(TState state);
public delegate void VTSErrorResultEventHandler(ErrorID errorID, string message);
public delegate void VTSSuccessResultEventHandler<TData>(bool hasData, scoped ref readonly TData data)
#if NET9_0_OR_GREATER
    where TData : allows ref struct
#endif
    ;
public delegate void VTSSuccessResultEventHandler();