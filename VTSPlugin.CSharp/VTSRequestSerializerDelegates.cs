namespace VTSPlugin;

/// <summary>
/// Event handler for consuming a request packet, serialized using a <see cref="IVTSRequestSerializer"/>
/// </summary>
public delegate void VTSSerializationSuccessEventHandler<THeader>
    (scoped ref readonly THeader header, ReadOnlySpan<byte> utf8json)
    where THeader : struct, IEquatable<THeader>, IVTSJsonSerializableHeader, IDisposable;

/// <summary>
/// Stateful event handler for consuming a request packet, serialized using a <see cref="IVTSRequestSerializer"/>
/// </summary>
public delegate void VTSStatefulSerializationSuccessEventHandler<TState, THeader>
    (TState state, scoped ref readonly THeader header, ReadOnlySpan<byte> utf8json)
    where THeader : struct, IEquatable<THeader>, IVTSJsonSerializableHeader, IDisposable;

/// <summary>
/// Event handler for handling a failed request serialization from <see cref="IVTSRequestSerializer"/>.
/// </summary>
public delegate void VTSSerializationErrorEventHandler<THeader>
    (scoped ref readonly THeader header, Exception? exception)
    where THeader : struct, IEquatable<THeader>, IVTSJsonSerializableHeader, IDisposable;

/// <summary>
/// Stateful event handler for handling a failed request serialization from <see cref="IVTSRequestSerializer"/>.
/// </summary>
public delegate void VTSStatefulSerializationErrorEventHandler<TState, THeader>
    (TState state, scoped ref readonly THeader header, Exception? exception)
    where THeader : struct, IEquatable<THeader>, IVTSJsonSerializableHeader, IDisposable;
