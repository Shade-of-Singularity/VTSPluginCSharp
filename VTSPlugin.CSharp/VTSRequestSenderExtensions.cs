using Cysharp.Threading.Tasks;
using System.Buffers;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Windows.Controls.Ribbon;
using VTSPlugin.Pooling;
using VTSPlugin.Responses;
using VTSPlugin.SourceGen.Attributes;

namespace VTSPlugin;

//public static class Examples
//{
//    public static async UniTaskVoid Main(IVTSRequestSender sender)
//    {
//        string context = "you should play unbeatable";
//        {
//            using var response = await sender.RequestAPIState(timeout: TimeSpan.FromSeconds(30));
//            if (response.HasData)
//            {
//                Console.WriteLine($"Active: {response.Data.Active}");
//                Console.WriteLine($"CurrentSessionAuthenticated: {response.Data.CurrentSessionAuthenticated}");
//                Console.WriteLine($"VTubeStudioVersion: {response.Data.VTubeStudioVersion}");
//            }
//        }
//        {
//            sender.RequestCurrentModel(context,
//                onSuccess: static (ctx, hasData, ref readonly data) => Console.WriteLine($"Received: {data} (provided: {hasData})\r\nAlso, {ctx}."),
//                onError: static (ctx, errorID, errorMessage) => Console.WriteLine($"Errored ({errorID}) with a message: {errorMessage}\r\nAlso, {ctx}."),
//                timeout: TimeSpan.FromSeconds(30));
//        }
//        {
//            sender.RequestAvailableModelsStack(context,
//                onSuccess: static (ctx, hasData, ref readonly data) => Console.WriteLine($"Received: {data} (provided: {hasData})\r\nAlso, {ctx}."),
//                onError: static (ctx, errorID, errorMessage) => Console.WriteLine($"Errored ({errorID}) with a message: {errorMessage}\r\nAlso, {ctx}."),
//                timeout: TimeSpan.FromSeconds(30));
//        }
//        {
//            sender.RequestInputParameterList(context,
//                onSuccess: static (ctx, hasData, ref readonly data) =>
//                {
//                    Console.WriteLine($"Has data: {hasData}");
//                    Console.WriteLine($"Default: {string.Join(", ", data.DefaultParameters)} (provided: {hasData})");
//                    Console.WriteLine($"Custom: {string.Join(", ", data.CustomParameters)} (provided: {hasData})");
//                    Console.WriteLine($"Also, {ctx}.");
//                },
//                onError: static (ctx, errorID, errorMessage) => Console.WriteLine($"Errored ({errorID}) with a message: {errorMessage}\r\nAlso, {ctx}"),
//                timeout: TimeSpan.FromSeconds(30));
//        }
//    }
//}

/// <summary>
/// <see cref="IVTSRequestSender"/> testing implementation.
/// </summary>
public sealed class VTSSender : IVTSRequestSender
{
    public IVTSSocket? Socket { get; set; }
    [MemberNotNullWhen(false, nameof(Buffer))]
    [MemberNotNullWhen(false, nameof(JsonWriter))]
    private bool IsMultithreaded { get; }
    readonly Utf8JsonWriter? JsonWriter;
    readonly ArrayBufferWriter<byte>? Buffer;
    public VTSSender()
    {
        if (IsMultithreaded = VTSAPI.IsMultithreaded)
        {
            // In multi-threading, sender does not serialize, but schedules serialization to background threads.
            Buffer = null!;
            JsonWriter = null!;
        }
        else
        {
            Buffer = new(512);
            JsonWriter = new(Buffer);
        }
    }

    /// <inheritdoc/>
    public ErrorID Send<THeader>(in THeader request, IVTSResponseHandler handler, TimeSpan timeout = default)
        where THeader : struct, IEquatable<THeader>, IVTSJsonSerializableHeader, IDisposable
    {
        var socket = Socket ?? throw new InvalidOperationException($"{nameof(Socket)} was not provided to {nameof(VTSSender)}!");

        if (IsMultithreaded)
        {
            var serializer = VTSPool.Rent<VTSRequestSerializer<THeader>>();
            serializer.Socket = socket;
            serializer.Header = request;
            UniTask.Run(static (state) =>
            {
                var serializer = (VTSRequestSerializer<THeader>)state;
                try
                {
                    serializer.Serialize();
                }
                catch (Exception ex)
                {
                    VTSAPI.Logger.LogException(ex);
                }
                finally
                {
                    VTSPool.Return(serializer);
                }
            }, serializer);
            return ErrorID.None;
        }

        // Exceptions are not propagated to the caller, to allow standardizing error handling.
        try
        {
            request.SerializeStartPacket(JsonWriter, hasData: false);
            request.SerializeEndPacket(JsonWriter, hasData: false);
            socket.Send(Buffer.WrittenSpan);
        }
        catch (Exception ex)
        {
            VTSAPI.Logger.LogException(ex);
            handler.SetError(ErrorID.SerializationException, ex.Message);
            handler.InvokeAndReturn();
            return ErrorID.SerializationException;
        }
        finally
        {
            Buffer.ResetWrittenCount();
        }

        return ErrorID.None;
    }

    /// <inheritdoc/>
    public ErrorID Send<THeader, TData>(in THeader request, TData data, IVTSResponseHandler handler, TimeSpan timeout = default)
        where THeader : struct, IEquatable<THeader>, IVTSJsonSerializableHeader, IDisposable
        where TData : IEquatable<TData>, IVTSJsonSerializable, IDisposable, new()
    {
        var socket = Socket ?? throw new InvalidOperationException($"{nameof(Socket)} was not provided to {nameof(VTSSender)}!");

        if (data is null)
            throw new ArgumentNullException(nameof(data));

        if (IsMultithreaded)
        {
            var serializer = VTSPool.Rent<VTSRequestSerializer<THeader, TData>>();
            serializer.Socket = socket;
            serializer.Header = request;
            serializer.Setup(true, in data);
            UniTask.Run(static (state) =>
            {
                var serializer = (VTSRequestSerializer<THeader, TData>)state;
                try
                {
                    serializer.Serialize();
                }
                catch (Exception ex)
                {
                    VTSAPI.Logger.LogException(ex);
                }
                finally
                {
                    VTSPool.Return(serializer);
                }
            }, serializer);
            return ErrorID.None;
        }

        // Exceptions are not propagated to the caller, to allow standardizing error handling.
        try
        {
            request.SerializeStartPacket(JsonWriter, hasData: true);
            data.Serialize(JsonWriter);
            request.SerializeEndPacket(JsonWriter, hasData: true);
            socket.Send(Buffer.WrittenSpan);
        }
        catch (Exception ex)
        {
            VTSAPI.Logger.LogException(ex);
            handler.SetError(ErrorID.SerializationException, ex.Message);
            handler.InvokeAndReturn();
            return ErrorID.SerializationException;
        }
        finally
        {
            Buffer.ResetWrittenCount();
        }

        return ErrorID.None;
    }
}

/// <summary>
/// Extensions for sending requests to a remote VTube Studio.
/// </summary>
[SuppressMessage("Performance", "CA1822:Mark members as static", Justification = "extension keyword needs instance methods")]
public static partial class VTSRequestSenderExtensions
{
    extension(IVTSRequestSender sender)
    {
        #region Requests
        /// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===<![CDATA[
        /// .
        /// .                                              API State Request
        /// .
        /// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===]]>
        private static bool DeserializeAPIState(ReadOnlySpan<byte> utf8json, ref VTSStructAPIStateResponse result)
        {
            if (utf8json.Length < VTSAPI.MinimumJSONPacketDataLength)
                return false;

            result = new(utf8json);
            return true;
        }

        /// <summary>
        /// Requests API state from currently connected VTube Studio app.
        /// </summary>
        /// <remarks>
        /// API guide: <see href="https://github.com/DenchiSoft/VTubeStudio#api-details"/>
        /// </remarks>
        /// <param name="timeout">Maximum waiting time until the request times out. <see langword="default"/> is infinite timeout.</param>
        [VTSGenerateRequestAPIMethods(nameof(DeserializeAPIState), nameof(VTSStructAPIStateResponse))]
        public void RequestAPIState(IVTSResponseHandler handler, TimeSpan timeout = default)
        {
            sender.Send(VTSRequest.FromMessageType(VTSAPI.MessageTypes.APIStateRequestBytes), handler, timeout);
        }



        /*
        /// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===<![CDATA[
        /// .
        /// .                                           Authentication Request
        /// .
        /// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===]]>
        /// <summary>
        /// Requests authentication of an old session using info from provided <see cref="IVTSPlugin"/>.
        /// <para>
        /// Never times out.
        /// Returns <see cref="Response.FromFailed{T}(ErrorID)"/> if VTube Studio disconnects.
        /// See also: <see cref="ErrorID.Disconnected"/>.
        /// </para>
        /// </summary>
        /// <inheritdoc cref="RequestAuthentication(IVTSRequestManager, IVTSPlugin, IVTSTokenStorage, TimeSpan)"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public UniTask<Response<VTSAuthenticationResponse>> RequestAuthentication(
            IVTSPlugin plugin, IVTSTokenStorage storage)
        {
            return RequestAuthentication(sender, plugin.Name, plugin.Developer, storage.GetToken(plugin));
        }

        /// <summary>
        /// Requests authentication of an old session using info from provided <see cref="IVTSPlugin"/>.
        /// <para>
        /// Times out after a given <paramref name="timeout"/> duration, unless the request is satisfied.
        /// Returns <see cref="Response.FromFailed{T}(ErrorID)"/> if VTube Studio disconnects.
        /// See also: <see cref="ErrorID.Disconnected"/>.
        /// </para>
        /// </summary>
        /// <param name="plugin">Plugin into to use in authentication.</param>
        /// <param name="timeout">Maximum waiting time until the request times out.</param>
        /// <inheritdoc cref="RequestAuthentication(IVTSRequestManager, string?, string?, string?, TimeSpan)"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public UniTask<Response<VTSAuthenticationResponse>> RequestAuthentication(
            IVTSPlugin plugin, IVTSTokenStorage storage, TimeSpan timeout)
        {
            return RequestAuthentication(sender, plugin.Name, plugin.Developer, storage.GetToken(plugin), timeout);
        }

        /// <summary>
        /// Requests authentication of an old session using provided <paramref name="token"/> and plugin info.
        /// <para>
        /// Never times out.
        /// Returns <see cref="Response.FromFailed{T}(ErrorID)"/> if VTube Studio disconnects.
        /// See also: <see cref="ErrorID.Disconnected"/>.
        /// </para>
        /// </summary>
        /// <inheritdoc cref="RequestAuthentication(IVTSRequestManager, string?, string?, string?, TimeSpan)"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public UniTask<Response<VTSAuthenticationResponse>> RequestAuthentication
            (string? pluginName, string? pluginDeveloper, string? token)
        {
            return RequestAuthentication(sender, pluginName, pluginDeveloper, token, Timeout.InfiniteTimeSpan);
        }

        /// <summary>
        /// Requests authentication of an old session using provided <paramref name="token"/> and plugin info.
        /// <para>
        /// Times out after a given <paramref name="timeout"/> duration, unless the request is satisfied.
        /// Returns <see cref="Response.FromFailed{T}(ErrorID)"/> if VTube Studio disconnects.
        /// See also: <see cref="ErrorID.Disconnected"/>.
        /// </para>
        /// </summary>
        /// <remarks>
        /// API guide: <see href="https://github.com/DenchiSoft/VTubeStudio#authentication"/>
        /// </remarks>
        /// <param name="pluginName">Name of the plugin.</param>
        /// <param name="pluginDeveloper">Developer(s), who created this plugin.</param>
        /// <param name="token">Authentication token for authenticating previous sessions.</param>
        /// <param name="timeout">Maximum waiting time until the request times out.</param>
        public UniTask<Response<VTSAuthenticationResponse>> RequestAuthentication
            (string? pluginName, string? pluginDeveloper, string? token, TimeSpan timeout)
        {
            pluginName ??= IVTSPlugin.DefaultName;
            pluginDeveloper ??= IVTSPlugin.DefaultDeveloper;

            var request = VTSAuthenticationRequest.Rent();
            request.Data.PluginName = pluginName;
            request.Data.PluginDeveloper = pluginDeveloper;
            request.Data.AuthenticationToken = token;
            var task = sender.Request<VTSAuthenticationResponse>(request, timeout);
            VTSPool.Return(request);
            return task;
        }




        /// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===<![CDATA[
        /// .
        /// .                                               Token Request
        /// .
        /// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===]]>
        /// <summary>
        /// Requests new authentication token for a given <paramref name="plugin"/>.
        /// Newly generated token will be automatically stored in a provided <paramref name="storage"/>.
        /// <para>
        /// Never times out.
        /// Returns <see cref="Response.FromFailed{T}(ErrorID)"/> if VTube Studio disconnects.
        /// See also: <see cref="ErrorID.Disconnected"/>.
        /// </para>
        /// </summary>
        /// <inheritdoc cref="RequestAuthenticationToken(IVTSRequestManager, IVTSPlugin, IVTSTokenStorage, TimeSpan)"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public UniTask<Response<VTSAuthenticationTokenResponse>> RequestAuthenticationToken
            (IVTSPlugin plugin, IVTSTokenStorage storage)
        {
            return RequestAuthenticationToken(sender, plugin, storage, Timeout.InfiniteTimeSpan);
        }

        /// <summary>
        /// Requests new authentication token for a given <paramref name="plugin"/>.
        /// Newly generated token will be automatically stored in a provided <paramref name="storage"/>.
        /// <para>
        /// Times out after a given <paramref name="timeout"/> duration, unless the request is satisfied.
        /// Returns <see cref="Response.FromFailed{T}(ErrorID)"/> if VTube Studio disconnects.
        /// See also: <see cref="ErrorID.Disconnected"/>.
        /// </para>
        /// </summary>
        /// <param name="plugin">Plugin into to use in authentication.</param>
        /// <param name="timeout">Maximum waiting time until the request times out.</param>
        /// <inheritdoc cref="RequestAuthenticationToken(IVTSRequestManager, string?, string?, string?, TimeSpan)"/>
        public async UniTask<Response<VTSAuthenticationTokenResponse>> RequestAuthenticationToken
            (IVTSPlugin plugin, IVTSTokenStorage storage, TimeSpan timeout)
        {
            var result = await RequestAuthenticationToken(sender, plugin.Name, plugin.Developer, plugin.Icon, timeout);
            if (result.IsSuccessful(out var data))
                storage.SetToken(plugin, data.AuthenticationToken);
            return result;
        }

        /// <summary>
        /// Requests new authentication token using provided plugin info.
        /// <para>
        /// Never times out.
        /// Returns <see cref="Response.FromFailed{T}(ErrorID)"/> if VTube Studio disconnects.
        /// See also: <see cref="ErrorID.Disconnected"/>.
        /// </para>
        /// </summary>
        /// <inheritdoc cref="RequestAuthenticationToken(IVTSRequestManager, string?, string?, string?, TimeSpan)"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public UniTask<Response<VTSAuthenticationTokenResponse>> RequestAuthenticationToken
            (string? pluginName, string? pluginDeveloper, string? pluginBase64Icon)
        {
            return RequestAuthenticationToken(sender, pluginName, pluginDeveloper, pluginBase64Icon, Timeout.InfiniteTimeSpan);
        }

        /// <summary>
        /// Requests new authentication token using provided plugin info.
        /// <para>
        /// Times out after a given <paramref name="timeout"/> duration, unless the request is satisfied.
        /// Returns <see cref="Response.FromFailed{T}(ErrorID)"/> if VTube Studio disconnects.
        /// See also: <see cref="ErrorID.Disconnected"/>.
        /// </para>
        /// </summary>
        /// <remarks>
        /// API guide: <see href="https://github.com/DenchiSoft/VTubeStudio#authentication"/>
        /// </remarks>
        /// <param name="pluginName">Name of the plugin.</param>
        /// <param name="pluginDeveloper">Developer(s), who created this plugin.</param>
        /// <param name="pluginBase64Icon">Icon, encoded as Base64.</param>
        /// <param name="timeout">Maximum waiting time until the request times out.</param>
        public UniTask<Response<VTSAuthenticationTokenResponse>> RequestAuthenticationToken
            (string? pluginName, string? pluginDeveloper, string? pluginBase64Icon, TimeSpan timeout)
        {
            pluginName ??= IVTSPlugin.DefaultName;
            pluginDeveloper ??= IVTSPlugin.DefaultDeveloper;
            pluginBase64Icon ??= IVTSPlugin.DefaultBase64Icon;

            var request = VTSAuthenticationTokenRequest.Rent();
            request.Data.PluginName = pluginName;
            request.Data.PluginDeveloper = pluginDeveloper;
            request.Data.PluginIcon = pluginBase64Icon;
            var task = sender.Request<VTSAuthenticationTokenResponse>(request, timeout);
            VTSPool.Return(request);
            return task;
        }




        /// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===<![CDATA[
        /// .
        /// .                                          Available Models Request
        /// .
        /// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===]]>
        /// <summary>
        /// Requests a list of all available VTube Studio models.
        /// <para>
        /// Times out after a given <paramref name="timeout"/> duration, unless the request is satisfied.
        /// Returns <see cref="Response.FromFailed{T}(ErrorID)"/> if VTube Studio disconnects.
        /// See also: <see cref="ErrorID.Disconnected"/>.
        /// </para>
        /// </summary>
        /// <inheritdoc cref="RequestAvailableModels(IVTSRequestManager, TimeSpan)"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public UniTask<Response<VTSAvailableModelsResponse>> RequestAvailableModels()
        {
            return RequestAvailableModels(sender, Timeout.InfiniteTimeSpan);
        }

        /// <summary>
        /// Requests a list of all available VTube Studio models.
        /// <para>
        /// Times out after a given <paramref name="timeout"/> duration, unless the request is satisfied.
        /// Returns <see cref="Response.FromFailed{T}(ErrorID)"/> if VTube Studio disconnects.
        /// See also: <see cref="ErrorID.Disconnected"/>.
        /// </para>
        /// </summary>
        /// <remarks>
        /// API guide: https://github.com/DenchiSoft/VTubeStudio#getting-a-list-of-available-vts-models
        /// </remarks>
        /// <param name="timeout">Maximum waiting time until the request times out.</param>
        public UniTask<Response<VTSAvailableModelsResponse>> RequestAvailableModels(TimeSpan timeout)
        {
            var request = VTSAvailableModelsRequest.Rent();
            var task = sender.Request<VTSAvailableModelsResponse>(request, timeout);
            VTSPool.Return(request);
            return task;
        }*/




        /// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===<![CDATA[
        /// .
        /// .                                            Current Model Request
        /// .
        /// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===]]>
        private static bool DeserializeCurrentModel(ReadOnlySpan<byte> utf8json, ref VTSStructCurrentModelResponse result)
        {
            if (utf8json.Length < VTSAPI.MinimumJSONPacketDataLength)
                return false;

            result = new(utf8json);
            return true;
        }

        /// <summary>
        /// Requests information about currently loaded model.
        /// </summary>
        /// <remarks>
        /// API guide: <see href="https://github.com/DenchiSoft/VTubeStudio#getting-the-currently-loaded-model"/>
        /// </remarks>
        /// <param name="timeout">Maximum waiting time until the request times out. <see langword="default"/> is infinite timeout.</param>
        [VTSGenerateRequestAPIMethods(nameof(DeserializeCurrentModel), nameof(VTSStructCurrentModelResponse))]
        public void RequestCurrentModel(IVTSResponseHandler handler, TimeSpan timeout = default)
        {
            sender.Send(VTSRequest.FromMessageType(VTSAPI.MessageTypes.CurrentModelRequestBytes), handler, timeout);
        }




        /// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===<![CDATA[
        /// .
        /// .                                          Available Models Request
        /// .
        /// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===]]>
        private static bool DeserializeAvailableModels(ReadOnlySpan<byte> utf8json, ref VTSStructAvailableModelsResponse result)
        {
            if (utf8json.Length < VTSAPI.MinimumJSONPacketDataLength)
                return false;

            result = new(utf8json);
            return true;
        }

        /// <summary>
        /// Requests information about all models, available to the plugin and a user.
        /// </summary>
        /// <remarks>
        /// API guide: <see href="https://github.com/DenchiSoft/VTubeStudio#getting-a-list-of-available-vts-models"/>
        /// </remarks>
        /// <param name="timeout">Maximum waiting time until the request times out. <see langword="default"/> is infinite timeout.</param>
        [VTSGenerateRequestAPIMethods(nameof(DeserializeAvailableModels), nameof(VTSStructAvailableModelsResponse))]
        public void RequestAvailableModels(IVTSResponseHandler handler, TimeSpan timeout = default)
        {
            sender.Send(VTSRequest.FromMessageType(VTSAPI.MessageTypes.AvailableModelsRequestBytes), handler, timeout);
        }




        /// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===<![CDATA[
        /// .
        /// .                                        Input Parameter List Request
        /// .
        /// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===]]>
        private static bool DeserializeInputParameterList(ReadOnlySpan<byte> utf8json, ref VTSStructInputParameterListResponse result)
        {
            if (utf8json.Length < VTSAPI.MinimumJSONPacketDataLength)
                return false;

            result = new(utf8json);
            return true;
        }

        /// <summary>
        /// Requests information about all models, available to the plugin and a user.
        /// </summary>
        /// <remarks>
        /// API guide: <see href="https://github.com/DenchiSoft/VTubeStudio#requesting-list-of-available-tracking-parameters"/>
        /// </remarks>
        /// <param name="timeout">Maximum waiting time until the request times out. <see langword="default"/> is infinite timeout.</param>
        [VTSGenerateRequestAPIMethods(nameof(DeserializeInputParameterList), nameof(VTSStructInputParameterListResponse))]
        public void RequestInputParameterList(IVTSResponseHandler handler, TimeSpan timeout = default)
        {
            sender.Send(VTSRequest.FromMessageType(VTSAPI.MessageTypes.InputParameterListRequestBytes), handler, timeout);
        }
        #endregion

        #region Events
        /// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===<![CDATA[
        /// .
        /// .                                                 Test Event
        /// .
        /// ===     ===     ===     ===    ===  == =  -                        -  = ==  ===    ===     ===     ===     ===]]>
        private static bool DeserializeEventSubscriptionResponse(ReadOnlySpan<byte> utf8json, scoped ref result)
        {
            if (utf8json.Length < VTSAPI.MinimumJSONPacketDataLength)
                return false;

            result = new(utf8json);
            return true;
        }

        /// <summary>
        /// Requests API state from currently connected VTube Studio app.
        /// </summary>
        /// <remarks>
        /// API guide: <see href="https://github.com/DenchiSoft/VTubeStudio#api-details"/>
        /// </remarks>
        /// <param name="timeout">Maximum waiting time until the request times out. <see langword="default"/> is infinite timeout.</param>
        [VTSGenerateRequestAPIMethods(nameof(DeserializeAPIState), nameof(VTSStructAPIStateResponse))]
        public void RequestAPIState(IVTSResponseHandler handler, TimeSpan timeout = default)
        {
            sender.Send(VTSRequest.FromMessageType(VTSAPI.MessageTypes.APIStateRequestBytes), handler, timeout);
        }
        #endregion
    }
}

/// <summary>
/// Some test methods, to test how API looks like so far.
/// </summary>
//static class APITests
//{
//    static async UniTaskVoid Main()
//    {
//        IVTSPlugin plugin = null!;
//        IVTSRequestManager vts = null!;
//        IVTSTokenStorage storage = new VTSConcurrentFileTokenStorage();

//        var api = await vts.RequestAPIState();
//        if (api.IsSuccessful(out var apiData))
//        {
//            IVTSLogger.Default.LogInfo($"API state (Active: {apiData.Active}, authenticated: {apiData.CurrentSessionAuthenticated}, VTS version: {apiData.VTubeStudioVersion})");
//        }
//        else
//        {
//            IVTSLogger.Default.LogWarn($"Cannot retrieve VTube Studio API state! Error message: {api.ErrorMessage.AsUTF8String()}");
//        }

//        var token = await vts.RequestAuthenticationToken(plugin, storage);
//        if (token.IsSuccessful(out var tokenData))
//        {
//            // Note: Don't do this! Do not log access tokens to console, or any interfaces, where it can be seen by other people.
//            IVTSLogger.Default.LogInfo($"Authenticated! New authentication token: {tokenData.AuthenticationToken}");
//        }
//        else
//        {
//            IVTSLogger.Default.LogWarn($"Cannot request new token! Error message: {token.ErrorMessage.AsUTF8String()}");
//        }

//        var auth = await vts.RequestAuthentication(plugin, storage);
//        if (auth.IsSuccessful(out var authData) && authData.Authenticated)
//        {
//            if (authData.Authenticated)
//            {
//                IVTSLogger.Default.LogInfo($"Authenticated successfully!");
//            }
//            else
//            {
//                IVTSLogger.Default.LogWarn($"Authentication failed or cancelled was cancelled. Reason: {authData.Reason}");
//            }
//        }
//        else
//        {
//            IVTSLogger.Default.LogWarn($"Authentication request failed! Error message: {auth.ErrorMessage.AsUTF8String()}");
//        }

//        var models = await vts.RequestAvailableModels();
//        if (models.IsSuccessful(out var modelsData))
//        {
//            IVTSLogger.Default.LogInfo($"Models info (Amount: {modelsData.NumberOfModels}). Models:\n{string.Join("\n", modelsData.AvailableModels?.Select(static m => $"ID: {m.ModelID}, Name: {m.ModelName}, Loaded: {m.ModelLoaded}") ?? [])}");
//        }
//        else
//        {
//            IVTSLogger.Default.LogWarn($"Cannot retrieve available models from VTube Studio!");
//        }
//    }
//}