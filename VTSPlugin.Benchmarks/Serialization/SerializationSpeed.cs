using BenchmarkDotNet.Attributes;
using System.Text.Json;

namespace VTSPlugin.Benchmarks.Serialization;

[ShortRunJob]
[MemoryDiagnoser]
public class SerializationSpeed
{
    static readonly PoolableArrayBufferWriter<byte> Buffer = new();
    static readonly Utf8JsonWriter Writer;
    static readonly VTSValueData ValueData = new()
    {
        Flag = true,
        Byte = 14,
        SByte = 22,
        Int16 = -123,
        Int32 = -13123,
        Int64 = -456546236543,
        UInt16 = 1231,
        UInt32 = 5563463,
        UInt64 = 43525435252435,
        Single = 4235.24352f,
        Double = 3241241.2141234d,
        Decimal = 3142143123412.2341241234132m,
        State1 = 12341243,
        State2 = 45633456,
        State3 = 56577235,
        State4 = 99231040,
    };
    static readonly VTSReferenceData ReferenceData = new()
    {
        Flag = true,
        Byte = 14,
        SByte = 22,
        Int16 = -123,
        Int32 = -13123,
        Int64 = -456546236543,
        UInt16 = 1231,
        UInt32 = 5563463,
        UInt64 = 43525435252435,
        Single = 4235.24352f,
        Double = 3241241.2141234d,
        Decimal = 3142143123412.2341241234132m,
        String = "321414-12341-12-3214",
        Strings = [
            "25151234-1234",
            "211-124123412",
            "3456-34563265",
            "9124-123553-2",
        ]
    };
    internal static readonly ReadOnlyMemory<byte> ValueJsonBytes;
    internal static readonly ReadOnlyMemory<byte> ReferenceJsonBytes;
    static SerializationSpeed()
    {
        Writer = new(Buffer, new() { Indented = true });

        ValueData.Serialize(Writer);
        Writer.Flush();
        ValueJsonBytes = Buffer.WrittenSpan.ToArray();
        Buffer.ResetWrittenCount();
        Writer.Reset();

        ReferenceData.Serialize(Writer);
        Writer.Flush();
        ReferenceJsonBytes = Buffer.WrittenSpan.ToArray();
        Buffer.ResetWrittenCount();
        Writer.Reset();
    }

    [Benchmark]
    public byte PackValuePacket()
    {
        Buffer.ResetWrittenCount();
        Writer.Reset();
        ValueData.Serialize(Writer);
        Writer.Flush();
        return Buffer.WrittenSpan[^1];
    }

    [Benchmark]
    public byte PackReferencePacket()
    {
        Buffer.ResetWrittenCount();
        Writer.Reset();
        ReferenceData.Serialize(Writer);
        Writer.Flush();
        return Buffer.WrittenSpan[^1];
    }

    [Benchmark]
    public byte ParseValuePacket()
    {
        Utf8JsonReader reader = new(ValueJsonBytes.Span);
        if (reader.Read())
        {
            VTSValueData data = default;
            data.Deserialize(ref reader);
            return data.Byte;
        }
        return default;
    }

    [Benchmark]
    public byte ParseReferencePacket()
    {
        Utf8JsonReader reader = new(ReferenceJsonBytes.Span);
        if (reader.Read())
        {
            VTSReferenceData data = default;
            data.Deserialize(ref reader);
            return data.Byte;
        }
        return default;
    }
}
