using VTSPlugin.Tooling;
using VTSPlugin.Tooling.Generators;

//CommonGenerator.ExtractEventNames(outputDirectory: "output");
//RequestExtractor.ExtractEventConfigs(outputDirectory: "output");
//RequestExtractor.ExtractEvents(outputDirectory: "output");
//RequestExtractor.ExtractRequests(outputDirectory: "output");
//RequestExtractor.ExtractResponses(outputDirectory: "output");
//CommonGenerator.GenerateMessageTypes(outputDirectory: "output");
//CommonGenerator.GenerateJsonPropertyNames(outputDirectory: "output");
PacketGenerator.GenerateRequests(inputDirectory: "input", outputDirectory: "output");
PacketGenerator.GenerateResponses(inputDirectory: "input", outputDirectory: "output");
//EventGenerator.GenerateEventConfigs(outputDirectory: "output");
//EventGenerator.GenerateEvents(outputDirectory: "output");
//RequestGenerator.Generate(outputDirectory: "output");
//ResponseGenerator.Generate(outputDirectory: "output");
Input.PressEnterToExit();