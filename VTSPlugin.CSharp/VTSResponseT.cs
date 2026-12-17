using Cysharp.Threading.Tasks;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace VTSPlugin;

/// <summary>
/// Struct for describing a result of a <see cref="UniTask{T}"/>-based request.
/// </summary>
public readonly struct VTSResponse<T> : IDisposable where T : IDisposable
{
    /// <summary>
    /// Default successful request result without data.
    /// </summary>
    /// <remarks>
    /// Different from <see langword="default"/>,
    /// since <see cref="VTSPlugin.ErrorID"/> of 0 maps to <see cref="ErrorID.InternalServerError"/>!
    /// </remarks>
    public static VTSResponse<T> Successful
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => new(hasData: false, data: default);
    }
    /// <summary>
    /// Whether request were successful or not.
    /// </summary>
    /// <remarks>
    /// <see cref="Data"/> is not guaranteed to be set when this value is <see langword="true"/>.
    /// Use <see cref="HasData"/> instead when you need to check for both data and <see cref="IsSuccessful"/>.
    /// </remarks>
    public readonly bool IsSuccessful
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => ErrorID == ErrorID.None;
    }
    /// <summary>
    /// Whether request have failed or not.
    /// </summary>
    /// <remarks>
    /// <see cref="ErrorID"/> and likely <see cref="ErrorMessage"/> are both set when this value is <see langword="true"/>.
    /// </remarks>
    public readonly bool IsFailed
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => ErrorID != ErrorID.None;
    }
    /// <summary>
    /// Whether <see cref="Data"/> field was set or not.
    /// </summary>
    /// <remarks>
    /// This value is <see langword="true"/> only for successful requests.
    /// </remarks>
    /// Note for maintainers: in older versions, you could use <![CDATA[response.HasData(out var data)]]> to both check for data and to get it in a field.
    ///  In v1.0, after moving to stack-based processing, this will re-allocate the <see cref="Data"/>, which is potentially a struct, on stack.
    ///  Reallocation is a bit CPU-expensive, so we would like to avoid that.
    ///  Especially since the response handling happens on the UI thread.
    [MemberNotNullWhen(true, nameof(Data))]
    public readonly bool HasData { get; }
    /// <summary>
    /// <see cref="VTSPlugin.ErrorID"/> from the error message.
    /// </summary>
    public readonly ErrorID ErrorID { get; }
    /// <summary>
    /// An error message, further clarifying <see cref="ErrorID"/>, or <see langword="default"/> if request <see cref="IsSuccessful"/>.
    /// </summary>
    /// <remarks>
    /// Error messages always allocate as a string in async requests, because most of the time you want to log it.
    /// </remarks>
    public readonly string ErrorMessage { get; }
    /// <summary>
    /// Data, deserialized from the message.
    /// </summary>
    public readonly T? Data { get; }

    /// <summary>
    /// .ctor for failed a result.
    /// </summary>
    /// <param name="errorID">Error ID, describing a general reason for why the request failed.</param>
    /// <param name="errorMessage">Error message, clarifying details about failure. Can be shown to a used on UI.</param>
    public VTSResponse(ErrorID errorID, string errorMessage)
    {
        Data = default;
        HasData = false;
        ErrorID = errorID;
        ErrorMessage = errorMessage;
    }

    /// <summary>
    /// .ctor for successful a result.
    /// </summary>
    /// <param name="hasData">Whether <paramref name="data"/> should be read or not. Especially useful with value types.</param>
    /// <param name="data">Data to be returned as a result of the operation.</param>
    public VTSResponse(bool hasData, T? data)
    {
        Data = data;
        HasData = hasData && data is not null;
        ErrorID = ErrorID.None;
        ErrorMessage = string.Empty;
    }

    /// <summary>
    /// Releases all the temporary allocated data in a <see cref="Data"/> field.
    /// </summary>
    public void Dispose()
    {
        if (HasData)
            Data.Dispose();
    }
}
