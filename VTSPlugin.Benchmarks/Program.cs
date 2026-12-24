using BenchmarkDotNet.Running;
using VTSPlugin.Benchmarks.Serialization;

//Console.WriteLine(SerializationSpeed.ValueJsonBytes.Span.Length);
//Console.WriteLine(Encoding.UTF8.GetString(SerializationSpeed.ValueJsonBytes.Span));
//Console.WriteLine();
//Console.WriteLine(SerializationSpeed.ReferenceJsonBytes.Span.Length);
//Console.WriteLine(Encoding.UTF8.GetString(SerializationSpeed.ReferenceJsonBytes.Span));
BenchmarkRunner.Run<SerializationSpeed>();