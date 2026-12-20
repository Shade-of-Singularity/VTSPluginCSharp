//using System.Diagnostics.CodeAnalysis;
//using System.Reflection;

//namespace VTSPlugin.SourceGen;

//public static class DependencyResolver
//{
//    static readonly object Lock = new();
//    static bool IsInstalled;

//    /// <summary>
//    /// Which assemblies to resolve via NuGet package.
//    /// </summary>
//    private static bool IsKnownDependency(string name) => name switch
//    {
//        "Tomlyn.Signed" => true,
//        _ => false,
//    };

//    [SuppressMessage("MicrosoftCodeAnalysisCorrectness", "RS1035:Do not use APIs banned for analyzers", Justification = "We need it.")]
//    public static void Install()
//    {
//        lock (Lock)
//        {
//            if (IsInstalled)
//                return;

//            AppDomain.CurrentDomain.AssemblyResolve += (sender, args) =>
//            {
//                try
//                {
//                    var assemblyName = new AssemblyName(args.Name);
//                    var fileName = assemblyName.Name + ".dll";

//                    // For known dependencies, look in the analyzer directory
//                    if (IsKnownDependency(assemblyName.Name))
//                    {
//                        // Get the directory where the analyzer assembly is located
//                        var analyzerPath = typeof(DependencyResolver).Assembly.Location;
//                        var analyzerDirectory = Path.GetDirectoryName(analyzerPath);

//                        if (analyzerDirectory != null)
//                        {
//                            var dependencyPath = Path.Combine(analyzerDirectory, fileName);

//                            // Try to load the assembly
//                            if (File.Exists(dependencyPath))
//                            {
//                                return Assembly.LoadFrom(dependencyPath);
//                            }
//                        }
//                    }
//                }
//                catch
//                {
//                    // Ignore errors and fall back to default resolution
//                }

//                return null;
//            };

//            IsInstalled = true;
//        }
//    }
//}
