using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using VTSPlugin.Pooling;

namespace VTSPlugin.Requests;

[VTSJsonConstructibleWith(nameof(JsonConstruct))]
public sealed class VTSInjectParameterDataRequest() : VTSRequest<VTSInjectParameterDataRequestData>
{
    /// <inheritdoc/>
    [JsonPropertyName(VTSAPI.JsonPropertyNames.MessageType)]
    public override string? MessageType => "InjectParameterDataRequest";

    /// <seealso cref="VTSJsonConstructibleWithAttribute"/>
    static object JsonConstruct() => Rent();

    /// <summary>
    /// Rents new packet instance from <see cref="VTSPool.Global"/>.
    /// </summary>
    /// <inheritdoc cref="Rent(VTSPool)"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static VTSInjectParameterDataRequest Rent() => Rent(VTSPool.Global);

    /// <summary>
    /// Rents new packet instance from <see cref="VTSPool.Global"/>.
    /// </summary>
    /// <remarks>
    /// Rented members require extra care.
    /// See <see cref="VTSRequestManagerExtensions"/> for implementation examples.
    /// </remarks>
    public static VTSInjectParameterDataRequest Rent(VTSPool pool) => pool.Rent<VTSInjectParameterDataRequest>(static () => new()
    {
        Data = new()
        {
            FaceFound = false,
            Mode = default,
            ParameterValues = [],
        }
    });
}

[VTSJsonConstructibleWith(nameof(JsonConstruct))]
public sealed class VTSInjectParameterDataRequestData() : VTSRequestData
{
    [JsonPropertyName("faceFound")] public required bool FaceFound { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonPropertyName("mode")] public required string? Mode { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    [JsonPropertyName("parameterValues")] public required List<ParameterValue>? ParameterValues { get; set; }

    /// <seealso cref="VTSJsonConstructibleWithAttribute"/>
    static object JsonConstruct() => Rent();

    /// <summary>
    /// Rents new packet instance from <see cref="VTSPool.Global"/>.
    /// </summary>
    /// <inheritdoc cref="Rent(VTSPool)"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static VTSInjectParameterDataRequestData Rent() => Rent(VTSPool.Global);

    /// <summary>
    /// Rents new packet instance from <see cref="VTSPool.Global"/>.
    /// </summary>
    /// <remarks>
    /// Rented members require extra care.
    /// See <see cref="VTSRequestManagerExtensions"/> for implementation examples.
    /// </remarks>
    public static VTSInjectParameterDataRequestData Rent(VTSPool pool) => pool.Rent<VTSInjectParameterDataRequestData>(static () => new()
    {
        FaceFound = default,
        Mode = default,
        ParameterValues = [],
    });

    /// <inheritdoc/>
    public override void Reset()
    {
        base.Reset();
        FaceFound = default;
        Mode = default;
        ParameterValues?.ClearTrim(128);
    }

    public readonly struct ParameterValue
    {
        [JsonPropertyName("id")] public string ID { get; init; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)]
        [JsonPropertyName("value")] public float Value { get; init; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)]
        [JsonPropertyName("weight")] public float Weight { get; init; }

        public override string ToString() => this.ToLoggingString();
    }
}

[VTSJsonConstructibleWith(nameof(JsonConstruct))]
public sealed class VTSInjectParameterDataResponse : VTSResponse<VTSInjectParameterDataResponseData>
{
    /// <seealso cref="VTSJsonConstructibleWithAttribute"/>
    static object JsonConstruct() => Rent();

    /// <summary>
    /// Rents new packet instance from <see cref="VTSPool.Global"/>.
    /// </summary>
    /// <inheritdoc cref="Rent(VTSPool)"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static VTSInjectParameterDataResponse Rent() => Rent(VTSPool.Global);

    /// <summary>
    /// Rents new packet instance from <see cref="VTSPool.Global"/>.
    /// </summary>
    /// <remarks>
    /// Rented members require extra care.
    /// See <see cref="VTSRequestManagerExtensions"/> for implementation examples.
    /// </remarks>
    public static VTSInjectParameterDataResponse Rent(VTSPool pool) => pool.Rent<VTSInjectParameterDataResponse>();
}

[VTSJsonConstructibleWith(nameof(JsonConstruct))]
public sealed class VTSInjectParameterDataResponseData : VTSResponseData
{
    /// <seealso cref="VTSJsonConstructibleWithAttribute"/>
    static object JsonConstruct() => Rent();

    /// <summary>
    /// Rents new packet instance from <see cref="VTSPool.Global"/>.
    /// </summary>
    /// <inheritdoc cref="Rent(VTSPool)"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static VTSInjectParameterDataResponseData Rent() => Rent(VTSPool.Global);

    /// <summary>
    /// Rents new packet instance from <see cref="VTSPool.Global"/>.
    /// </summary>
    /// <remarks>
    /// Rented members require extra care.
    /// See <see cref="VTSRequestManagerExtensions"/> for implementation examples.
    /// </remarks>
    public static VTSInjectParameterDataResponseData Rent(VTSPool pool) => pool.Rent<VTSInjectParameterDataResponseData>();
}