using Cysharp.Threading.Tasks;
using System.Buffers;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using VTSPlugin.Pooling;

namespace VTSPlugin;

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
            Buffer = null;
            JsonWriter = null;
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
            handler.Invoke();
            return ErrorID.SerializationException;
        }
        finally
        {
#if NET8_0_OR_GREATER
            Buffer.ResetWrittenCount();
#else
            Buffer.Clear();
#endif
        }

        return ErrorID.None;
    }

    /// <inheritdoc/>
    public ErrorID Send<THeader, TData>(in THeader request, in TData data, IVTSResponseHandler handler, TimeSpan timeout = default)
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
            handler.Invoke();
            return ErrorID.SerializationException;
        }
        finally
        {
#if NET8_0_OR_GREATER
            Buffer.ResetWrittenCount();
#else
            Buffer.Clear();
#endif
        }

        return ErrorID.None;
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