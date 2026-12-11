//using System.Runtime.CompilerServices;
//using System.Text.Json;
//using System.Text.Json.Serialization;
//using VTSPlugin.Pooling;

//namespace VTSPlugin.Requests;

//// TODO: Rewrite to support requesting properly. It uses wrong data types right now, and shouldn't support being read.
//public struct VTSStructInjectParameterDataRequest : IVTSPreservable<VTSInjectParameterDataRequest>, IVTSJsonSerializable, IDisposable
//{
//    [JsonPropertyName(VTSAPI.JsonPropertyNames.FaceFound)] public readonly bool FaceFound { get; init; }
//    [JsonPropertyName(VTSAPI.JsonPropertyNames.Mode)] public readonly string? Mode { get; init; }
//    [JsonPropertyName(VTSAPI.JsonPropertyNames.ParameterValues)] public readonly ReadOnlySpan<VTSInjectParameterDataRequest.ParameterValue> ParameterValues => m_ParameterValues.Span;
//    PoolableBuffer<VTSInjectParameterDataRequest.ParameterValue> m_ParameterValues;

//    public VTSStructInjectParameterDataRequest(ReadOnlySpan<byte> utf8json)
//    {
//        if (utf8json.IsEmpty) return;

//        var values = PoolableBuffer.Rent<VTSInjectParameterDataRequest.ParameterValue>(true, 16);
//        Utf8JsonReader reader = new(utf8json);
//        while (reader.Read())
//        {
//            if (reader.TokenType != JsonTokenType.PropertyName)
//                continue;

//            if (reader.ValueTextEquals(VTSAPI.JsonPropertyNames.FaceFoundBytes.Span))
//            {
//                reader.Read();
//                FaceFound = reader.GetBoolean();
//            }
//            else if (reader.ValueTextEquals(VTSAPI.JsonPropertyNames.ModeBytes.Span))
//            {
//                reader.Read();
//                Mode = reader.GetString();
//            }
//            else if (reader.ValueTextEquals(VTSAPI.JsonPropertyNames.ParameterValuesBytes.Span))
//            {
//                reader.Read();

//            }
//        }

//        m_ParameterValues = values;
//    }

//    /// <inheritdoc/>
//    [MethodImpl(MethodImplOptions.AggressiveInlining)]
//    public VTSAuthenticationTokenRequest Rent() => CopyTo(VTSPool.Rent<VTSAuthenticationTokenRequest>());

//    /// <inheritdoc/>
//    [MethodImpl(MethodImplOptions.AggressiveInlining)]
//    public VTSAuthenticationTokenRequest Preserve() => CopyTo(new());

//    /// <inheritdoc/>
//    [MethodImpl(MethodImplOptions.AggressiveInlining)]
//    public VTSAuthenticationTokenRequest CopyTo(VTSAuthenticationTokenRequest value)
//    {
//        value.PluginName = PluginName;
//        value.PluginDeveloper = PluginDeveloper;
//        value.PluginIcon = PluginIcon;
//        return value;
//    }

//    /// <inheritdoc/>
//    public void Dispose() => m_ParameterValues.Dispose();

//    public void Serialize(Utf8JsonWriter writer)
//    {
//        throw new NotImplementedException();
//    }
//}

//[VTSJsonConstructibleWith(nameof(JsonConstruct))]
//public sealed class VTSInjectParameterDataRequest() : VTSPacketData
//{
//    [JsonPropertyName("faceFound")] public bool FaceFound { get; set; }

//    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
//    [JsonPropertyName("mode")] public string? Mode { get; set; }

//    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
//    [JsonPropertyName("parameterValues")] public List<ParameterValue>? ParameterValues { get; set; }

//    /// <inheritdoc/>
//    public override void Reset()
//    {
//        FaceFound = default;
//        Mode = default;
//        ParameterValues?.ClearTrim(512);
//    }

//    /// <seealso cref="VTSJsonConstructibleWithAttribute"/>
//    static object JsonConstruct() => VTSPool.Rent<VTSInjectParameterDataRequest>();

//    public struct ParameterValue
//    {
//        [JsonPropertyName("id")] public string ID { get; set; }
//        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)]
//        [JsonPropertyName("value")] public float Value { get; set; }
//        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)]
//        [JsonPropertyName("weight")] public float Weight { get; set; }

//        public override readonly string ToString() => this.ToLoggingString();
//    }
//}