using System.Threading;
using System.Threading.Tasks;

namespace Vienna.Interfaces;

/// <summary>
/// Abstraction for HTTP client operations (Dependency Inversion Principle).
/// </summary>
public interface IHttpClientService
{
    /// <summary>
    /// Sends a POST request with JSON content.
    /// </summary>
    /// <typeparam name="TRequest">The type of the request body.</typeparam>
    /// <typeparam name="TResponse">The type of the response.</typeparam>
    /// <param name="url">The endpoint URL.</param>
    /// <param name="request">The request body.</param>
    /// <param name="apiKey">The API key for authentication.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The deserialized response.</returns>
    Task<TResponse> PostAsync<TRequest, TResponse>(
        string url,
        TRequest request,
        string apiKey,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Sends a GET request.
    /// </summary>
    /// <typeparam name="TResponse">The type of the response.</typeparam>
    /// <param name="url">The endpoint URL.</param>
    /// <param name="apiKey">The API key for authentication.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The deserialized response.</returns>
    Task<TResponse> GetAsync<TResponse>(
        string url,
        string apiKey,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Sends a DELETE request with JSON content.
    /// </summary>
    /// <typeparam name="TRequest">The type of the request body.</typeparam>
    /// <typeparam name="TResponse">The type of the response.</typeparam>
    /// <param name="url">The endpoint URL.</param>
    /// <param name="request">The request body.</param>
    /// <param name="apiKey">The API key for authentication.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The deserialized response.</returns>
    Task<TResponse> DeleteAsync<TRequest, TResponse>(
        string url,
        TRequest request,
        string apiKey,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Uploads a file with multipart form data.
    /// </summary>
    /// <typeparam name="TResponse">The type of the response.</typeparam>
    /// <param name="url">The endpoint URL.</param>
    /// <param name="fileContent">The file content stream.</param>
    /// <param name="fileName">The file name.</param>
    /// <param name="additionalFields">Additional form fields.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The deserialized response.</returns>
    Task<TResponse> UploadFileAsync<TResponse>(
        string url,
        System.IO.Stream fileContent,
        string fileName,
        System.Collections.Generic.Dictionary<string, string>? additionalFields = null,
        CancellationToken cancellationToken = default);
}
