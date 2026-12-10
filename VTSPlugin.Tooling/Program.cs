using VTSPlugin.Tooling.Requests;

CommonGenerator.GenerateMessageTypes(outputDirectory: "out");
CommonGenerator.GenerateJsonPropertyNames(outputDirectory: "out");
RequestGenerator.Generate(outputDirectory: "out");
ResponseGenerator.Generate(outputDirectory: "out");