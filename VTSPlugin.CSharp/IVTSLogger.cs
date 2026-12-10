using System.ComponentModel;
using System.IO;

namespace VTSPlugin;

/// <summary>
/// Interface for associating <see cref="IVTSLogger"/> with specific <see cref="IVTSLoggerInitializationOptions"/>.
/// </summary>
/// <typeparam name="T"><see cref="IVTSLogger"/> initialization options.</typeparam>
public interface IVTSLogger<T> : IVTSLogger, IVTSSystem<T> where T : IVTSLoggerInitializationOptions
{
    /// <inheritdoc cref="IVTSLogger.Options"/>
    public new T Options { get; }
}

/// <summary>
/// Interface for a logger, responsible for displaying things in console view and/or logging things to the disk.
/// </summary>
/// <remarks>
/// Calling log methods before it was initialized are completely alright.
/// But those records likely won't be stored in a log file.
/// </remarks>
/// Goals:
/// 1. Concurrency safety in WPF and Console apps. Optional concurrency in Unity and Godot (?).
/// 2. Abstract and sealed implementations, to allow JIT to optimize vTables.
/// 3. Reliability - all log messages written up until logger terminates should be written to the disk successfully.
/// 4. Settings for controlling the max log load.
/// 5. Optimization via custom UniTask/GDTask bounded channel
///  (can be implemented by forcing a wait after an N amount of records pending)
public interface IVTSLogger : IVTSSystem
{
    /// <summary>
    /// Default instance to use when none is provided.
    /// </summary>
    /// <remarks>
    /// Swapping <see cref="IVTSLogger"/> for another one in the middle of the application lifecycle
    /// can cause some exceptions to be logged to the old and new logger (outside of JIT optimizations).
    /// <para>
    /// It is advised that you only swap default logger outside of the app lifecycle.
    /// </para>
    /// <para>
    /// If provided with null - resets back to <see cref="VTSConsoleLogger"/>.
    /// </para>
    /// </remarks>
    public static IVTSLogger Default
#if UNITY
    { get; set => throw new System.NotImplementedException(); } = VTSConsoleLogger.Instance;
#elif GODOT
    { get; set => throw new System.NotImplementedException(); } = VTSConsoleLogger.Instance;
#else
    { get; set => field = value ?? VTSConsoleLogger.Instance; } = VTSConsoleLogger.Instance;
#endif
    /// <summary>
    /// Default value for <see cref="LogFileName"/>.
    /// </summary>
    public const string DefaultLogFileName = "";
    /// <summary>
    /// Default value for <see cref="LogFileNameSeparator"/>.
    /// </summary>
    public const string DefaultLogFileNameSeparator = "-";
    /// <summary>
    /// Default value for <see cref="LogFileNameDateTimeFormat"/>.
    /// </summary>
    public const string DefaultFileNameDateTimeFormat = "yyyy-MM-dd-HH-mm-ss-fff";
    /// <summary>
    /// Default value for <see cref="LogFileExtension"/>.
    /// </summary>
    public const string DefaultLogFileExtension = ".log";
    /// <summary>
    /// Default value for <see cref="LogDirectory"/>.
    /// </summary>
    public static readonly string DefaultLogDirectory;
    static IVTSLogger()
    {
#if UNITY_2017_1_OR_NEWER
		// Logs should be stored at %UserProfile%/AppData/LocalLow/{CompanyName}/{Product}/Logs.
		// In other words: Application.perstistentDataPath, etc.
		throw new NotImplementedException($"UNITY is not added as a dependency yet.");
#else
        // TODO: Define a better logging directory.
        DefaultLogDirectory = Path.Combine(AppContext.BaseDirectory, "Logs");
#endif
    }
    /// <summary>
    /// Logging level to use by a logger.
    /// </summary>
    /// <remarks>
    /// Due to high-frequency of access to this field in <see cref="VTSLoggerExtensions"/>, field don't use <see cref="Interlocked"/>.
    /// This might lead to race conditions, so it is recommended to modify this value only from the main or UI threads.
    /// </remarks>
    VTSLoggingLevel LogLevel { get; set; }
    /// <summary>
    /// Directory path to where all the logs should be stored.
    /// </summary>
    string LogDirectory { get; set; }
    /// <summary>
    /// Default file name to use.
    /// </summary>
    /// <remarks>
    /// File name is combine with <see cref="DateTime.Now"/> using format: {filename}{separator}{datetime}{extension}.
    /// If <see cref="LogFileName"/> is <see cref="string.IsNullOrEmpty(string)"/> - <see cref="LogFileNameSeparator"/> will be omitted.
    /// </remarks>
    string LogFileName { get; set; }
    /// <summary>
    /// Separator to use between <see cref="LogFileName"/> and <see cref="DateTime.Now"/>,
    /// formatted with <see cref="LogFileNameDateTimeFormat"/>
    /// </summary>
    /// <remarks>
    /// Omitted if <see cref="LogFileName"/> is <see cref="string.IsNullOrEmpty(string)"/>.
    /// </remarks>
    string LogFileNameSeparator { get; set; }
    /// <summary>
    /// Format to use with <see cref="DateTime.Now"/>.
    /// </summary>
    string LogFileNameDateTimeFormat { get; set; }
    /// <summary>
    /// Extension for log files.
    /// </summary>
    /// <remarks>
    /// MUST have a '.' at the beginning!
    /// </remarks>
    string LogFileExtension { get; set; }
    /// <summary>
    /// Logs at a provided <paramref name="level"/>.
    /// If current <see cref="LogLevel"/> is higher than a provided <paramref name="level"/> - nothing is logged.
    /// </summary>
    /// <remarks>
    /// <para>
    /// For non-concurrent scenarios:
    /// For performance, you can use extension methods, for checking if <see cref="LogLevel"/> allows your <paramref name="level"/>.
    /// (For example: <see cref="VTSLoggerExtensions.ShouldLog{T}(T, VTSLoggingLevel)"/>)
    /// This can help avoid boxing or allocating a string, if it will be discarded anyway.
    /// See also: <seealso cref="VTSLoggerExtensions"/>
    /// </para>
    /// <para>
    /// For concurrent scenarios:
    /// The same logic applies, however, if your program dynamically changes <see cref="LogLevel"/> -
    ///  in some scenarios extension methods might check an old value of <see cref="LogLevel"/>, making you miss one or two logs.
    /// </para>
    /// <para>
    /// If you think you have a better concept for implementing logging - let us know!
    /// Current implementation attempts to support concurrency while making it decently performant.
    /// Any ideas to improve performance are welcomed!
    /// </para>
    /// </remarks>
    /// <param name="input">Input to output to the console.</param>
    /// <param name="prefix">Prefix to add before the message. See <see cref="VTSConsoleLogger"/> for implementation example.</param>
    void Log(object? input, object? prefix, VTSLoggingLevel level = VTSLoggingLevel.Info);

    /// <summary>
    /// Known properties for rising <see cref="PropertyChangedEventHandler"/>s.
    /// </summary>
    public static new class KnownPropertyChangedArgs
    {
        public static readonly PropertyChangedEventArgs LogLevel = new(nameof(IVTSLogger.LogLevel));
        public static readonly PropertyChangedEventArgs LogDirectory = new(nameof(IVTSLogger.LogDirectory));
        public static readonly PropertyChangedEventArgs LogFileName = new(nameof(IVTSLogger.LogFileName));
        public static readonly PropertyChangedEventArgs LogFileNameSeparator = new(nameof(IVTSLogger.LogFileNameSeparator));
        public static readonly PropertyChangedEventArgs LogFileNameDateTimeFormat = new(nameof(IVTSLogger.LogFileNameDateTimeFormat));
        public static readonly PropertyChangedEventArgs LogFileExtension = new(nameof(IVTSLogger.LogFileExtension));
    }
}