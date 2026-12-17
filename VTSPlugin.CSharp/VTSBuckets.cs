//using VTSPlugin.Pooling;

//namespace VTSPlugin;

//public sealed class VTSBucket<T> : IVTSPoolable
//{
//    public T? Value { get; set; }
//    public void Reset() => Value = default;
//}

//public sealed class VTSBucket<T1, T2> : IVTSPoolable
//{
//    public T1? Value1 { get; set; }
//    public T2? Value2 { get; set; }
//    public void Reset()
//    {
//        Value1 = default;
//        Value2 = default;
//    }
//}

//public sealed class VTSBucket<T1, T2, T3> : IVTSPoolable
//{
//    public T1? Value1 { get; set; }
//    public T2? Value2 { get; set; }
//    public T3? Value3 { get; set; }
//    public void Reset()
//    {
//        Value1 = default;
//        Value2 = default;
//        Value3 = default;
//    }
//}