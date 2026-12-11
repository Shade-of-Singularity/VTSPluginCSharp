using System.Text;
using System.Text.Json;

namespace VTSPlugin;

static partial class VTSAPI
{
    /// <summary>
    /// Json names for some top-level fields in Json data.
    /// </summary>
    /// <remarks>
    /// Referenced in zero/low allocation locations, such as when using high-performance <see cref="Utf8JsonReader"/>s.
    /// </remarks>
    public static class JsonPropertyNames
    {
        /// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===<![CDATA[
        /// .
        /// .                                           Mandatory and Frequent
        /// .
        /// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===]]>
        // Request/Response headers:
        public const string APIName = "apiName";
        public const string APIVersion = "apiVersion";
        public const string Timestamp = "timestamp";
        public const string RequestID = "requestID";
        public const string MessageType = "messageType";
        public const string Data = "data";

        // Error data fields:
        public const string ErrorID = "errorID";
        public const string Message = "message";

        // Discovery information:
        public const string Active = "active";
        public const string Port = "port";
        public const string InstanceID = "instanceID";
        public const string WindowTitle = "windowTitle";

        // Event information:
        public const string EventName = "eventName";
        public const string Subscribe = "subscribe";
        public const string Config = "config";
        public const string SubscribedEventCount = "subscribedEventCount";
        public const string SubscribedEvents = "subscribedEvents";



        // Respective read-only memory.
        /// <inheritdoc cref="APIName"/>
        public static readonly ReadOnlyMemory<byte> APINameBytes = Encoding.GetBytes(APIName);

        /// <inheritdoc cref="APIVersion"/>
        public static readonly ReadOnlyMemory<byte> APIVersionBytes = Encoding.GetBytes(APIVersion);

        /// <inheritdoc cref="Timestamp"/>
        public static readonly ReadOnlyMemory<byte> TimestampBytes = Encoding.GetBytes(Timestamp);

        /// <inheritdoc cref="RequestID"/>
        public static readonly ReadOnlyMemory<byte> RequestIDBytes = Encoding.GetBytes(RequestID);

        /// <inheritdoc cref="MessageType"/>
        public static readonly ReadOnlyMemory<byte> MessageTypeBytes = Encoding.GetBytes(MessageType);

        /// <inheritdoc cref="Data"/>
        public static readonly ReadOnlyMemory<byte> DataBytes = Encoding.GetBytes(Data);

        /// <inheritdoc cref="ErrorID"/>
        public static readonly ReadOnlyMemory<byte> ErrorIDBytes = Encoding.GetBytes(ErrorID);

        /// <inheritdoc cref="Message"/>
        public static readonly ReadOnlyMemory<byte> MessageBytes = Encoding.GetBytes(Message);

        /// <inheritdoc cref="Active"/>
        public static readonly ReadOnlyMemory<byte> ActiveBytes = Encoding.GetBytes(Active);

        /// <inheritdoc cref="Port"/>
        public static readonly ReadOnlyMemory<byte> PortBytes = Encoding.GetBytes(Port);

        /// <inheritdoc cref="InstanceID"/>
        public static readonly ReadOnlyMemory<byte> InstanceIDBytes = Encoding.GetBytes(InstanceID);

        /// <inheritdoc cref="WindowTitle"/>
        public static readonly ReadOnlyMemory<byte> WindowTitleBytes = Encoding.GetBytes(WindowTitle);

        /// <inheritdoc cref="EventName"/>
        public static readonly ReadOnlyMemory<byte> EventNameBytes = Encoding.GetBytes(EventName);

        /// <inheritdoc cref="Subscribe"/>
        public static readonly ReadOnlyMemory<byte> SubscribeBytes = Encoding.GetBytes(Subscribe);

        /// <inheritdoc cref="Config"/>
        public static readonly ReadOnlyMemory<byte> ConfigBytes = Encoding.GetBytes(Config);

        /// <inheritdoc cref="SubscribedEventCount"/>
        public static readonly ReadOnlyMemory<byte> SubscribedEventCountBytes = Encoding.GetBytes(SubscribedEventCount);

        /// <inheritdoc cref="SubscribedEvents"/>
        public static readonly ReadOnlyMemory<byte> SubscribedEventsBytes = Encoding.GetBytes(SubscribedEvents);



        /// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===<![CDATA[
        /// .
        /// .                                                   Common
        /// .
        /// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===]]>
        #region Common Property Names
        public const string PluginName = "pluginName";
        public const string PluginDeveloper = "pluginDeveloper";
        public const string PluginIcon = "pluginIcon";
        public const string AuthenticationToken = "authenticationToken";
        public const string ModelID = "modelID";
        public const string TimeInSeconds = "timeInSeconds";
        public const string ValuesAreRelativeToModel = "valuesAreRelativeToModel";
        public const string PositionX = "positionX";
        public const string PositionY = "positionY";
        public const string Rotation = "rotation";
        public const string Size = "size";
        public const string Live2DItemFileName = "live2DItemFileName";
        public const string HotkeyID = "hotkeyID";
        public const string ItemInstanceID = "itemInstanceID";
        public const string Details = "details";
        public const string ExpressionFile = "expressionFile";
        public const string FadeTime = "fadeTime";
        public const string X = "x";
        public const string Y = "y";
        public const string Visualize = "visualize";
        public const string ColorTint = "colorTint";
        public const string ColorR = "colorR";
        public const string ColorG = "colorG";
        public const string ColorB = "colorB";
        public const string ColorA = "colorA";
        public const string MixWithSceneLightingColor = "mixWithSceneLightingColor";
        public const string ArtMeshMatcher = "artMeshMatcher";
        public const string TintAll = "tintAll";
        public const string ArtMeshNumber = "artMeshNumber";
        public const string NameExact = "nameExact";
        public const string NameContains = "nameContains";
        public const string TagExact = "tagExact";
        public const string TagContains = "tagContains";
        public const string ArtMeshGroupIDExact = "artMeshGroupIDExact";
        public const string Name = "name";
        public const string ParameterName = "parameterName";
        public const string Explanation = "explanation";
        public const string Min = "min";
        public const string Max = "max";
        public const string DefaultValue = "defaultValue";
        public const string FaceFound = "faceFound";
        public const string Mode = "mode";
        public const string ParameterValues = "parameterValues";
        public const string ID = "id";
        public const string Value = "value";
        public const string Weight = "weight";
        public const string StrengthOverrides = "strengthOverrides";
        public const string SetBaseValue = "setBaseValue";
        public const string OverrideSeconds = "overrideSeconds";
        public const string WindOverrides = "windOverrides";
        public const string SetNewConfig = "setNewConfig";
        public const string NDIActive = "ndiActive";
        public const string UseNDI5 = "useNDI5";
        public const string UseCustomResolution = "useCustomResolution";
        public const string CustomWidthNDI = "customWidthNDI";
        public const string CustomHeightNDI = "customHeightNDI";
        public const string IncludeAvailableSpots = "includeAvailableSpots";
        public const string IncludeItemInstancesInScene = "includeItemInstancesInScene";
        public const string IncludeAvailableItemFiles = "includeAvailableItemFiles";
        public const string OnlyItemsWithFileName = "onlyItemsWithFileName";
        public const string OnlyItemsWithInstanceID = "onlyItemsWithInstanceID";
        public const string FileName = "fileName";
        public const string Order = "order";
        public const string FailIfOrderTaken = "failIfOrderTaken";
        public const string Smoothing = "smoothing";
        public const string Censored = "censored";
        public const string Flipped = "flipped";
        public const string Locked = "locked";
        public const string UnloadWhenPluginDisconnects = "unloadWhenPluginDisconnects";
        public const string CustomDataBase64 = "customDataBase64";
        public const string CustomDataAskUserFirst = "customDataAskUserFirst";
        public const string CustomDataSkipAskingUserIfWhitelisted = "customDataSkipAskingUserIfWhitelisted";
        public const string CustomDataAskTimer = "customDataAskTimer";
        public const string UnloadAllInScene = "unloadAllInScene";
        public const string UnloadAllLoadedByThisPlugin = "unloadAllLoadedByThisPlugin";
        public const string AllowUnloadingItemsLoadedByUserOrOtherPlugins = "allowUnloadingItemsLoadedByUserOrOtherPlugins";
        public const string InstanceIDs = "instanceIDs";
        public const string FileNames = "fileNames";
        public const string Framerate = "framerate";
        public const string Frame = "frame";
        public const string Brightness = "brightness";
        public const string Opacity = "opacity";
        public const string SetAutoStopFrames = "setAutoStopFrames";
        public const string AutoStopFrames = "autoStopFrames";
        public const string SetAnimationPlayState = "setAnimationPlayState";
        public const string AnimationPlayState = "animationPlayState";
        public const string ItemsToMove = "itemsToMove";
        public const string FadeMode = "fadeMode";
        public const string SetFlip = "setFlip";
        public const string Flip = "flip";
        public const string UserCanStop = "userCanStop";
        public const string FrontOn = "frontOn";
        public const string BackOn = "backOn";
        public const string SetSplitPoint = "setSplitPoint";
        public const string SetFrontOrder = "setFrontOrder";
        public const string SetBackOrder = "setBackOrder";
        public const string SplitAt = "splitAt";
        public const string WithinModelOrderFront = "withinModelOrderFront";
        public const string WithinModelOrderBack = "withinModelOrderBack";
        public const string TextOverride = "textOverride";
        public const string HelpOverride = "helpOverride";
        public const string RequestedArtMeshCount = "requestedArtMeshCount";
        public const string ActiveArtMeshes = "activeArtMeshes";
        public const string Pin = "pin";
        public const string AngleRelativeTo = "angleRelativeTo";
        public const string SizeRelativeTo = "sizeRelativeTo";
        public const string VertexPinType = "vertexPinType";
        public const string PinInfo = "pinInfo";
        public const string ArtMeshID = "artMeshID";
        public const string Angle = "angle";
        public const string VertexID1 = "vertexID1";
        public const string VertexID2 = "vertexID2";
        public const string VertexID3 = "vertexID3";
        public const string VertexWeight1 = "vertexWeight1";
        public const string VertexWeight2 = "vertexWeight2";
        public const string VertexWeight3 = "vertexWeight3";
        public const string FillPostProcessingPresetsArray = "fillPostProcessingPresetsArray";
        public const string FillPostProcessingEffectsArray = "fillPostProcessingEffectsArray";
        public const string EffectIDFilter = "effectIDFilter";
        public const string PostProcessingOn = "postProcessingOn";
        public const string SetPostProcessingPreset = "setPostProcessingPreset";
        public const string SetPostProcessingValues = "setPostProcessingValues";
        public const string PresetToSet = "presetToSet";
        public const string PostProcessingFadeTime = "postProcessingFadeTime";
        public const string SetAllOtherValuesToDefault = "setAllOtherValuesToDefault";
        public const string UsingRestrictedEffects = "usingRestrictedEffects";
        public const string RandomizeAll = "randomizeAll";
        public const string RandomizeAllChaosLevel = "randomizeAllChaosLevel";
        public const string PostProcessingValues = "postProcessingValues";
        public const string ConfigID = "configID";
        public const string ConfigValue = "configValue";
        public const string VTubeStudioVersion = "vTubeStudioVersion";
        public const string CurrentSessionAuthenticated = "currentSessionAuthenticated";
        public const string Authenticated = "authenticated";
        public const string Reason = "reason";
        public const string Uptime = "uptime";
        public const string AllowedPlugins = "allowedPlugins";
        public const string ConnectedPlugins = "connectedPlugins";
        public const string StartedWithSteam = "startedWithSteam";
        public const string WindowWidth = "windowWidth";
        public const string WindowHeight = "windowHeight";
        public const string WindowIsFullscreen = "windowIsFullscreen";
        public const string Models = "models";
        public const string Backgrounds = "backgrounds";
        public const string Items = "items";
        public const string Logs = "logs";
        public const string Backup = "backup";
        public const string ModelLoaded = "modelLoaded";
        public const string ModelName = "modelName";
        public const string VTSModelName = "vtsModelName";
        public const string VTSModelIconName = "vtsModelIconName";
        public const string Live2DModelName = "live2DModelName";
        public const string ModelLoadTime = "modelLoadTime";
        public const string TimeSinceModelLoaded = "timeSinceModelLoaded";
        public const string NumberOfLive2DParameters = "numberOfLive2DParameters";
        public const string NumberOfLive2DArtmeshes = "numberOfLive2DArtmeshes";
        public const string HasPhysicsFile = "hasPhysicsFile";
        public const string NumberOfTextures = "numberOfTextures";
        public const string TextureResolution = "textureResolution";
        public const string ModelPosition = "modelPosition";
        public const string NumberOfModels = "numberOfModels";
        public const string AvailableModels = "availableModels";
        public const string AvailableHotkeys = "availableHotkeys";
        public const string Type = "type";
        public const string Description = "description";
        public const string File = "file";
        public const string KeyCombination = "keyCombination";
        public const string OnScreenButtonID = "onScreenButtonID";
        public const string Expressions = "expressions";
        public const string DeactivateWhenKeyIsLetGo = "deactivateWhenKeyIsLetGo";
        public const string AutoDeactivateAfterSeconds = "autoDeactivateAfterSeconds";
        public const string SecondsRemaining = "secondsRemaining";
        public const string UsedInHotkeys = "usedInHotkeys";
        public const string Parameters = "parameters";
        public const string NumberOfArtMeshNames = "numberOfArtMeshNames";
        public const string NumberOfArtMeshTags = "numberOfArtMeshTags";
        public const string ArtMeshNames = "artMeshNames";
        public const string ArtMeshTags = "artMeshTags";
        public const string NumberOfArtMeshGroups = "numberOfArtMeshGroups";
        public const string ArtMeshGroups = "artMeshGroups";
        public const string GroupID = "groupID";
        public const string GroupName = "groupName";
        public const string NumberOfArtMeshesInGroup = "numberOfArtMeshesInGroup";
        public const string LoadedModelID = "loadedModelID";
        public const string LoadedModelName = "loadedModelName";
        public const string ModelWasHit = "modelWasHit";
        public const string CheckedPosition = "checkedPosition";
        public const string WindowSize = "windowSize";
        public const string ArtMeshHitCount = "artMeshHitCount";
        public const string ArtMeshHits = "artMeshHits";
        public const string ArtMeshOrder = "artMeshOrder";
        public const string IsMasked = "isMasked";
        public const string HitInfo = "hitInfo";
        public const string MatchedArtMeshes = "matchedArtMeshes";
        public const string ItemsIncluded = "itemsIncluded";
        public const string IsWindowCapture = "isWindowCapture";
        public const string BaseBrightness = "baseBrightness";
        public const string ColorBoost = "colorBoost";
        public const string ColorOverlayR = "colorOverlayR";
        public const string ColorOverlayG = "colorOverlayG";
        public const string ColorOverlayB = "colorOverlayB";
        public const string ColorAvgR = "colorAvgR";
        public const string ColorAvgG = "colorAvgG";
        public const string ColorAvgB = "colorAvgB";
        public const string LeftCapturePart = "leftCapturePart";
        public const string MiddleCapturePart = "middleCapturePart";
        public const string RightCapturePart = "rightCapturePart";
        public const string Found = "found";
        public const string CustomParameters = "customParameters";
        public const string AddedBy = "addedBy";
        public const string DefaultParameters = "defaultParameters";
        public const string ModelHasPhysics = "modelHasPhysics";
        public const string PhysicsSwitchedOn = "physicsSwitchedOn";
        public const string UsingLegacyPhysics = "usingLegacyPhysics";
        public const string PhysicsFPSSetting = "physicsFPSSetting";
        public const string BaseStrength = "baseStrength";
        public const string BaseWind = "baseWind";
        public const string APIPhysicsOverrideActive = "apiPhysicsOverrideActive";
        public const string APIPhysicsOverridePluginName = "apiPhysicsOverridePluginName";
        public const string PhysicsGroups = "physicsGroups";
        public const string StrengthMultiplier = "strengthMultiplier";
        public const string WindMultiplier = "windMultiplier";
        public const string ItemsInSceneCount = "itemsInSceneCount";
        public const string TotalItemsAllowedCount = "totalItemsAllowedCount";
        public const string CanLoadItemsRightNow = "canLoadItemsRightNow";
        public const string AvailableSpots = "availableSpots";
        public const string ItemInstancesInScene = "itemInstancesInScene";
        public const string FrameCount = "frameCount";
        public const string CurrentFrame = "currentFrame";
        public const string PinnedToModel = "pinnedToModel";
        public const string PinnedModelID = "pinnedModelID";
        public const string PinnedArtMeshID = "pinnedArtMeshID";
        public const string SceneName = "sceneName";
        public const string FromWorkshop = "fromWorkshop";
        public const string AvailableItemFiles = "availableItemFiles";
        public const string LoadedCount = "loadedCount";
        public const string UnloadedItems = "unloadedItems";
        public const string AnimationPlaying = "animationPlaying";
        public const string MovedItems = "movedItems";
        public const string Success = "success";
        public const string LoadedModelHadRequestedFrontLayer = "loadedModelHadRequestedFrontLayer";
        public const string LoadedModelHadRequestedBackLayer = "loadedModelHadRequestedBackLayer";
        public const string InactiveArtMeshes = "inactiveArtMeshes";
        public const string IsPinned = "isPinned";
        public const string ItemFileName = "itemFileName";
        public const string PostProcessingSupported = "postProcessingSupported";
        public const string PostProcessingActive = "postProcessingActive";
        public const string CanSendPostProcessingUpdateRequestRightNow = "canSendPostProcessingUpdateRequestRightNow";
        public const string RestrictedEffectsAllowed = "restrictedEffectsAllowed";
        public const string PresetIsActive = "presetIsActive";
        public const string ActivePreset = "activePreset";
        public const string PresetCount = "presetCount";
        public const string ActiveEffectCount = "activeEffectCount";
        public const string EffectCountBeforeFilter = "effectCountBeforeFilter";
        public const string ConfigCountBeforeFilter = "configCountBeforeFilter";
        public const string EffectCountAfterFilter = "effectCountAfterFilter";
        public const string ConfigCountAfterFilter = "configCountAfterFilter";
        public const string PostProcessingEffects = "postProcessingEffects";
        public const string InternalID = "internalID";
        public const string EnumID = "enumID";
        public const string EffectIsActive = "effectIsActive";
        public const string EffectIsRestricted = "effectIsRestricted";
        public const string ConfigEntries = "configEntries";
        public const string ActivationConfig = "activationConfig";
        public const string FloatValue = "floatValue";
        public const string FloatMin = "floatMin";
        public const string FloatMax = "floatMax";
        public const string FloatDefault = "floatDefault";
        public const string IntValue = "intValue";
        public const string IntMin = "intMin";
        public const string IntMax = "intMax";
        public const string IntDefault = "intDefault";
        public const string ColorValue = "colorValue";
        public const string ColorDefault = "colorDefault";
        public const string ColorHasAlpha = "colorHasAlpha";
        public const string BoolValue = "boolValue";
        public const string BoolDefault = "boolDefault";
        public const string StringValue = "stringValue";
        public const string StringDefault = "stringDefault";
        public const string SceneItemValue = "sceneItemValue";
        public const string SceneItemDefault = "sceneItemDefault";
        public const string PostProcessingPresets = "postProcessingPresets";
        #endregion

        #region UTF8 ReadOnlyMemory blocks

        /// <inheritdoc cref="PluginName"/>
        public static readonly ReadOnlyMemory<byte> PluginNameBytes = Encoding.GetBytes(PluginName);

        /// <inheritdoc cref="PluginDeveloper"/>
        public static readonly ReadOnlyMemory<byte> PluginDeveloperBytes = Encoding.GetBytes(PluginDeveloper);

        /// <inheritdoc cref="PluginIcon"/>
        public static readonly ReadOnlyMemory<byte> PluginIconBytes = Encoding.GetBytes(PluginIcon);

        /// <inheritdoc cref="AuthenticationToken"/>
        public static readonly ReadOnlyMemory<byte> AuthenticationTokenBytes = Encoding.GetBytes(AuthenticationToken);

        /// <inheritdoc cref="ModelID"/>
        public static readonly ReadOnlyMemory<byte> ModelIDBytes = Encoding.GetBytes(ModelID);

        /// <inheritdoc cref="TimeInSeconds"/>
        public static readonly ReadOnlyMemory<byte> TimeInSecondsBytes = Encoding.GetBytes(TimeInSeconds);

        /// <inheritdoc cref="ValuesAreRelativeToModel"/>
        public static readonly ReadOnlyMemory<byte> ValuesAreRelativeToModelBytes = Encoding.GetBytes(ValuesAreRelativeToModel);

        /// <inheritdoc cref="PositionX"/>
        public static readonly ReadOnlyMemory<byte> PositionXBytes = Encoding.GetBytes(PositionX);

        /// <inheritdoc cref="PositionY"/>
        public static readonly ReadOnlyMemory<byte> PositionYBytes = Encoding.GetBytes(PositionY);

        /// <inheritdoc cref="Rotation"/>
        public static readonly ReadOnlyMemory<byte> RotationBytes = Encoding.GetBytes(Rotation);

        /// <inheritdoc cref="Size"/>
        public static readonly ReadOnlyMemory<byte> SizeBytes = Encoding.GetBytes(Size);

        /// <inheritdoc cref="Live2DItemFileName"/>
        public static readonly ReadOnlyMemory<byte> Live2DItemFileNameBytes = Encoding.GetBytes(Live2DItemFileName);

        /// <inheritdoc cref="HotkeyID"/>
        public static readonly ReadOnlyMemory<byte> HotkeyIDBytes = Encoding.GetBytes(HotkeyID);

        /// <inheritdoc cref="ItemInstanceID"/>
        public static readonly ReadOnlyMemory<byte> ItemInstanceIDBytes = Encoding.GetBytes(ItemInstanceID);

        /// <inheritdoc cref="Details"/>
        public static readonly ReadOnlyMemory<byte> DetailsBytes = Encoding.GetBytes(Details);

        /// <inheritdoc cref="ExpressionFile"/>
        public static readonly ReadOnlyMemory<byte> ExpressionFileBytes = Encoding.GetBytes(ExpressionFile);

        /// <inheritdoc cref="FadeTime"/>
        public static readonly ReadOnlyMemory<byte> FadeTimeBytes = Encoding.GetBytes(FadeTime);

        /// <inheritdoc cref="X"/>
        public static readonly ReadOnlyMemory<byte> XBytes = Encoding.GetBytes(X);

        /// <inheritdoc cref="Y"/>
        public static readonly ReadOnlyMemory<byte> YBytes = Encoding.GetBytes(Y);

        /// <inheritdoc cref="Visualize"/>
        public static readonly ReadOnlyMemory<byte> VisualizeBytes = Encoding.GetBytes(Visualize);

        /// <inheritdoc cref="ColorTint"/>
        public static readonly ReadOnlyMemory<byte> ColorTintBytes = Encoding.GetBytes(ColorTint);

        /// <inheritdoc cref="ColorR"/>
        public static readonly ReadOnlyMemory<byte> ColorRBytes = Encoding.GetBytes(ColorR);

        /// <inheritdoc cref="ColorG"/>
        public static readonly ReadOnlyMemory<byte> ColorGBytes = Encoding.GetBytes(ColorG);

        /// <inheritdoc cref="ColorB"/>
        public static readonly ReadOnlyMemory<byte> ColorBBytes = Encoding.GetBytes(ColorB);

        /// <inheritdoc cref="ColorA"/>
        public static readonly ReadOnlyMemory<byte> ColorABytes = Encoding.GetBytes(ColorA);

        /// <inheritdoc cref="MixWithSceneLightingColor"/>
        public static readonly ReadOnlyMemory<byte> MixWithSceneLightingColorBytes = Encoding.GetBytes(MixWithSceneLightingColor);

        /// <inheritdoc cref="ArtMeshMatcher"/>
        public static readonly ReadOnlyMemory<byte> ArtMeshMatcherBytes = Encoding.GetBytes(ArtMeshMatcher);

        /// <inheritdoc cref="TintAll"/>
        public static readonly ReadOnlyMemory<byte> TintAllBytes = Encoding.GetBytes(TintAll);

        /// <inheritdoc cref="ArtMeshNumber"/>
        public static readonly ReadOnlyMemory<byte> ArtMeshNumberBytes = Encoding.GetBytes(ArtMeshNumber);

        /// <inheritdoc cref="NameExact"/>
        public static readonly ReadOnlyMemory<byte> NameExactBytes = Encoding.GetBytes(NameExact);

        /// <inheritdoc cref="NameContains"/>
        public static readonly ReadOnlyMemory<byte> NameContainsBytes = Encoding.GetBytes(NameContains);

        /// <inheritdoc cref="TagExact"/>
        public static readonly ReadOnlyMemory<byte> TagExactBytes = Encoding.GetBytes(TagExact);

        /// <inheritdoc cref="TagContains"/>
        public static readonly ReadOnlyMemory<byte> TagContainsBytes = Encoding.GetBytes(TagContains);

        /// <inheritdoc cref="ArtMeshGroupIDExact"/>
        public static readonly ReadOnlyMemory<byte> ArtMeshGroupIDExactBytes = Encoding.GetBytes(ArtMeshGroupIDExact);

        /// <inheritdoc cref="Name"/>
        public static readonly ReadOnlyMemory<byte> NameBytes = Encoding.GetBytes(Name);

        /// <inheritdoc cref="ParameterName"/>
        public static readonly ReadOnlyMemory<byte> ParameterNameBytes = Encoding.GetBytes(ParameterName);

        /// <inheritdoc cref="Explanation"/>
        public static readonly ReadOnlyMemory<byte> ExplanationBytes = Encoding.GetBytes(Explanation);

        /// <inheritdoc cref="Min"/>
        public static readonly ReadOnlyMemory<byte> MinBytes = Encoding.GetBytes(Min);

        /// <inheritdoc cref="Max"/>
        public static readonly ReadOnlyMemory<byte> MaxBytes = Encoding.GetBytes(Max);

        /// <inheritdoc cref="DefaultValue"/>
        public static readonly ReadOnlyMemory<byte> DefaultValueBytes = Encoding.GetBytes(DefaultValue);

        /// <inheritdoc cref="FaceFound"/>
        public static readonly ReadOnlyMemory<byte> FaceFoundBytes = Encoding.GetBytes(FaceFound);

        /// <inheritdoc cref="Mode"/>
        public static readonly ReadOnlyMemory<byte> ModeBytes = Encoding.GetBytes(Mode);

        /// <inheritdoc cref="ParameterValues"/>
        public static readonly ReadOnlyMemory<byte> ParameterValuesBytes = Encoding.GetBytes(ParameterValues);

        /// <inheritdoc cref="ID"/>
        public static readonly ReadOnlyMemory<byte> IDBytes = Encoding.GetBytes(ID);

        /// <inheritdoc cref="Value"/>
        public static readonly ReadOnlyMemory<byte> ValueBytes = Encoding.GetBytes(Value);

        /// <inheritdoc cref="Weight"/>
        public static readonly ReadOnlyMemory<byte> WeightBytes = Encoding.GetBytes(Weight);

        /// <inheritdoc cref="StrengthOverrides"/>
        public static readonly ReadOnlyMemory<byte> StrengthOverridesBytes = Encoding.GetBytes(StrengthOverrides);

        /// <inheritdoc cref="SetBaseValue"/>
        public static readonly ReadOnlyMemory<byte> SetBaseValueBytes = Encoding.GetBytes(SetBaseValue);

        /// <inheritdoc cref="OverrideSeconds"/>
        public static readonly ReadOnlyMemory<byte> OverrideSecondsBytes = Encoding.GetBytes(OverrideSeconds);

        /// <inheritdoc cref="WindOverrides"/>
        public static readonly ReadOnlyMemory<byte> WindOverridesBytes = Encoding.GetBytes(WindOverrides);

        /// <inheritdoc cref="SetNewConfig"/>
        public static readonly ReadOnlyMemory<byte> SetNewConfigBytes = Encoding.GetBytes(SetNewConfig);

        /// <inheritdoc cref="NDIActive"/>
        public static readonly ReadOnlyMemory<byte> NDIActiveBytes = Encoding.GetBytes(NDIActive);

        /// <inheritdoc cref="UseNDI5"/>
        public static readonly ReadOnlyMemory<byte> UseNDI5Bytes = Encoding.GetBytes(UseNDI5);

        /// <inheritdoc cref="UseCustomResolution"/>
        public static readonly ReadOnlyMemory<byte> UseCustomResolutionBytes = Encoding.GetBytes(UseCustomResolution);

        /// <inheritdoc cref="CustomWidthNDI"/>
        public static readonly ReadOnlyMemory<byte> CustomWidthNDIBytes = Encoding.GetBytes(CustomWidthNDI);

        /// <inheritdoc cref="CustomHeightNDI"/>
        public static readonly ReadOnlyMemory<byte> CustomHeightNDIBytes = Encoding.GetBytes(CustomHeightNDI);

        /// <inheritdoc cref="IncludeAvailableSpots"/>
        public static readonly ReadOnlyMemory<byte> IncludeAvailableSpotsBytes = Encoding.GetBytes(IncludeAvailableSpots);

        /// <inheritdoc cref="IncludeItemInstancesInScene"/>
        public static readonly ReadOnlyMemory<byte> IncludeItemInstancesInSceneBytes = Encoding.GetBytes(IncludeItemInstancesInScene);

        /// <inheritdoc cref="IncludeAvailableItemFiles"/>
        public static readonly ReadOnlyMemory<byte> IncludeAvailableItemFilesBytes = Encoding.GetBytes(IncludeAvailableItemFiles);

        /// <inheritdoc cref="OnlyItemsWithFileName"/>
        public static readonly ReadOnlyMemory<byte> OnlyItemsWithFileNameBytes = Encoding.GetBytes(OnlyItemsWithFileName);

        /// <inheritdoc cref="OnlyItemsWithInstanceID"/>
        public static readonly ReadOnlyMemory<byte> OnlyItemsWithInstanceIDBytes = Encoding.GetBytes(OnlyItemsWithInstanceID);

        /// <inheritdoc cref="FileName"/>
        public static readonly ReadOnlyMemory<byte> FileNameBytes = Encoding.GetBytes(FileName);

        /// <inheritdoc cref="Order"/>
        public static readonly ReadOnlyMemory<byte> OrderBytes = Encoding.GetBytes(Order);

        /// <inheritdoc cref="FailIfOrderTaken"/>
        public static readonly ReadOnlyMemory<byte> FailIfOrderTakenBytes = Encoding.GetBytes(FailIfOrderTaken);

        /// <inheritdoc cref="Smoothing"/>
        public static readonly ReadOnlyMemory<byte> SmoothingBytes = Encoding.GetBytes(Smoothing);

        /// <inheritdoc cref="Censored"/>
        public static readonly ReadOnlyMemory<byte> CensoredBytes = Encoding.GetBytes(Censored);

        /// <inheritdoc cref="Flipped"/>
        public static readonly ReadOnlyMemory<byte> FlippedBytes = Encoding.GetBytes(Flipped);

        /// <inheritdoc cref="Locked"/>
        public static readonly ReadOnlyMemory<byte> LockedBytes = Encoding.GetBytes(Locked);

        /// <inheritdoc cref="UnloadWhenPluginDisconnects"/>
        public static readonly ReadOnlyMemory<byte> UnloadWhenPluginDisconnectsBytes = Encoding.GetBytes(UnloadWhenPluginDisconnects);

        /// <inheritdoc cref="CustomDataBase64"/>
        public static readonly ReadOnlyMemory<byte> CustomDataBase64Bytes = Encoding.GetBytes(CustomDataBase64);

        /// <inheritdoc cref="CustomDataAskUserFirst"/>
        public static readonly ReadOnlyMemory<byte> CustomDataAskUserFirstBytes = Encoding.GetBytes(CustomDataAskUserFirst);

        /// <inheritdoc cref="CustomDataSkipAskingUserIfWhitelisted"/>
        public static readonly ReadOnlyMemory<byte> CustomDataSkipAskingUserIfWhitelistedBytes = Encoding.GetBytes(CustomDataSkipAskingUserIfWhitelisted);

        /// <inheritdoc cref="CustomDataAskTimer"/>
        public static readonly ReadOnlyMemory<byte> CustomDataAskTimerBytes = Encoding.GetBytes(CustomDataAskTimer);

        /// <inheritdoc cref="UnloadAllInScene"/>
        public static readonly ReadOnlyMemory<byte> UnloadAllInSceneBytes = Encoding.GetBytes(UnloadAllInScene);

        /// <inheritdoc cref="UnloadAllLoadedByThisPlugin"/>
        public static readonly ReadOnlyMemory<byte> UnloadAllLoadedByThisPluginBytes = Encoding.GetBytes(UnloadAllLoadedByThisPlugin);

        /// <inheritdoc cref="AllowUnloadingItemsLoadedByUserOrOtherPlugins"/>
        public static readonly ReadOnlyMemory<byte> AllowUnloadingItemsLoadedByUserOrOtherPluginsBytes = Encoding.GetBytes(AllowUnloadingItemsLoadedByUserOrOtherPlugins);

        /// <inheritdoc cref="InstanceIDs"/>
        public static readonly ReadOnlyMemory<byte> InstanceIDsBytes = Encoding.GetBytes(InstanceIDs);

        /// <inheritdoc cref="FileNames"/>
        public static readonly ReadOnlyMemory<byte> FileNamesBytes = Encoding.GetBytes(FileNames);

        /// <inheritdoc cref="Framerate"/>
        public static readonly ReadOnlyMemory<byte> FramerateBytes = Encoding.GetBytes(Framerate);

        /// <inheritdoc cref="Frame"/>
        public static readonly ReadOnlyMemory<byte> FrameBytes = Encoding.GetBytes(Frame);

        /// <inheritdoc cref="Brightness"/>
        public static readonly ReadOnlyMemory<byte> BrightnessBytes = Encoding.GetBytes(Brightness);

        /// <inheritdoc cref="Opacity"/>
        public static readonly ReadOnlyMemory<byte> OpacityBytes = Encoding.GetBytes(Opacity);

        /// <inheritdoc cref="SetAutoStopFrames"/>
        public static readonly ReadOnlyMemory<byte> SetAutoStopFramesBytes = Encoding.GetBytes(SetAutoStopFrames);

        /// <inheritdoc cref="AutoStopFrames"/>
        public static readonly ReadOnlyMemory<byte> AutoStopFramesBytes = Encoding.GetBytes(AutoStopFrames);

        /// <inheritdoc cref="SetAnimationPlayState"/>
        public static readonly ReadOnlyMemory<byte> SetAnimationPlayStateBytes = Encoding.GetBytes(SetAnimationPlayState);

        /// <inheritdoc cref="AnimationPlayState"/>
        public static readonly ReadOnlyMemory<byte> AnimationPlayStateBytes = Encoding.GetBytes(AnimationPlayState);

        /// <inheritdoc cref="ItemsToMove"/>
        public static readonly ReadOnlyMemory<byte> ItemsToMoveBytes = Encoding.GetBytes(ItemsToMove);

        /// <inheritdoc cref="FadeMode"/>
        public static readonly ReadOnlyMemory<byte> FadeModeBytes = Encoding.GetBytes(FadeMode);

        /// <inheritdoc cref="SetFlip"/>
        public static readonly ReadOnlyMemory<byte> SetFlipBytes = Encoding.GetBytes(SetFlip);

        /// <inheritdoc cref="Flip"/>
        public static readonly ReadOnlyMemory<byte> FlipBytes = Encoding.GetBytes(Flip);

        /// <inheritdoc cref="UserCanStop"/>
        public static readonly ReadOnlyMemory<byte> UserCanStopBytes = Encoding.GetBytes(UserCanStop);

        /// <inheritdoc cref="FrontOn"/>
        public static readonly ReadOnlyMemory<byte> FrontOnBytes = Encoding.GetBytes(FrontOn);

        /// <inheritdoc cref="BackOn"/>
        public static readonly ReadOnlyMemory<byte> BackOnBytes = Encoding.GetBytes(BackOn);

        /// <inheritdoc cref="SetSplitPoint"/>
        public static readonly ReadOnlyMemory<byte> SetSplitPointBytes = Encoding.GetBytes(SetSplitPoint);

        /// <inheritdoc cref="SetFrontOrder"/>
        public static readonly ReadOnlyMemory<byte> SetFrontOrderBytes = Encoding.GetBytes(SetFrontOrder);

        /// <inheritdoc cref="SetBackOrder"/>
        public static readonly ReadOnlyMemory<byte> SetBackOrderBytes = Encoding.GetBytes(SetBackOrder);

        /// <inheritdoc cref="SplitAt"/>
        public static readonly ReadOnlyMemory<byte> SplitAtBytes = Encoding.GetBytes(SplitAt);

        /// <inheritdoc cref="WithinModelOrderFront"/>
        public static readonly ReadOnlyMemory<byte> WithinModelOrderFrontBytes = Encoding.GetBytes(WithinModelOrderFront);

        /// <inheritdoc cref="WithinModelOrderBack"/>
        public static readonly ReadOnlyMemory<byte> WithinModelOrderBackBytes = Encoding.GetBytes(WithinModelOrderBack);

        /// <inheritdoc cref="TextOverride"/>
        public static readonly ReadOnlyMemory<byte> TextOverrideBytes = Encoding.GetBytes(TextOverride);

        /// <inheritdoc cref="HelpOverride"/>
        public static readonly ReadOnlyMemory<byte> HelpOverrideBytes = Encoding.GetBytes(HelpOverride);

        /// <inheritdoc cref="RequestedArtMeshCount"/>
        public static readonly ReadOnlyMemory<byte> RequestedArtMeshCountBytes = Encoding.GetBytes(RequestedArtMeshCount);

        /// <inheritdoc cref="ActiveArtMeshes"/>
        public static readonly ReadOnlyMemory<byte> ActiveArtMeshesBytes = Encoding.GetBytes(ActiveArtMeshes);

        /// <inheritdoc cref="Pin"/>
        public static readonly ReadOnlyMemory<byte> PinBytes = Encoding.GetBytes(Pin);

        /// <inheritdoc cref="AngleRelativeTo"/>
        public static readonly ReadOnlyMemory<byte> AngleRelativeToBytes = Encoding.GetBytes(AngleRelativeTo);

        /// <inheritdoc cref="SizeRelativeTo"/>
        public static readonly ReadOnlyMemory<byte> SizeRelativeToBytes = Encoding.GetBytes(SizeRelativeTo);

        /// <inheritdoc cref="VertexPinType"/>
        public static readonly ReadOnlyMemory<byte> VertexPinTypeBytes = Encoding.GetBytes(VertexPinType);

        /// <inheritdoc cref="PinInfo"/>
        public static readonly ReadOnlyMemory<byte> PinInfoBytes = Encoding.GetBytes(PinInfo);

        /// <inheritdoc cref="ArtMeshID"/>
        public static readonly ReadOnlyMemory<byte> ArtMeshIDBytes = Encoding.GetBytes(ArtMeshID);

        /// <inheritdoc cref="Angle"/>
        public static readonly ReadOnlyMemory<byte> AngleBytes = Encoding.GetBytes(Angle);

        /// <inheritdoc cref="VertexID1"/>
        public static readonly ReadOnlyMemory<byte> VertexID1Bytes = Encoding.GetBytes(VertexID1);

        /// <inheritdoc cref="VertexID2"/>
        public static readonly ReadOnlyMemory<byte> VertexID2Bytes = Encoding.GetBytes(VertexID2);

        /// <inheritdoc cref="VertexID3"/>
        public static readonly ReadOnlyMemory<byte> VertexID3Bytes = Encoding.GetBytes(VertexID3);

        /// <inheritdoc cref="VertexWeight1"/>
        public static readonly ReadOnlyMemory<byte> VertexWeight1Bytes = Encoding.GetBytes(VertexWeight1);

        /// <inheritdoc cref="VertexWeight2"/>
        public static readonly ReadOnlyMemory<byte> VertexWeight2Bytes = Encoding.GetBytes(VertexWeight2);

        /// <inheritdoc cref="VertexWeight3"/>
        public static readonly ReadOnlyMemory<byte> VertexWeight3Bytes = Encoding.GetBytes(VertexWeight3);

        /// <inheritdoc cref="FillPostProcessingPresetsArray"/>
        public static readonly ReadOnlyMemory<byte> FillPostProcessingPresetsArrayBytes = Encoding.GetBytes(FillPostProcessingPresetsArray);

        /// <inheritdoc cref="FillPostProcessingEffectsArray"/>
        public static readonly ReadOnlyMemory<byte> FillPostProcessingEffectsArrayBytes = Encoding.GetBytes(FillPostProcessingEffectsArray);

        /// <inheritdoc cref="EffectIDFilter"/>
        public static readonly ReadOnlyMemory<byte> EffectIDFilterBytes = Encoding.GetBytes(EffectIDFilter);

        /// <inheritdoc cref="PostProcessingOn"/>
        public static readonly ReadOnlyMemory<byte> PostProcessingOnBytes = Encoding.GetBytes(PostProcessingOn);

        /// <inheritdoc cref="SetPostProcessingPreset"/>
        public static readonly ReadOnlyMemory<byte> SetPostProcessingPresetBytes = Encoding.GetBytes(SetPostProcessingPreset);

        /// <inheritdoc cref="SetPostProcessingValues"/>
        public static readonly ReadOnlyMemory<byte> SetPostProcessingValuesBytes = Encoding.GetBytes(SetPostProcessingValues);

        /// <inheritdoc cref="PresetToSet"/>
        public static readonly ReadOnlyMemory<byte> PresetToSetBytes = Encoding.GetBytes(PresetToSet);

        /// <inheritdoc cref="PostProcessingFadeTime"/>
        public static readonly ReadOnlyMemory<byte> PostProcessingFadeTimeBytes = Encoding.GetBytes(PostProcessingFadeTime);

        /// <inheritdoc cref="SetAllOtherValuesToDefault"/>
        public static readonly ReadOnlyMemory<byte> SetAllOtherValuesToDefaultBytes = Encoding.GetBytes(SetAllOtherValuesToDefault);

        /// <inheritdoc cref="UsingRestrictedEffects"/>
        public static readonly ReadOnlyMemory<byte> UsingRestrictedEffectsBytes = Encoding.GetBytes(UsingRestrictedEffects);

        /// <inheritdoc cref="RandomizeAll"/>
        public static readonly ReadOnlyMemory<byte> RandomizeAllBytes = Encoding.GetBytes(RandomizeAll);

        /// <inheritdoc cref="RandomizeAllChaosLevel"/>
        public static readonly ReadOnlyMemory<byte> RandomizeAllChaosLevelBytes = Encoding.GetBytes(RandomizeAllChaosLevel);

        /// <inheritdoc cref="PostProcessingValues"/>
        public static readonly ReadOnlyMemory<byte> PostProcessingValuesBytes = Encoding.GetBytes(PostProcessingValues);

        /// <inheritdoc cref="ConfigID"/>
        public static readonly ReadOnlyMemory<byte> ConfigIDBytes = Encoding.GetBytes(ConfigID);

        /// <inheritdoc cref="ConfigValue"/>
        public static readonly ReadOnlyMemory<byte> ConfigValueBytes = Encoding.GetBytes(ConfigValue);

        /// <inheritdoc cref="VTubeStudioVersion"/>
        public static readonly ReadOnlyMemory<byte> VTubeStudioVersionBytes = Encoding.GetBytes(VTubeStudioVersion);

        /// <inheritdoc cref="CurrentSessionAuthenticated"/>
        public static readonly ReadOnlyMemory<byte> CurrentSessionAuthenticatedBytes = Encoding.GetBytes(CurrentSessionAuthenticated);

        /// <inheritdoc cref="Authenticated"/>
        public static readonly ReadOnlyMemory<byte> AuthenticatedBytes = Encoding.GetBytes(Authenticated);

        /// <inheritdoc cref="Reason"/>
        public static readonly ReadOnlyMemory<byte> ReasonBytes = Encoding.GetBytes(Reason);

        /// <inheritdoc cref="Uptime"/>
        public static readonly ReadOnlyMemory<byte> UptimeBytes = Encoding.GetBytes(Uptime);

        /// <inheritdoc cref="AllowedPlugins"/>
        public static readonly ReadOnlyMemory<byte> AllowedPluginsBytes = Encoding.GetBytes(AllowedPlugins);

        /// <inheritdoc cref="ConnectedPlugins"/>
        public static readonly ReadOnlyMemory<byte> ConnectedPluginsBytes = Encoding.GetBytes(ConnectedPlugins);

        /// <inheritdoc cref="StartedWithSteam"/>
        public static readonly ReadOnlyMemory<byte> StartedWithSteamBytes = Encoding.GetBytes(StartedWithSteam);

        /// <inheritdoc cref="WindowWidth"/>
        public static readonly ReadOnlyMemory<byte> WindowWidthBytes = Encoding.GetBytes(WindowWidth);

        /// <inheritdoc cref="WindowHeight"/>
        public static readonly ReadOnlyMemory<byte> WindowHeightBytes = Encoding.GetBytes(WindowHeight);

        /// <inheritdoc cref="WindowIsFullscreen"/>
        public static readonly ReadOnlyMemory<byte> WindowIsFullscreenBytes = Encoding.GetBytes(WindowIsFullscreen);

        /// <inheritdoc cref="Models"/>
        public static readonly ReadOnlyMemory<byte> ModelsBytes = Encoding.GetBytes(Models);

        /// <inheritdoc cref="Backgrounds"/>
        public static readonly ReadOnlyMemory<byte> BackgroundsBytes = Encoding.GetBytes(Backgrounds);

        /// <inheritdoc cref="Items"/>
        public static readonly ReadOnlyMemory<byte> ItemsBytes = Encoding.GetBytes(Items);

        /// <inheritdoc cref="Logs"/>
        public static readonly ReadOnlyMemory<byte> LogsBytes = Encoding.GetBytes(Logs);

        /// <inheritdoc cref="Backup"/>
        public static readonly ReadOnlyMemory<byte> BackupBytes = Encoding.GetBytes(Backup);

        /// <inheritdoc cref="ModelLoaded"/>
        public static readonly ReadOnlyMemory<byte> ModelLoadedBytes = Encoding.GetBytes(ModelLoaded);

        /// <inheritdoc cref="ModelName"/>
        public static readonly ReadOnlyMemory<byte> ModelNameBytes = Encoding.GetBytes(ModelName);

        /// <inheritdoc cref="VTSModelName"/>
        public static readonly ReadOnlyMemory<byte> VTSModelNameBytes = Encoding.GetBytes(VTSModelName);

        /// <inheritdoc cref="VTSModelIconName"/>
        public static readonly ReadOnlyMemory<byte> VTSModelIconNameBytes = Encoding.GetBytes(VTSModelIconName);

        /// <inheritdoc cref="Live2DModelName"/>
        public static readonly ReadOnlyMemory<byte> Live2DModelNameBytes = Encoding.GetBytes(Live2DModelName);

        /// <inheritdoc cref="ModelLoadTime"/>
        public static readonly ReadOnlyMemory<byte> ModelLoadTimeBytes = Encoding.GetBytes(ModelLoadTime);

        /// <inheritdoc cref="TimeSinceModelLoaded"/>
        public static readonly ReadOnlyMemory<byte> TimeSinceModelLoadedBytes = Encoding.GetBytes(TimeSinceModelLoaded);

        /// <inheritdoc cref="NumberOfLive2DParameters"/>
        public static readonly ReadOnlyMemory<byte> NumberOfLive2DParametersBytes = Encoding.GetBytes(NumberOfLive2DParameters);

        /// <inheritdoc cref="NumberOfLive2DArtmeshes"/>
        public static readonly ReadOnlyMemory<byte> NumberOfLive2DArtmeshesBytes = Encoding.GetBytes(NumberOfLive2DArtmeshes);

        /// <inheritdoc cref="HasPhysicsFile"/>
        public static readonly ReadOnlyMemory<byte> HasPhysicsFileBytes = Encoding.GetBytes(HasPhysicsFile);

        /// <inheritdoc cref="NumberOfTextures"/>
        public static readonly ReadOnlyMemory<byte> NumberOfTexturesBytes = Encoding.GetBytes(NumberOfTextures);

        /// <inheritdoc cref="TextureResolution"/>
        public static readonly ReadOnlyMemory<byte> TextureResolutionBytes = Encoding.GetBytes(TextureResolution);

        /// <inheritdoc cref="ModelPosition"/>
        public static readonly ReadOnlyMemory<byte> ModelPositionBytes = Encoding.GetBytes(ModelPosition);

        /// <inheritdoc cref="NumberOfModels"/>
        public static readonly ReadOnlyMemory<byte> NumberOfModelsBytes = Encoding.GetBytes(NumberOfModels);

        /// <inheritdoc cref="AvailableModels"/>
        public static readonly ReadOnlyMemory<byte> AvailableModelsBytes = Encoding.GetBytes(AvailableModels);

        /// <inheritdoc cref="AvailableHotkeys"/>
        public static readonly ReadOnlyMemory<byte> AvailableHotkeysBytes = Encoding.GetBytes(AvailableHotkeys);

        /// <inheritdoc cref="Type"/>
        public static readonly ReadOnlyMemory<byte> TypeBytes = Encoding.GetBytes(Type);

        /// <inheritdoc cref="Description"/>
        public static readonly ReadOnlyMemory<byte> DescriptionBytes = Encoding.GetBytes(Description);

        /// <inheritdoc cref="File"/>
        public static readonly ReadOnlyMemory<byte> FileBytes = Encoding.GetBytes(File);

        /// <inheritdoc cref="KeyCombination"/>
        public static readonly ReadOnlyMemory<byte> KeyCombinationBytes = Encoding.GetBytes(KeyCombination);

        /// <inheritdoc cref="OnScreenButtonID"/>
        public static readonly ReadOnlyMemory<byte> OnScreenButtonIDBytes = Encoding.GetBytes(OnScreenButtonID);

        /// <inheritdoc cref="Expressions"/>
        public static readonly ReadOnlyMemory<byte> ExpressionsBytes = Encoding.GetBytes(Expressions);

        /// <inheritdoc cref="DeactivateWhenKeyIsLetGo"/>
        public static readonly ReadOnlyMemory<byte> DeactivateWhenKeyIsLetGoBytes = Encoding.GetBytes(DeactivateWhenKeyIsLetGo);

        /// <inheritdoc cref="AutoDeactivateAfterSeconds"/>
        public static readonly ReadOnlyMemory<byte> AutoDeactivateAfterSecondsBytes = Encoding.GetBytes(AutoDeactivateAfterSeconds);

        /// <inheritdoc cref="SecondsRemaining"/>
        public static readonly ReadOnlyMemory<byte> SecondsRemainingBytes = Encoding.GetBytes(SecondsRemaining);

        /// <inheritdoc cref="UsedInHotkeys"/>
        public static readonly ReadOnlyMemory<byte> UsedInHotkeysBytes = Encoding.GetBytes(UsedInHotkeys);

        /// <inheritdoc cref="Parameters"/>
        public static readonly ReadOnlyMemory<byte> ParametersBytes = Encoding.GetBytes(Parameters);

        /// <inheritdoc cref="NumberOfArtMeshNames"/>
        public static readonly ReadOnlyMemory<byte> NumberOfArtMeshNamesBytes = Encoding.GetBytes(NumberOfArtMeshNames);

        /// <inheritdoc cref="NumberOfArtMeshTags"/>
        public static readonly ReadOnlyMemory<byte> NumberOfArtMeshTagsBytes = Encoding.GetBytes(NumberOfArtMeshTags);

        /// <inheritdoc cref="ArtMeshNames"/>
        public static readonly ReadOnlyMemory<byte> ArtMeshNamesBytes = Encoding.GetBytes(ArtMeshNames);

        /// <inheritdoc cref="ArtMeshTags"/>
        public static readonly ReadOnlyMemory<byte> ArtMeshTagsBytes = Encoding.GetBytes(ArtMeshTags);

        /// <inheritdoc cref="NumberOfArtMeshGroups"/>
        public static readonly ReadOnlyMemory<byte> NumberOfArtMeshGroupsBytes = Encoding.GetBytes(NumberOfArtMeshGroups);

        /// <inheritdoc cref="ArtMeshGroups"/>
        public static readonly ReadOnlyMemory<byte> ArtMeshGroupsBytes = Encoding.GetBytes(ArtMeshGroups);

        /// <inheritdoc cref="GroupID"/>
        public static readonly ReadOnlyMemory<byte> GroupIDBytes = Encoding.GetBytes(GroupID);

        /// <inheritdoc cref="GroupName"/>
        public static readonly ReadOnlyMemory<byte> GroupNameBytes = Encoding.GetBytes(GroupName);

        /// <inheritdoc cref="NumberOfArtMeshesInGroup"/>
        public static readonly ReadOnlyMemory<byte> NumberOfArtMeshesInGroupBytes = Encoding.GetBytes(NumberOfArtMeshesInGroup);

        /// <inheritdoc cref="LoadedModelID"/>
        public static readonly ReadOnlyMemory<byte> LoadedModelIDBytes = Encoding.GetBytes(LoadedModelID);

        /// <inheritdoc cref="LoadedModelName"/>
        public static readonly ReadOnlyMemory<byte> LoadedModelNameBytes = Encoding.GetBytes(LoadedModelName);

        /// <inheritdoc cref="ModelWasHit"/>
        public static readonly ReadOnlyMemory<byte> ModelWasHitBytes = Encoding.GetBytes(ModelWasHit);

        /// <inheritdoc cref="CheckedPosition"/>
        public static readonly ReadOnlyMemory<byte> CheckedPositionBytes = Encoding.GetBytes(CheckedPosition);

        /// <inheritdoc cref="WindowSize"/>
        public static readonly ReadOnlyMemory<byte> WindowSizeBytes = Encoding.GetBytes(WindowSize);

        /// <inheritdoc cref="ArtMeshHitCount"/>
        public static readonly ReadOnlyMemory<byte> ArtMeshHitCountBytes = Encoding.GetBytes(ArtMeshHitCount);

        /// <inheritdoc cref="ArtMeshHits"/>
        public static readonly ReadOnlyMemory<byte> ArtMeshHitsBytes = Encoding.GetBytes(ArtMeshHits);

        /// <inheritdoc cref="ArtMeshOrder"/>
        public static readonly ReadOnlyMemory<byte> ArtMeshOrderBytes = Encoding.GetBytes(ArtMeshOrder);

        /// <inheritdoc cref="IsMasked"/>
        public static readonly ReadOnlyMemory<byte> IsMaskedBytes = Encoding.GetBytes(IsMasked);

        /// <inheritdoc cref="HitInfo"/>
        public static readonly ReadOnlyMemory<byte> HitInfoBytes = Encoding.GetBytes(HitInfo);

        /// <inheritdoc cref="MatchedArtMeshes"/>
        public static readonly ReadOnlyMemory<byte> MatchedArtMeshesBytes = Encoding.GetBytes(MatchedArtMeshes);

        /// <inheritdoc cref="ItemsIncluded"/>
        public static readonly ReadOnlyMemory<byte> ItemsIncludedBytes = Encoding.GetBytes(ItemsIncluded);

        /// <inheritdoc cref="IsWindowCapture"/>
        public static readonly ReadOnlyMemory<byte> IsWindowCaptureBytes = Encoding.GetBytes(IsWindowCapture);

        /// <inheritdoc cref="BaseBrightness"/>
        public static readonly ReadOnlyMemory<byte> BaseBrightnessBytes = Encoding.GetBytes(BaseBrightness);

        /// <inheritdoc cref="ColorBoost"/>
        public static readonly ReadOnlyMemory<byte> ColorBoostBytes = Encoding.GetBytes(ColorBoost);

        /// <inheritdoc cref="ColorOverlayR"/>
        public static readonly ReadOnlyMemory<byte> ColorOverlayRBytes = Encoding.GetBytes(ColorOverlayR);

        /// <inheritdoc cref="ColorOverlayG"/>
        public static readonly ReadOnlyMemory<byte> ColorOverlayGBytes = Encoding.GetBytes(ColorOverlayG);

        /// <inheritdoc cref="ColorOverlayB"/>
        public static readonly ReadOnlyMemory<byte> ColorOverlayBBytes = Encoding.GetBytes(ColorOverlayB);

        /// <inheritdoc cref="ColorAvgR"/>
        public static readonly ReadOnlyMemory<byte> ColorAvgRBytes = Encoding.GetBytes(ColorAvgR);

        /// <inheritdoc cref="ColorAvgG"/>
        public static readonly ReadOnlyMemory<byte> ColorAvgGBytes = Encoding.GetBytes(ColorAvgG);

        /// <inheritdoc cref="ColorAvgB"/>
        public static readonly ReadOnlyMemory<byte> ColorAvgBBytes = Encoding.GetBytes(ColorAvgB);

        /// <inheritdoc cref="LeftCapturePart"/>
        public static readonly ReadOnlyMemory<byte> LeftCapturePartBytes = Encoding.GetBytes(LeftCapturePart);

        /// <inheritdoc cref="MiddleCapturePart"/>
        public static readonly ReadOnlyMemory<byte> MiddleCapturePartBytes = Encoding.GetBytes(MiddleCapturePart);

        /// <inheritdoc cref="RightCapturePart"/>
        public static readonly ReadOnlyMemory<byte> RightCapturePartBytes = Encoding.GetBytes(RightCapturePart);

        /// <inheritdoc cref="Found"/>
        public static readonly ReadOnlyMemory<byte> FoundBytes = Encoding.GetBytes(Found);

        /// <inheritdoc cref="CustomParameters"/>
        public static readonly ReadOnlyMemory<byte> CustomParametersBytes = Encoding.GetBytes(CustomParameters);

        /// <inheritdoc cref="AddedBy"/>
        public static readonly ReadOnlyMemory<byte> AddedByBytes = Encoding.GetBytes(AddedBy);

        /// <inheritdoc cref="DefaultParameters"/>
        public static readonly ReadOnlyMemory<byte> DefaultParametersBytes = Encoding.GetBytes(DefaultParameters);

        /// <inheritdoc cref="ModelHasPhysics"/>
        public static readonly ReadOnlyMemory<byte> ModelHasPhysicsBytes = Encoding.GetBytes(ModelHasPhysics);

        /// <inheritdoc cref="PhysicsSwitchedOn"/>
        public static readonly ReadOnlyMemory<byte> PhysicsSwitchedOnBytes = Encoding.GetBytes(PhysicsSwitchedOn);

        /// <inheritdoc cref="UsingLegacyPhysics"/>
        public static readonly ReadOnlyMemory<byte> UsingLegacyPhysicsBytes = Encoding.GetBytes(UsingLegacyPhysics);

        /// <inheritdoc cref="PhysicsFPSSetting"/>
        public static readonly ReadOnlyMemory<byte> PhysicsFPSSettingBytes = Encoding.GetBytes(PhysicsFPSSetting);

        /// <inheritdoc cref="BaseStrength"/>
        public static readonly ReadOnlyMemory<byte> BaseStrengthBytes = Encoding.GetBytes(BaseStrength);

        /// <inheritdoc cref="BaseWind"/>
        public static readonly ReadOnlyMemory<byte> BaseWindBytes = Encoding.GetBytes(BaseWind);

        /// <inheritdoc cref="APIPhysicsOverrideActive"/>
        public static readonly ReadOnlyMemory<byte> APIPhysicsOverrideActiveBytes = Encoding.GetBytes(APIPhysicsOverrideActive);

        /// <inheritdoc cref="APIPhysicsOverridePluginName"/>
        public static readonly ReadOnlyMemory<byte> APIPhysicsOverridePluginNameBytes = Encoding.GetBytes(APIPhysicsOverridePluginName);

        /// <inheritdoc cref="PhysicsGroups"/>
        public static readonly ReadOnlyMemory<byte> PhysicsGroupsBytes = Encoding.GetBytes(PhysicsGroups);

        /// <inheritdoc cref="StrengthMultiplier"/>
        public static readonly ReadOnlyMemory<byte> StrengthMultiplierBytes = Encoding.GetBytes(StrengthMultiplier);

        /// <inheritdoc cref="WindMultiplier"/>
        public static readonly ReadOnlyMemory<byte> WindMultiplierBytes = Encoding.GetBytes(WindMultiplier);

        /// <inheritdoc cref="ItemsInSceneCount"/>
        public static readonly ReadOnlyMemory<byte> ItemsInSceneCountBytes = Encoding.GetBytes(ItemsInSceneCount);

        /// <inheritdoc cref="TotalItemsAllowedCount"/>
        public static readonly ReadOnlyMemory<byte> TotalItemsAllowedCountBytes = Encoding.GetBytes(TotalItemsAllowedCount);

        /// <inheritdoc cref="CanLoadItemsRightNow"/>
        public static readonly ReadOnlyMemory<byte> CanLoadItemsRightNowBytes = Encoding.GetBytes(CanLoadItemsRightNow);

        /// <inheritdoc cref="AvailableSpots"/>
        public static readonly ReadOnlyMemory<byte> AvailableSpotsBytes = Encoding.GetBytes(AvailableSpots);

        /// <inheritdoc cref="ItemInstancesInScene"/>
        public static readonly ReadOnlyMemory<byte> ItemInstancesInSceneBytes = Encoding.GetBytes(ItemInstancesInScene);

        /// <inheritdoc cref="FrameCount"/>
        public static readonly ReadOnlyMemory<byte> FrameCountBytes = Encoding.GetBytes(FrameCount);

        /// <inheritdoc cref="CurrentFrame"/>
        public static readonly ReadOnlyMemory<byte> CurrentFrameBytes = Encoding.GetBytes(CurrentFrame);

        /// <inheritdoc cref="PinnedToModel"/>
        public static readonly ReadOnlyMemory<byte> PinnedToModelBytes = Encoding.GetBytes(PinnedToModel);

        /// <inheritdoc cref="PinnedModelID"/>
        public static readonly ReadOnlyMemory<byte> PinnedModelIDBytes = Encoding.GetBytes(PinnedModelID);

        /// <inheritdoc cref="PinnedArtMeshID"/>
        public static readonly ReadOnlyMemory<byte> PinnedArtMeshIDBytes = Encoding.GetBytes(PinnedArtMeshID);

        /// <inheritdoc cref="SceneName"/>
        public static readonly ReadOnlyMemory<byte> SceneNameBytes = Encoding.GetBytes(SceneName);

        /// <inheritdoc cref="FromWorkshop"/>
        public static readonly ReadOnlyMemory<byte> FromWorkshopBytes = Encoding.GetBytes(FromWorkshop);

        /// <inheritdoc cref="AvailableItemFiles"/>
        public static readonly ReadOnlyMemory<byte> AvailableItemFilesBytes = Encoding.GetBytes(AvailableItemFiles);

        /// <inheritdoc cref="LoadedCount"/>
        public static readonly ReadOnlyMemory<byte> LoadedCountBytes = Encoding.GetBytes(LoadedCount);

        /// <inheritdoc cref="UnloadedItems"/>
        public static readonly ReadOnlyMemory<byte> UnloadedItemsBytes = Encoding.GetBytes(UnloadedItems);

        /// <inheritdoc cref="AnimationPlaying"/>
        public static readonly ReadOnlyMemory<byte> AnimationPlayingBytes = Encoding.GetBytes(AnimationPlaying);

        /// <inheritdoc cref="MovedItems"/>
        public static readonly ReadOnlyMemory<byte> MovedItemsBytes = Encoding.GetBytes(MovedItems);

        /// <inheritdoc cref="Success"/>
        public static readonly ReadOnlyMemory<byte> SuccessBytes = Encoding.GetBytes(Success);

        /// <inheritdoc cref="LoadedModelHadRequestedFrontLayer"/>
        public static readonly ReadOnlyMemory<byte> LoadedModelHadRequestedFrontLayerBytes = Encoding.GetBytes(LoadedModelHadRequestedFrontLayer);

        /// <inheritdoc cref="LoadedModelHadRequestedBackLayer"/>
        public static readonly ReadOnlyMemory<byte> LoadedModelHadRequestedBackLayerBytes = Encoding.GetBytes(LoadedModelHadRequestedBackLayer);

        /// <inheritdoc cref="InactiveArtMeshes"/>
        public static readonly ReadOnlyMemory<byte> InactiveArtMeshesBytes = Encoding.GetBytes(InactiveArtMeshes);

        /// <inheritdoc cref="IsPinned"/>
        public static readonly ReadOnlyMemory<byte> IsPinnedBytes = Encoding.GetBytes(IsPinned);

        /// <inheritdoc cref="ItemFileName"/>
        public static readonly ReadOnlyMemory<byte> ItemFileNameBytes = Encoding.GetBytes(ItemFileName);

        /// <inheritdoc cref="PostProcessingSupported"/>
        public static readonly ReadOnlyMemory<byte> PostProcessingSupportedBytes = Encoding.GetBytes(PostProcessingSupported);

        /// <inheritdoc cref="PostProcessingActive"/>
        public static readonly ReadOnlyMemory<byte> PostProcessingActiveBytes = Encoding.GetBytes(PostProcessingActive);

        /// <inheritdoc cref="CanSendPostProcessingUpdateRequestRightNow"/>
        public static readonly ReadOnlyMemory<byte> CanSendPostProcessingUpdateRequestRightNowBytes = Encoding.GetBytes(CanSendPostProcessingUpdateRequestRightNow);

        /// <inheritdoc cref="RestrictedEffectsAllowed"/>
        public static readonly ReadOnlyMemory<byte> RestrictedEffectsAllowedBytes = Encoding.GetBytes(RestrictedEffectsAllowed);

        /// <inheritdoc cref="PresetIsActive"/>
        public static readonly ReadOnlyMemory<byte> PresetIsActiveBytes = Encoding.GetBytes(PresetIsActive);

        /// <inheritdoc cref="ActivePreset"/>
        public static readonly ReadOnlyMemory<byte> ActivePresetBytes = Encoding.GetBytes(ActivePreset);

        /// <inheritdoc cref="PresetCount"/>
        public static readonly ReadOnlyMemory<byte> PresetCountBytes = Encoding.GetBytes(PresetCount);

        /// <inheritdoc cref="ActiveEffectCount"/>
        public static readonly ReadOnlyMemory<byte> ActiveEffectCountBytes = Encoding.GetBytes(ActiveEffectCount);

        /// <inheritdoc cref="EffectCountBeforeFilter"/>
        public static readonly ReadOnlyMemory<byte> EffectCountBeforeFilterBytes = Encoding.GetBytes(EffectCountBeforeFilter);

        /// <inheritdoc cref="ConfigCountBeforeFilter"/>
        public static readonly ReadOnlyMemory<byte> ConfigCountBeforeFilterBytes = Encoding.GetBytes(ConfigCountBeforeFilter);

        /// <inheritdoc cref="EffectCountAfterFilter"/>
        public static readonly ReadOnlyMemory<byte> EffectCountAfterFilterBytes = Encoding.GetBytes(EffectCountAfterFilter);

        /// <inheritdoc cref="ConfigCountAfterFilter"/>
        public static readonly ReadOnlyMemory<byte> ConfigCountAfterFilterBytes = Encoding.GetBytes(ConfigCountAfterFilter);

        /// <inheritdoc cref="PostProcessingEffects"/>
        public static readonly ReadOnlyMemory<byte> PostProcessingEffectsBytes = Encoding.GetBytes(PostProcessingEffects);

        /// <inheritdoc cref="InternalID"/>
        public static readonly ReadOnlyMemory<byte> InternalIDBytes = Encoding.GetBytes(InternalID);

        /// <inheritdoc cref="EnumID"/>
        public static readonly ReadOnlyMemory<byte> EnumIDBytes = Encoding.GetBytes(EnumID);

        /// <inheritdoc cref="EffectIsActive"/>
        public static readonly ReadOnlyMemory<byte> EffectIsActiveBytes = Encoding.GetBytes(EffectIsActive);

        /// <inheritdoc cref="EffectIsRestricted"/>
        public static readonly ReadOnlyMemory<byte> EffectIsRestrictedBytes = Encoding.GetBytes(EffectIsRestricted);

        /// <inheritdoc cref="ConfigEntries"/>
        public static readonly ReadOnlyMemory<byte> ConfigEntriesBytes = Encoding.GetBytes(ConfigEntries);

        /// <inheritdoc cref="ActivationConfig"/>
        public static readonly ReadOnlyMemory<byte> ActivationConfigBytes = Encoding.GetBytes(ActivationConfig);

        /// <inheritdoc cref="FloatValue"/>
        public static readonly ReadOnlyMemory<byte> FloatValueBytes = Encoding.GetBytes(FloatValue);

        /// <inheritdoc cref="FloatMin"/>
        public static readonly ReadOnlyMemory<byte> FloatMinBytes = Encoding.GetBytes(FloatMin);

        /// <inheritdoc cref="FloatMax"/>
        public static readonly ReadOnlyMemory<byte> FloatMaxBytes = Encoding.GetBytes(FloatMax);

        /// <inheritdoc cref="FloatDefault"/>
        public static readonly ReadOnlyMemory<byte> FloatDefaultBytes = Encoding.GetBytes(FloatDefault);

        /// <inheritdoc cref="IntValue"/>
        public static readonly ReadOnlyMemory<byte> IntValueBytes = Encoding.GetBytes(IntValue);

        /// <inheritdoc cref="IntMin"/>
        public static readonly ReadOnlyMemory<byte> IntMinBytes = Encoding.GetBytes(IntMin);

        /// <inheritdoc cref="IntMax"/>
        public static readonly ReadOnlyMemory<byte> IntMaxBytes = Encoding.GetBytes(IntMax);

        /// <inheritdoc cref="IntDefault"/>
        public static readonly ReadOnlyMemory<byte> IntDefaultBytes = Encoding.GetBytes(IntDefault);

        /// <inheritdoc cref="ColorValue"/>
        public static readonly ReadOnlyMemory<byte> ColorValueBytes = Encoding.GetBytes(ColorValue);

        /// <inheritdoc cref="ColorDefault"/>
        public static readonly ReadOnlyMemory<byte> ColorDefaultBytes = Encoding.GetBytes(ColorDefault);

        /// <inheritdoc cref="ColorHasAlpha"/>
        public static readonly ReadOnlyMemory<byte> ColorHasAlphaBytes = Encoding.GetBytes(ColorHasAlpha);

        /// <inheritdoc cref="BoolValue"/>
        public static readonly ReadOnlyMemory<byte> BoolValueBytes = Encoding.GetBytes(BoolValue);

        /// <inheritdoc cref="BoolDefault"/>
        public static readonly ReadOnlyMemory<byte> BoolDefaultBytes = Encoding.GetBytes(BoolDefault);

        /// <inheritdoc cref="StringValue"/>
        public static readonly ReadOnlyMemory<byte> StringValueBytes = Encoding.GetBytes(StringValue);

        /// <inheritdoc cref="StringDefault"/>
        public static readonly ReadOnlyMemory<byte> StringDefaultBytes = Encoding.GetBytes(StringDefault);

        /// <inheritdoc cref="SceneItemValue"/>
        public static readonly ReadOnlyMemory<byte> SceneItemValueBytes = Encoding.GetBytes(SceneItemValue);

        /// <inheritdoc cref="SceneItemDefault"/>
        public static readonly ReadOnlyMemory<byte> SceneItemDefaultBytes = Encoding.GetBytes(SceneItemDefault);

        /// <inheritdoc cref="PostProcessingPresets"/>
        public static readonly ReadOnlyMemory<byte> PostProcessingPresetsBytes = Encoding.GetBytes(PostProcessingPresets);
        #endregion
    }
}
