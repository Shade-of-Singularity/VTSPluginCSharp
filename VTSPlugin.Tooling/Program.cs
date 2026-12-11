using VTSPlugin.Parsing;

{
    uint value = 0xffffffff;
    Console.OutputEncoding = System.Text.Encoding.UTF8;
    Console.WriteLine($"Value: {value}");
    string encoded = QuickEncode.EncodeToString(value);
    Console.WriteLine($"Encoded: {encoded}");
    Console.WriteLine($"Decoded: {QuickEncode.GetUInt32(encoded)}");
}

{
    ulong value = 0x0000_3333_6666_9999;
    Console.OutputEncoding = System.Text.Encoding.UTF8;
    Console.WriteLine($"Value: {value}");
    string encoded = QuickEncode.EncodeToString(value);
    Console.WriteLine($"Encoded: {encoded}");
    Console.WriteLine($"Decoded: {QuickEncode.GetUInt64(encoded)}");
}

//CommonGenerator.ExtractEventNames(outputDirectory: "out");
//RequestExctractor.ExtractRequests(outputDirectory: "out");
//RequestExctractor.ExtractResponses(outputDirectory: "out");
//CommonGenerator.GenerateMessageTypes(outputDirectory: "out");
//CommonGenerator.GenerateJsonPropertyNames(outputDirectory: "out");
//RequestGenerator.Generate(outputDirectory: "out");
//ResponseGenerator.Generate(outputDirectory: "out");