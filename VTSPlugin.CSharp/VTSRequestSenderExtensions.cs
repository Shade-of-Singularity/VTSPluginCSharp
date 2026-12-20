//using System.Diagnostics.CodeAnalysis;
//using System.Text.Json.Serialization;
//using VTSPlugin.Requests;
//using VTSPlugin.Responses;
//using VTSPlugin.SourceGen.Attributes;
//using VTSPlugin.Structs;

//namespace VTSPlugin;

///// <summary>
///// Extensions for sending requests to a remote VTube Studio.
///// </summary>
//[SuppressMessage("Performance", "CA1822:Mark members as static", Justification = "extension keyword needs instance methods")]
//public static partial class VTSRequestSenderExtensions
//{
//    extension(IVTSRequestSender sender)
//    {
//        #region Requests
//        /// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===<![CDATA[
//        /// .
//        /// .                                              API State Request
//        /// .
//        /// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===]]>
//        /// <summary>
//        /// Requests API state from currently connected VTube Studio app.
//        /// </summary>
//        /// <remarks>
//        /// API guide: <see href="https://github.com/DenchiSoft/VTubeStudio#api-details"/>
//        /// </remarks>
//        /// <param name="timeout">Maximum waiting time until the request times out. <see langword="default"/> is infinite timeout.</param>
//        [VTSGenerateRequestAPIMethods(nameof(VTSStructAPIStateResponse))]
//        public void RequestAPIState(IVTSResponseHandler handler, TimeSpan timeout = default)
//        {
//            sender.Send(VTSRequest.FromMessageType(VTSAPI.MessageTypes.APIStateRequestBytes), handler, timeout);
//        }




//        /// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===<![CDATA[
//        /// .
//        /// .                                           Authentication Request
//        /// .
//        /// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===]]>
//        /// <summary>
//        /// Requests authentication of an old session using info from provided <see cref="IVTSPlugin"/>.
//        /// </summary>
//        /// <remarks>
//        /// API guide: <see href="https://github.com/DenchiSoft/VTubeStudio#authentication"/>
//        /// </remarks>
//        /// <param name="timeout">Maximum waiting time until the request times out. <see langword="default"/> is infinite timeout.</param>
//        [VTSGenerateRequestAPIMethods(nameof(VTSStructAuthenticationRequest))] // TODO: Change to response struct.
//        public void RequestAuthentication(IVTSPlugin plugin, IVTSTokenStorage storage, IVTSResponseHandler handler, TimeSpan timeout = default)
//        {
//            VTSStructAuthenticationRequest request = new()
//            {
//                PluginName = plugin.Name,
//                PluginDeveloper = plugin.Developer,
//                AuthenticationToken = storage.GetToken(plugin)
//            };
//            sender.Send(VTSRequest.FromMessageType(VTSAPI.MessageTypes.AuthenticationRequestBytes), in request, handler, timeout);
//        }




//        /// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===<![CDATA[
//        /// .
//        /// .                                               Token Request
//        /// .
//        /// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===]]>
//        /// <summary>
//        /// Requests new authentication token for a given <paramref name="plugin"/>.
//        /// </summary>
//        /// <remarks>
//        /// API guide: <see href="https://github.com/DenchiSoft/VTubeStudio#authentication"/>
//        /// </remarks>
//        /// <param name="timeout">Maximum waiting time until the request times out. <see langword="default"/> is infinite timeout.</param>
//        [VTSGenerateRequestAPIMethods(nameof(VTSStructAuthenticationTokenRequest))] // TODO: Change to response struct.
//        public void RequestAuthenticationToken(IVTSPlugin plugin, IVTSResponseHandler handler, TimeSpan timeout = default)
//        {
//            VTSStructAuthenticationTokenRequest request = new()
//            {
//                PluginName = plugin.Name,
//                PluginDeveloper = plugin.Developer,
//                PluginIcon = plugin.Icon,
//            };
//            sender.Send(VTSRequest.FromMessageType(VTSAPI.MessageTypes.AuthenticationTokenRequestBytes), in request, handler, timeout);
//        }




//        /// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===<![CDATA[
//        /// .
//        /// .                                          Available Models Request
//        /// .
//        /// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===]]>
//        /// <summary>
//        /// Requests a list of all available VTube Studio models.
//        /// </summary>
//        /// <remarks>
//        /// API guide: <see href="https://github.com/DenchiSoft/VTubeStudio#getting-a-list-of-available-vts-models"/>
//        /// </remarks>
//        /// <param name="timeout">Maximum waiting time until the request times out. <see langword="default"/> is infinite timeout.</param>
//        [VTSGenerateRequestAPIMethods(nameof(VTSStructAvailableModelsResponse))]
//        public void RequestAvailableModels(IVTSResponseHandler handler, TimeSpan timeout = default)
//        {
//            sender.Send(VTSRequest.FromMessageType(VTSAPI.MessageTypes.AvailableModelsRequestBytes), handler, timeout);
//        }




//        /// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===<![CDATA[
//        /// .
//        /// .                                            Current Model Request
//        /// .
//        /// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===]]>
//        /// <summary>
//        /// Requests information about currently loaded model.
//        /// </summary>
//        /// <remarks>
//        /// API guide: <see href="https://github.com/DenchiSoft/VTubeStudio#getting-the-currently-loaded-model"/>
//        /// </remarks>
//        /// <param name="timeout">Maximum waiting time until the request times out. <see langword="default"/> is infinite timeout.</param>
//        [VTSGenerateRequestAPIMethods(nameof(VTSStructCurrentModelResponse))]
//        public void RequestCurrentModel(IVTSResponseHandler handler, TimeSpan timeout = default)
//        {
//            sender.Send(VTSRequest.FromMessageType(VTSAPI.MessageTypes.CurrentModelRequestBytes), handler, timeout);
//        }




//        /// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===<![CDATA[
//        /// .
//        /// .                                        Input Parameter List Request
//        /// .
//        /// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===]]>
//        /// <summary>
//        /// Requests information about all models, available to the plugin and a user.
//        /// </summary>
//        /// <remarks>
//        /// API guide: <see href="https://github.com/DenchiSoft/VTubeStudio#requesting-list-of-available-tracking-parameters"/>
//        /// </remarks>
//        /// <param name="timeout">Maximum waiting time until the request times out. <see langword="default"/> is infinite timeout.</param>
//        [VTSGenerateRequestAPIMethods(nameof(VTSStructInputParameterListResponse))]
//        public void RequestInputParameterList(IVTSResponseHandler handler, TimeSpan timeout = default)
//        {
//            sender.Send(VTSRequest.FromMessageType(VTSAPI.MessageTypes.InputParameterListRequestBytes), handler, timeout);
//        }




//        /// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===<![CDATA[
//        /// .
//        /// .                                        Inject Parameter Data Request
//        /// .
//        /// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===]]>
//        public void RequestInjectParameterData(
//            bool faceFound, ParameterInjectionMode mode, InputCollection<ParameterValue> parameterValues,
//            IVTSResponseHandler handler, TimeSpan timeout = default)
//        {
//            sender.Send(VTSRequest.FromMessageType(VTSAPI.MessageTypes.InjectParameterDataRequestBytes),
//                new VTSStructInjectParameterDataRequest()
//                {
//                    FaceFound = faceFound,
//                    Mode = mode,
//                    ParameterValues = parameterValues,
//                }, handler, timeout);
//        }
//        #endregion

//        #region Events
//        /// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===<![CDATA[
//        /// .
//        /// .                                                 Test Event
//        /// .
//        /// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===]]>
//        #endregion
//    }
//}
//public static class VTSSenderTests
//{
//    static IVTSRequestSender Sender = default!;
//    public static void Main()
//    {
//        PoolableBuffer<ParameterValue> buffer = default;
//        buffer.Push(new ParameterValue() { Mode = "FaceAngleX", Value = 0.5f, Weight = 1f });
//        buffer.Push(new ParameterValue() { Mode = "FaceAngleX", Value = 0.7f, Weight = 1f });
//        buffer.Push(new ParameterValue() { Mode = "FaceAngleX", Value = 0.25f });
//        Sender.RequestInjectParameterData(true, "set", buffer.ToInput(), null!);
//    }
//}

//public struct ParameterValue()
//{
//    [JsonPropertyName("id")] public string? ID { get; set; }
//    [JsonPropertyName("value")] public float Value { get; set; }
//    [JsonPropertyName("weight")] public float Weight { get; set; } = 1f;
//}

///// <summary>
///// Some test methods, to test how API looks like so far.
///// </summary>
////static class APITests
////{
////    static async UniTaskVoid Main()
////    {
////        IVTSPlugin plugin = null!;
////        IVTSRequestManager vts = null!;
////        IVTSTokenStorage storage = new VTSConcurrentFileTokenStorage();

////        var api = await vts.RequestAPIState();
////        if (api.IsSuccessful(out var apiData))
////        {
////            IVTSLogger.Default.LogInfo($"API state (Active: {apiData.Active}, authenticated: {apiData.CurrentSessionAuthenticated}, VTS version: {apiData.VTubeStudioVersion})");
////        }
////        else
////        {
////            IVTSLogger.Default.LogWarn($"Cannot retrieve VTube Studio API state! Error message: {api.ErrorMessage.AsUTF8String()}");
////        }

////        var token = await vts.RequestAuthenticationToken(plugin, storage);
////        if (token.IsSuccessful(out var tokenData))
////        {
////            // Note: Don't do this! Do not log access tokens to console, or any interfaces, where it can be seen by other people.
////            IVTSLogger.Default.LogInfo($"Authenticated! New authentication token: {tokenData.AuthenticationToken}");
////        }
////        else
////        {
////            IVTSLogger.Default.LogWarn($"Cannot request new token! Error message: {token.ErrorMessage.AsUTF8String()}");
////        }

////        var auth = await vts.RequestAuthentication(plugin, storage);
////        if (auth.IsSuccessful(out var authData) && authData.Authenticated)
////        {
////            if (authData.Authenticated)
////            {
////                IVTSLogger.Default.LogInfo($"Authenticated successfully!");
////            }
////            else
////            {
////                IVTSLogger.Default.LogWarn($"Authentication failed or cancelled was cancelled. Reason: {authData.Reason}");
////            }
////        }
////        else
////        {
////            IVTSLogger.Default.LogWarn($"Authentication request failed! Error message: {auth.ErrorMessage.AsUTF8String()}");
////        }

////        var models = await vts.RequestAvailableModels();
////        if (models.IsSuccessful(out var modelsData))
////        {
////            IVTSLogger.Default.LogInfo($"Models info (Amount: {modelsData.NumberOfModels}). Models:\n{string.Join("\n", modelsData.AvailableModels?.Select(static m => $"ID: {m.ModelID}, Name: {m.ModelName}, Loaded: {m.ModelLoaded}") ?? [])}");
////        }
////        else
////        {
////            IVTSLogger.Default.LogWarn($"Cannot retrieve available models from VTube Studio!");
////        }
////    }
////}