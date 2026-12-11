//using Cysharp.Threading.Tasks;

//namespace VTSPlugin.Playground.NestedData;

//public static class Construction
//{
//    static readonly Request Instance = new();
//    public static async UniTaskVoid Main()
//    {
//        await MakeRequest()
//    }

//    public static UniTask<ResponseData> MakeRequest(ReadOnlySpan<RequestData.A> a, ReadOnlySpan<RequestData.B> b, ReadOnlySpan<RequestData.C> c)
//    {
//        CollectionExtensions.AddRange(Instance.Data.ListA, a);
//        CollectionExtensions.AddRange(Instance.Data.ListB, b);
//        CollectionExtensions.AddRange(Instance.Data.ListC, c);
//        Instance.Reset();
//    }
//}

//public sealed class Request
//{
//    public RequestData Data { get; set; } = new();

//    public void Reset() => Data.Reset();
//}

//public sealed class RequestData
//{
//    public List<A> ListA { get; set; } = [];
//    public List<B> ListB { get; set; } = [];
//    public List<C> ListC { get; set; } = [];

//    public void Reset()
//    {
//        if (ListA is not null)
//        {
//            ListA.ClearTrim(128);
//            ListA.ForEach(static i => i.Reset());
//        }
//        if (ListB is not null)
//        {
//            ListB.ClearTrim(128);
//            ListB.ForEach(static i => i.Reset());
//        }
//        if (ListC is not null)
//        {
//            ListC.ClearTrim(128);
//            ListC.ForEach(static i => i.Reset());
//        }
//    }

//    public struct A
//    {
//        public List<AA> ListA { get; set; } = [];
//        public List<AB> ListB { get; set; } = [];

//        public struct AA
//        {
//            public List<AAA> ListA { get; set; } = [];

//            public struct AAA
//            {

//            }
//        }
//        public struct AB
//        {
//            public struct ABA
//            {

//            }
//        }
//    }

//    public struct B
//    {
//        public struct BA { }
//        public struct BB { }
//    }

//    public struct C
//    {
//        public struct CA { }
//        public struct CB { }
//    }
//}

//public sealed class Response
//{

//}

//public sealed class ResponseData
//{

//}