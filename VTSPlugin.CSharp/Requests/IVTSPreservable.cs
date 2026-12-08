using VTSPlugin.Pooling;

namespace VTSPlugin.Requests;

public interface IVTSPreservable<T> where T : IVTSPoolable
{
    T Rent();
    T Preserve();
    T CopyTo(T value);
}
