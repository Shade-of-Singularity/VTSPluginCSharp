using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace VTSPlugin;

static partial class VTSAPI
{
    /// <summary>
    /// Collection of all message types, with UTF8 pre-encoded variation for each of them.
    /// </summary>
    [SuppressMessage("Design", "CA1034:Nested types should not be visible", Justification = "Allows for better API categorization")]
    public static class MessageTypes
    {
        /// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===<![CDATA[
        /// .
        /// .                                           Mandatory and Frequent
        /// .
        /// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===]]>
        /// <summary>
        /// Special message type for API errors.
        /// </summary>
        public const string APIError = "APIError";

        /// <summary>
        /// Message type for subscribing and unsubscribing from specific events.
        /// </summary>
        public const string EventSubscriptionRequest = "EventSubscriptionRequest";

        // Respective read-only memory.
        /// <inheritdoc cref="APIError"/>
        public static readonly ReadOnlyMemory<byte> APIErrorBytes = Encoding.GetBytes(APIError);

        /// <inheritdoc cref="EventSubscriptionRequest"/>
        public static readonly ReadOnlyMemory<byte> EventSubscriptionRequestBytes = Encoding.GetBytes(EventSubscriptionRequest);



        /// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===<![CDATA[
        /// .
        /// .                                                   Common
        /// .
        /// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===]]>
        #region Common Property Names
        public const string APIStateRequest = "APIStateRequest";
        public const string AuthenticationTokenRequest = "AuthenticationTokenRequest";
        public const string AuthenticationRequest = "AuthenticationRequest";
        public const string StatisticsRequest = "StatisticsRequest";
        public const string VTSFolderInfoRequest = "VTSFolderInfoRequest";
        public const string CurrentModelRequest = "CurrentModelRequest";
        public const string AvailableModelsRequest = "AvailableModelsRequest";
        public const string ModelLoadRequest = "ModelLoadRequest";
        public const string MoveModelRequest = "MoveModelRequest";
        public const string HotkeysInCurrentModelRequest = "HotkeysInCurrentModelRequest";
        public const string HotkeyTriggerRequest = "HotkeyTriggerRequest";
        public const string ExpressionStateRequest = "ExpressionStateRequest";
        public const string ExpressionActivationRequest = "ExpressionActivationRequest";
        public const string ArtMeshListRequest = "ArtMeshListRequest";
        public const string ArtMeshAtPositionRequest = "ArtMeshAtPositionRequest";
        public const string ColorTintRequest = "ColorTintRequest";
        public const string SceneColorOverlayInfoRequest = "SceneColorOverlayInfoRequest";
        public const string FaceFoundRequest = "FaceFoundRequest";
        public const string InputParameterListRequest = "InputParameterListRequest";
        public const string ParameterValueRequest = "ParameterValueRequest";
        public const string Live2DParameterListRequest = "Live2DParameterListRequest";
        public const string ParameterCreationRequest = "ParameterCreationRequest";
        public const string ParameterDeletionRequest = "ParameterDeletionRequest";
        public const string InjectParameterDataRequest = "InjectParameterDataRequest";
        public const string GetCurrentModelPhysicsRequest = "GetCurrentModelPhysicsRequest";
        public const string SetCurrentModelPhysicsRequest = "SetCurrentModelPhysicsRequest";
        public const string NDIConfigRequest = "NDIConfigRequest";
        public const string ItemListRequest = "ItemListRequest";
        public const string ItemLoadRequest = "ItemLoadRequest";
        public const string ItemUnloadRequest = "ItemUnloadRequest";
        public const string ItemAnimationControlRequest = "ItemAnimationControlRequest";
        public const string ItemMoveRequest = "ItemMoveRequest";
        public const string ItemSortRequest = "ItemSortRequest";
        public const string ArtMeshSelectionRequest = "ArtMeshSelectionRequest";
        public const string ItemPinRequest = "ItemPinRequest";
        public const string PostProcessingListRequest = "PostProcessingListRequest";
        public const string PostProcessingUpdateRequest = "PostProcessingUpdateRequest";
        public const string APIStateResponse = "APIStateResponse";
        public const string AuthenticationTokenResponse = "AuthenticationTokenResponse";
        public const string AuthenticationResponse = "AuthenticationResponse";
        public const string StatisticsResponse = "StatisticsResponse";
        public const string VTSFolderInfoResponse = "VTSFolderInfoResponse";
        public const string CurrentModelResponse = "CurrentModelResponse";
        public const string AvailableModelsResponse = "AvailableModelsResponse";
        public const string ModelLoadResponse = "ModelLoadResponse";
        public const string MoveModelResponse = "MoveModelResponse";
        public const string HotkeysInCurrentModelResponse = "HotkeysInCurrentModelResponse";
        public const string HotkeyTriggerResponse = "HotkeyTriggerResponse";
        public const string ExpressionStateResponse = "ExpressionStateResponse";
        public const string ExpressionActivationResponse = "ExpressionActivationResponse";
        public const string ArtMeshListResponse = "ArtMeshListResponse";
        public const string ArtMeshAtPositionResponse = "ArtMeshAtPositionResponse";
        public const string ColorTintResponse = "ColorTintResponse";
        public const string SceneColorOverlayInfoResponse = "SceneColorOverlayInfoResponse";
        public const string FaceFoundResponse = "FaceFoundResponse";
        public const string InputParameterListResponse = "InputParameterListResponse";
        public const string ParameterValueResponse = "ParameterValueResponse";
        public const string Live2DParameterListResponse = "Live2DParameterListResponse";
        public const string ParameterCreationResponse = "ParameterCreationResponse";
        public const string ParameterDeletionResponse = "ParameterDeletionResponse";
        public const string InjectParameterDataResponse = "InjectParameterDataResponse";
        public const string GetCurrentModelPhysicsResponse = "GetCurrentModelPhysicsResponse";
        public const string SetCurrentModelPhysicsResponse = "SetCurrentModelPhysicsResponse";
        public const string NDIConfigResponse = "NDIConfigResponse";
        public const string ItemListResponse = "ItemListResponse";
        public const string ItemLoadResponse = "ItemLoadResponse";
        public const string ItemUnloadResponse = "ItemUnloadResponse";
        public const string ItemAnimationControlResponse = "ItemAnimationControlResponse";
        public const string ItemMoveResponse = "ItemMoveResponse";
        public const string ItemSortResponse = "ItemSortResponse";
        public const string ArtMeshSelectionResponse = "ArtMeshSelectionResponse";
        public const string ItemPinResponse = "ItemPinResponse";
        public const string PostProcessingListResponse = "PostProcessingListResponse";
        public const string PostProcessingUpdateResponse = "PostProcessingUpdateResponse";
        #endregion

        #region UTF8 ReadOnlyMemory blocks

        /// <inheritdoc cref="APIStateRequest"/>
        public static readonly ReadOnlyMemory<byte> APIStateRequestBytes = Encoding.GetBytes(APIStateRequest);

        /// <inheritdoc cref="AuthenticationTokenRequest"/>
        public static readonly ReadOnlyMemory<byte> AuthenticationTokenRequestBytes = Encoding.GetBytes(AuthenticationTokenRequest);

        /// <inheritdoc cref="AuthenticationRequest"/>
        public static readonly ReadOnlyMemory<byte> AuthenticationRequestBytes = Encoding.GetBytes(AuthenticationRequest);

        /// <inheritdoc cref="StatisticsRequest"/>
        public static readonly ReadOnlyMemory<byte> StatisticsRequestBytes = Encoding.GetBytes(StatisticsRequest);

        /// <inheritdoc cref="VTSFolderInfoRequest"/>
        public static readonly ReadOnlyMemory<byte> VTSFolderInfoRequestBytes = Encoding.GetBytes(VTSFolderInfoRequest);

        /// <inheritdoc cref="CurrentModelRequest"/>
        public static readonly ReadOnlyMemory<byte> CurrentModelRequestBytes = Encoding.GetBytes(CurrentModelRequest);

        /// <inheritdoc cref="AvailableModelsRequest"/>
        public static readonly ReadOnlyMemory<byte> AvailableModelsRequestBytes = Encoding.GetBytes(AvailableModelsRequest);

        /// <inheritdoc cref="ModelLoadRequest"/>
        public static readonly ReadOnlyMemory<byte> ModelLoadRequestBytes = Encoding.GetBytes(ModelLoadRequest);

        /// <inheritdoc cref="MoveModelRequest"/>
        public static readonly ReadOnlyMemory<byte> MoveModelRequestBytes = Encoding.GetBytes(MoveModelRequest);

        /// <inheritdoc cref="HotkeysInCurrentModelRequest"/>
        public static readonly ReadOnlyMemory<byte> HotkeysInCurrentModelRequestBytes = Encoding.GetBytes(HotkeysInCurrentModelRequest);

        /// <inheritdoc cref="HotkeyTriggerRequest"/>
        public static readonly ReadOnlyMemory<byte> HotkeyTriggerRequestBytes = Encoding.GetBytes(HotkeyTriggerRequest);

        /// <inheritdoc cref="ExpressionStateRequest"/>
        public static readonly ReadOnlyMemory<byte> ExpressionStateRequestBytes = Encoding.GetBytes(ExpressionStateRequest);

        /// <inheritdoc cref="ExpressionActivationRequest"/>
        public static readonly ReadOnlyMemory<byte> ExpressionActivationRequestBytes = Encoding.GetBytes(ExpressionActivationRequest);

        /// <inheritdoc cref="ArtMeshListRequest"/>
        public static readonly ReadOnlyMemory<byte> ArtMeshListRequestBytes = Encoding.GetBytes(ArtMeshListRequest);

        /// <inheritdoc cref="ArtMeshAtPositionRequest"/>
        public static readonly ReadOnlyMemory<byte> ArtMeshAtPositionRequestBytes = Encoding.GetBytes(ArtMeshAtPositionRequest);

        /// <inheritdoc cref="ColorTintRequest"/>
        public static readonly ReadOnlyMemory<byte> ColorTintRequestBytes = Encoding.GetBytes(ColorTintRequest);

        /// <inheritdoc cref="SceneColorOverlayInfoRequest"/>
        public static readonly ReadOnlyMemory<byte> SceneColorOverlayInfoRequestBytes = Encoding.GetBytes(SceneColorOverlayInfoRequest);

        /// <inheritdoc cref="FaceFoundRequest"/>
        public static readonly ReadOnlyMemory<byte> FaceFoundRequestBytes = Encoding.GetBytes(FaceFoundRequest);

        /// <inheritdoc cref="InputParameterListRequest"/>
        public static readonly ReadOnlyMemory<byte> InputParameterListRequestBytes = Encoding.GetBytes(InputParameterListRequest);

        /// <inheritdoc cref="ParameterValueRequest"/>
        public static readonly ReadOnlyMemory<byte> ParameterValueRequestBytes = Encoding.GetBytes(ParameterValueRequest);

        /// <inheritdoc cref="Live2DParameterListRequest"/>
        public static readonly ReadOnlyMemory<byte> Live2DParameterListRequestBytes = Encoding.GetBytes(Live2DParameterListRequest);

        /// <inheritdoc cref="ParameterCreationRequest"/>
        public static readonly ReadOnlyMemory<byte> ParameterCreationRequestBytes = Encoding.GetBytes(ParameterCreationRequest);

        /// <inheritdoc cref="ParameterDeletionRequest"/>
        public static readonly ReadOnlyMemory<byte> ParameterDeletionRequestBytes = Encoding.GetBytes(ParameterDeletionRequest);

        /// <inheritdoc cref="InjectParameterDataRequest"/>
        public static readonly ReadOnlyMemory<byte> InjectParameterDataRequestBytes = Encoding.GetBytes(InjectParameterDataRequest);

        /// <inheritdoc cref="GetCurrentModelPhysicsRequest"/>
        public static readonly ReadOnlyMemory<byte> GetCurrentModelPhysicsRequestBytes = Encoding.GetBytes(GetCurrentModelPhysicsRequest);

        /// <inheritdoc cref="SetCurrentModelPhysicsRequest"/>
        public static readonly ReadOnlyMemory<byte> SetCurrentModelPhysicsRequestBytes = Encoding.GetBytes(SetCurrentModelPhysicsRequest);

        /// <inheritdoc cref="NDIConfigRequest"/>
        public static readonly ReadOnlyMemory<byte> NDIConfigRequestBytes = Encoding.GetBytes(NDIConfigRequest);

        /// <inheritdoc cref="ItemListRequest"/>
        public static readonly ReadOnlyMemory<byte> ItemListRequestBytes = Encoding.GetBytes(ItemListRequest);

        /// <inheritdoc cref="ItemLoadRequest"/>
        public static readonly ReadOnlyMemory<byte> ItemLoadRequestBytes = Encoding.GetBytes(ItemLoadRequest);

        /// <inheritdoc cref="ItemUnloadRequest"/>
        public static readonly ReadOnlyMemory<byte> ItemUnloadRequestBytes = Encoding.GetBytes(ItemUnloadRequest);

        /// <inheritdoc cref="ItemAnimationControlRequest"/>
        public static readonly ReadOnlyMemory<byte> ItemAnimationControlRequestBytes = Encoding.GetBytes(ItemAnimationControlRequest);

        /// <inheritdoc cref="ItemMoveRequest"/>
        public static readonly ReadOnlyMemory<byte> ItemMoveRequestBytes = Encoding.GetBytes(ItemMoveRequest);

        /// <inheritdoc cref="ItemSortRequest"/>
        public static readonly ReadOnlyMemory<byte> ItemSortRequestBytes = Encoding.GetBytes(ItemSortRequest);

        /// <inheritdoc cref="ArtMeshSelectionRequest"/>
        public static readonly ReadOnlyMemory<byte> ArtMeshSelectionRequestBytes = Encoding.GetBytes(ArtMeshSelectionRequest);

        /// <inheritdoc cref="ItemPinRequest"/>
        public static readonly ReadOnlyMemory<byte> ItemPinRequestBytes = Encoding.GetBytes(ItemPinRequest);

        /// <inheritdoc cref="PostProcessingListRequest"/>
        public static readonly ReadOnlyMemory<byte> PostProcessingListRequestBytes = Encoding.GetBytes(PostProcessingListRequest);

        /// <inheritdoc cref="PostProcessingUpdateRequest"/>
        public static readonly ReadOnlyMemory<byte> PostProcessingUpdateRequestBytes = Encoding.GetBytes(PostProcessingUpdateRequest);

        /// <inheritdoc cref="APIStateResponse"/>
        public static readonly ReadOnlyMemory<byte> APIStateResponseBytes = Encoding.GetBytes(APIStateResponse);

        /// <inheritdoc cref="AuthenticationTokenResponse"/>
        public static readonly ReadOnlyMemory<byte> AuthenticationTokenResponseBytes = Encoding.GetBytes(AuthenticationTokenResponse);

        /// <inheritdoc cref="AuthenticationResponse"/>
        public static readonly ReadOnlyMemory<byte> AuthenticationResponseBytes = Encoding.GetBytes(AuthenticationResponse);

        /// <inheritdoc cref="StatisticsResponse"/>
        public static readonly ReadOnlyMemory<byte> StatisticsResponseBytes = Encoding.GetBytes(StatisticsResponse);

        /// <inheritdoc cref="VTSFolderInfoResponse"/>
        public static readonly ReadOnlyMemory<byte> VTSFolderInfoResponseBytes = Encoding.GetBytes(VTSFolderInfoResponse);

        /// <inheritdoc cref="CurrentModelResponse"/>
        public static readonly ReadOnlyMemory<byte> CurrentModelResponseBytes = Encoding.GetBytes(CurrentModelResponse);

        /// <inheritdoc cref="AvailableModelsResponse"/>
        public static readonly ReadOnlyMemory<byte> AvailableModelsResponseBytes = Encoding.GetBytes(AvailableModelsResponse);

        /// <inheritdoc cref="ModelLoadResponse"/>
        public static readonly ReadOnlyMemory<byte> ModelLoadResponseBytes = Encoding.GetBytes(ModelLoadResponse);

        /// <inheritdoc cref="MoveModelResponse"/>
        public static readonly ReadOnlyMemory<byte> MoveModelResponseBytes = Encoding.GetBytes(MoveModelResponse);

        /// <inheritdoc cref="HotkeysInCurrentModelResponse"/>
        public static readonly ReadOnlyMemory<byte> HotkeysInCurrentModelResponseBytes = Encoding.GetBytes(HotkeysInCurrentModelResponse);

        /// <inheritdoc cref="HotkeyTriggerResponse"/>
        public static readonly ReadOnlyMemory<byte> HotkeyTriggerResponseBytes = Encoding.GetBytes(HotkeyTriggerResponse);

        /// <inheritdoc cref="ExpressionStateResponse"/>
        public static readonly ReadOnlyMemory<byte> ExpressionStateResponseBytes = Encoding.GetBytes(ExpressionStateResponse);

        /// <inheritdoc cref="ExpressionActivationResponse"/>
        public static readonly ReadOnlyMemory<byte> ExpressionActivationResponseBytes = Encoding.GetBytes(ExpressionActivationResponse);

        /// <inheritdoc cref="ArtMeshListResponse"/>
        public static readonly ReadOnlyMemory<byte> ArtMeshListResponseBytes = Encoding.GetBytes(ArtMeshListResponse);

        /// <inheritdoc cref="ArtMeshAtPositionResponse"/>
        public static readonly ReadOnlyMemory<byte> ArtMeshAtPositionResponseBytes = Encoding.GetBytes(ArtMeshAtPositionResponse);

        /// <inheritdoc cref="ColorTintResponse"/>
        public static readonly ReadOnlyMemory<byte> ColorTintResponseBytes = Encoding.GetBytes(ColorTintResponse);

        /// <inheritdoc cref="SceneColorOverlayInfoResponse"/>
        public static readonly ReadOnlyMemory<byte> SceneColorOverlayInfoResponseBytes = Encoding.GetBytes(SceneColorOverlayInfoResponse);

        /// <inheritdoc cref="FaceFoundResponse"/>
        public static readonly ReadOnlyMemory<byte> FaceFoundResponseBytes = Encoding.GetBytes(FaceFoundResponse);

        /// <inheritdoc cref="InputParameterListResponse"/>
        public static readonly ReadOnlyMemory<byte> InputParameterListResponseBytes = Encoding.GetBytes(InputParameterListResponse);

        /// <inheritdoc cref="ParameterValueResponse"/>
        public static readonly ReadOnlyMemory<byte> ParameterValueResponseBytes = Encoding.GetBytes(ParameterValueResponse);

        /// <inheritdoc cref="Live2DParameterListResponse"/>
        public static readonly ReadOnlyMemory<byte> Live2DParameterListResponseBytes = Encoding.GetBytes(Live2DParameterListResponse);

        /// <inheritdoc cref="ParameterCreationResponse"/>
        public static readonly ReadOnlyMemory<byte> ParameterCreationResponseBytes = Encoding.GetBytes(ParameterCreationResponse);

        /// <inheritdoc cref="ParameterDeletionResponse"/>
        public static readonly ReadOnlyMemory<byte> ParameterDeletionResponseBytes = Encoding.GetBytes(ParameterDeletionResponse);

        /// <inheritdoc cref="InjectParameterDataResponse"/>
        public static readonly ReadOnlyMemory<byte> InjectParameterDataResponseBytes = Encoding.GetBytes(InjectParameterDataResponse);

        /// <inheritdoc cref="GetCurrentModelPhysicsResponse"/>
        public static readonly ReadOnlyMemory<byte> GetCurrentModelPhysicsResponseBytes = Encoding.GetBytes(GetCurrentModelPhysicsResponse);

        /// <inheritdoc cref="SetCurrentModelPhysicsResponse"/>
        public static readonly ReadOnlyMemory<byte> SetCurrentModelPhysicsResponseBytes = Encoding.GetBytes(SetCurrentModelPhysicsResponse);

        /// <inheritdoc cref="NDIConfigResponse"/>
        public static readonly ReadOnlyMemory<byte> NDIConfigResponseBytes = Encoding.GetBytes(NDIConfigResponse);

        /// <inheritdoc cref="ItemListResponse"/>
        public static readonly ReadOnlyMemory<byte> ItemListResponseBytes = Encoding.GetBytes(ItemListResponse);

        /// <inheritdoc cref="ItemLoadResponse"/>
        public static readonly ReadOnlyMemory<byte> ItemLoadResponseBytes = Encoding.GetBytes(ItemLoadResponse);

        /// <inheritdoc cref="ItemUnloadResponse"/>
        public static readonly ReadOnlyMemory<byte> ItemUnloadResponseBytes = Encoding.GetBytes(ItemUnloadResponse);

        /// <inheritdoc cref="ItemAnimationControlResponse"/>
        public static readonly ReadOnlyMemory<byte> ItemAnimationControlResponseBytes = Encoding.GetBytes(ItemAnimationControlResponse);

        /// <inheritdoc cref="ItemMoveResponse"/>
        public static readonly ReadOnlyMemory<byte> ItemMoveResponseBytes = Encoding.GetBytes(ItemMoveResponse);

        /// <inheritdoc cref="ItemSortResponse"/>
        public static readonly ReadOnlyMemory<byte> ItemSortResponseBytes = Encoding.GetBytes(ItemSortResponse);

        /// <inheritdoc cref="ArtMeshSelectionResponse"/>
        public static readonly ReadOnlyMemory<byte> ArtMeshSelectionResponseBytes = Encoding.GetBytes(ArtMeshSelectionResponse);

        /// <inheritdoc cref="ItemPinResponse"/>
        public static readonly ReadOnlyMemory<byte> ItemPinResponseBytes = Encoding.GetBytes(ItemPinResponse);

        /// <inheritdoc cref="PostProcessingListResponse"/>
        public static readonly ReadOnlyMemory<byte> PostProcessingListResponseBytes = Encoding.GetBytes(PostProcessingListResponse);

        /// <inheritdoc cref="PostProcessingUpdateResponse"/>
        public static readonly ReadOnlyMemory<byte> PostProcessingUpdateResponseBytes = Encoding.GetBytes(PostProcessingUpdateResponse);
        #endregion
    }
}
