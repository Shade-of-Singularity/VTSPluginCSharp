namespace VTSPlugin;

static partial class VTSAPI
{
    /// <summary>
    /// Collection of all event names, with UTF8 pre-encoded variation for each of them.
    /// </summary>
    public static class EventNames
    {
        #region Common Event Names
        public const string TestEvent = "TestEvent";
        public const string ModelLoadedEvent = "ModelLoadedEvent";
        public const string TrackingStatusChangedEvent = "TrackingStatusChangedEvent";
        public const string BackgroundChangedEvent = "BackgroundChangedEvent";
        public const string ModelConfigChangedEvent = "ModelConfigChangedEvent";
        public const string ModelMovedEvent = "ModelMovedEvent";
        public const string ModelOutlineEvent = "ModelOutlineEvent";
        public const string HotkeyTriggeredEvent = "HotkeyTriggeredEvent";
        public const string ExpressionToggledEvent = "ExpressionToggledEvent";
        public const string ModelAnimationEvent = "ModelAnimationEvent";
        public const string ItemEvent = "ItemEvent";
        public const string ModelClickedEvent = "ModelClickedEvent";
        public const string PostProcessingEvent = "PostProcessingEvent";
        public const string Live2DCubismEditorConnectedEvent = "Live2DCubismEditorConnectedEvent";
        public const string ArtMeshTrackingEvent = "ArtMeshTrackingEvent";
        public const string ArtMeshOutlineEvent = "ArtMeshOutlineEvent";
        #endregion

        #region UTF8 ReadOnlyMemory blocks

        /// <inheritdoc cref="TestEvent"/>
        public static readonly ReadOnlyMemory<byte> TestEventBytes = Encoding.GetBytes(TestEvent);

        /// <inheritdoc cref="ModelLoadedEvent"/>
        public static readonly ReadOnlyMemory<byte> ModelLoadedEventBytes = Encoding.GetBytes(ModelLoadedEvent);

        /// <inheritdoc cref="TrackingStatusChangedEvent"/>
        public static readonly ReadOnlyMemory<byte> TrackingStatusChangedEventBytes = Encoding.GetBytes(TrackingStatusChangedEvent);

        /// <inheritdoc cref="BackgroundChangedEvent"/>
        public static readonly ReadOnlyMemory<byte> BackgroundChangedEventBytes = Encoding.GetBytes(BackgroundChangedEvent);

        /// <inheritdoc cref="ModelConfigChangedEvent"/>
        public static readonly ReadOnlyMemory<byte> ModelConfigChangedEventBytes = Encoding.GetBytes(ModelConfigChangedEvent);

        /// <inheritdoc cref="ModelMovedEvent"/>
        public static readonly ReadOnlyMemory<byte> ModelMovedEventBytes = Encoding.GetBytes(ModelMovedEvent);

        /// <inheritdoc cref="ModelOutlineEvent"/>
        public static readonly ReadOnlyMemory<byte> ModelOutlineEventBytes = Encoding.GetBytes(ModelOutlineEvent);

        /// <inheritdoc cref="HotkeyTriggeredEvent"/>
        public static readonly ReadOnlyMemory<byte> HotkeyTriggeredEventBytes = Encoding.GetBytes(HotkeyTriggeredEvent);

        /// <inheritdoc cref="ExpressionToggledEvent"/>
        public static readonly ReadOnlyMemory<byte> ExpressionToggledEventBytes = Encoding.GetBytes(ExpressionToggledEvent);

        /// <inheritdoc cref="ModelAnimationEvent"/>
        public static readonly ReadOnlyMemory<byte> ModelAnimationEventBytes = Encoding.GetBytes(ModelAnimationEvent);

        /// <inheritdoc cref="ItemEvent"/>
        public static readonly ReadOnlyMemory<byte> ItemEventBytes = Encoding.GetBytes(ItemEvent);

        /// <inheritdoc cref="ModelClickedEvent"/>
        public static readonly ReadOnlyMemory<byte> ModelClickedEventBytes = Encoding.GetBytes(ModelClickedEvent);

        /// <inheritdoc cref="PostProcessingEvent"/>
        public static readonly ReadOnlyMemory<byte> PostProcessingEventBytes = Encoding.GetBytes(PostProcessingEvent);

        /// <inheritdoc cref="Live2DCubismEditorConnectedEvent"/>
        public static readonly ReadOnlyMemory<byte> Live2DCubismEditorConnectedEventBytes = Encoding.GetBytes(Live2DCubismEditorConnectedEvent);

        /// <inheritdoc cref="ArtMeshTrackingEvent"/>
        public static readonly ReadOnlyMemory<byte> ArtMeshTrackingEventBytes = Encoding.GetBytes(ArtMeshTrackingEvent);

        /// <inheritdoc cref="ArtMeshOutlineEvent"/>
        public static readonly ReadOnlyMemory<byte> ArtMeshOutlineEventBytes = Encoding.GetBytes(ArtMeshOutlineEvent);
        #endregion

    }
}
