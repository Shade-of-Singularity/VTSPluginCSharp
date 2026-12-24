//using Cysharp.Threading.Tasks;
//using VTSPlugin.Events;
//using VTSPlugin.Pooling;
//using VTSPlugin.Requests;
//using VTSPlugin.Responses;

//namespace VTSPlugin;

//public delegate void VTSEventCallback();
//public delegate void VTSEventCallback<TEvent>(bool hasData, scoped ref readonly TEvent data) where TEvent : allows ref struct;
//public static class EventExperiments
//{
//    static readonly IVTSEventManager Manager = null!;
//    public static void Main()
//    {
//        ReadOnlySpan<byte> items = "test"u8;

//    }

//    static bool DeserializeEventSubscriptionResponse(ReadOnlySpan<byte> utf8Json, ref VTSStructEventSubscriptionResponse result)
//    {
//        if (utf8Json.Length < VTSAPI.MinimumJSONPacketDataLength)
//            return false;

//        result = new(utf8Json);
//        return true;
//    }

//    /// <summary>
//    /// Unsubscribes from all events.
//    /// </summary>
//    public static UniTask<VTSResponse<VTSStructEventSubscriptionResponse>> UnsubscribeFromAllEvents(TimeSpan timeout = default)
//    {
//        var handler = VTSAsyncResponseHandler<VTSStructEventSubscriptionResponse>.Create();
//        handler.Deserializer = DeserializeEventSubscriptionResponse;
//        Manager.Subscribe(VTSEventRequest.FromEventName(ReadOnlyMemory<byte>.Empty, false), handler, timeout);
//        return handler.Task;
//    }

//    public static UniTask<VTSResponse<VTSStructEventSubscriptionResponse>> SubscribeToTestEvent(bool subscribe, string message, TimeSpan timeout = default)
//    {
//        var handler = VTSAsyncResponseHandler<VTSStructEventSubscriptionResponse>.Create();
//        handler.Deserializer = DeserializeEventSubscriptionResponse;
//        Manager.Subscribe(VTSEventRequest.FromEventName(VTSAPI.EventNames.TestEventBytes, subscribe), handler, timeout);
//        return handler.Task;
//    }
//}

//public interface IVTSEventManager
//{
//    /// <summary>
//    /// Sends subscription/unsubscription request to VTube Studio.
//    /// </summary>
//    void Subscribe(VTSEventRequest request, IVTSResponseHandler handler, TimeSpan timeout = default);
//    /// <summary>
//    /// Sends subscription/unsubscription request to VTube Studio.
//    /// </summary>
//    void Subscribe<TConfig>(VTSEventRequest request, in TConfig config, IVTSResponseHandler handler, TimeSpan timeout = default)
//        where TConfig : IEquatable<TConfig>, IVTSJsonSerializable, IDisposable;
//    /// <summary>
//    /// Tries to register <paramref name="callback"/> as a callback handler for <paramref name="eventName"/>.
//    /// </summary>
//    /// <remarks>
//    /// Does not send a subscription request! You should do it yourself using <see cref="Subscribe"/> method variation.
//    /// </remarks>
//    /// <returns>
//    /// <see langword="true"/> - if <paramref name="callback"/> was not previously registered, and were successfully added.
//    /// <see langword="false"/> - if <paramref name="callback"/> is already added.
//    /// </returns>
//    /// <exception cref="InvalidOperationException">
//    /// When trying to register this non-generic <paramref name="callback"/>, when previously, different event has provided a generic callback.
//    /// </exception>
//    /// Note: provided via API, but request extensions never use both at once, making them safe to use.
//    bool TrackEvent(ReadOnlySpan<byte> eventName, VTSEventCallback callback);
//    /// <summary>
//    /// Tries to register <paramref name="callback"/> as a callback handler for <paramref name="eventName"/>.
//    /// </summary>
//    /// <remarks>
//    /// Does not send a subscription request! You should do it yourself using <see cref="Subscribe"/> method variation.
//    /// </remarks>
//    /// <returns>
//    /// <see langword="true"/> - if <paramref name="callback"/> was not previously registered, and were successfully added.
//    /// <see langword="false"/> - if <paramref name="callback"/> is already added.
//    /// </returns>
//    /// <exception cref="InvalidOperationException">
//    /// When trying to register this generic <paramref name="callback"/>, when previously, different event has provided a non-generic callback.
//    /// </exception>
//    bool TrackEvent<TEvent>(ReadOnlySpan<byte> eventName, VTSEventCallback<TEvent> callback) where TEvent : allows ref struct;
//    /// <summary>
//    /// Stops tracking a specific <paramref name="eventName"/> by a provided <paramref name="callback"/>.
//    /// </summary>
//    /// <returns>
//    /// <see langword="true"/> - if matching <paramref name="callback"/> were found and were successfully removed.
//    /// <see langword="false"/> - if <paramref name="callback"/> haven't been tracking <paramref name="eventName"/> in the first place.
//    /// </returns>
//    /// Note: provided via API, but request extensions never use both at once, making them safe to use.
//    bool UntrackEvent(ReadOnlySpan<byte> eventName, VTSEventCallback callback);
//    /// <summary>
//    /// Stops tracking a specific <paramref name="eventName"/> by a provided <paramref name="callback"/>.
//    /// </summary>
//    /// <returns>
//    /// <see langword="true"/> - if matching <paramref name="callback"/> were found and were successfully removed.
//    /// <see langword="false"/> - if <paramref name="callback"/> haven't been tracking <paramref name="eventName"/> in the first place.
//    /// </returns>
//    bool UntrackEvent<TEvent>(ReadOnlySpan<byte> eventName, VTSEventCallback<TEvent> callback) where TEvent : allows ref struct;
//}

///// <summary>
///// <see langword="delegate"/>-based event map.
///// </summary>
///// <remarks>
///// Event map is expected to be modified infrequently.
///// Because of this, we don't need poolable event entries and state + <see langword="delegate"/> system usage.
///// TODO: Add API remark, that modifying event maps frequently is both bad for performance,
/////  and might lead to memory leak if you forget to remove the event after target object (or state) was destroyed.
///// </remarks>
//public interface IVTSEventMap
//{
//    /// <summary>
//    /// Creates new <see cref="IVTSEventMap"/> based on current environment and <see cref="VTSAPI.IsMultithreaded"/> flag.
//    /// </summary>
//    public static IVTSEventMap Create()
//    {
//        if (VTSAPI.IsMultithreaded) throw new NotImplementedException();
//        else return new EventMap();
//    }
//    /// <summary>
//    /// Registers event callback for a given <paramref name="eventName"/>.
//    /// </summary>
//    /// <remarks>
//    /// All callbacks should either use non-generic, or a generic delegate implementation.
//    /// Mixing both are not allowed.
//    /// </remarks>
//    public void Register(ReadOnlyMemory<byte> eventName, VTSEventCallback callback);
//    public void
//}

///// <summary>
///// Delegate-based event map.
///// </summary>
///// <remarks>
///// Not thread-safe.
///// </remarks>
//public sealed class EventMap : IVTSEventMap
//{
//    readonly struct Entry
//    {
//        public readonly ReadOnlyMemory<byte> EventName;
//        public readonly object Set;
//    }

//    public void Register<T>()
//}
