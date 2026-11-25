using Cysharp.Threading.Tasks;

namespace VTSPlugin.Playground;

public static class Program
{
    public static async UniTaskVoid Main()
    {
        var source = AutoResetUniTaskCompletionSource.Create();
        // Schedule something.
        source.TrySetResult();
        await source.Task;
    }
}
