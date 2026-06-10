using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Vienna.Interfaces;

namespace Vienna.Utilities;

/// <summary>
/// Implementation of IHttpClientService using HttpClient.
/// Follows Single Responsibility Principle - handles only HTTP operations.
/// </summary>
public class HttpClientService : IHttpClientService, IDisposable
{
    private readonly HttpClient _httpClient;
    private readonly ILogger _logger;
    private readonly JsonSerializerOptions _jsonOptions;

    /// <summary>
    /// Initializes a new instance of the HttpClientService class.
    /// </summary>
    public HttpClientService(ILogger logger, HttpClient? httpClient = null)
    {
        _logger = logger;
        _httpClient = httpClient ?? new HttpClient();
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };
    }

    /// <inheritdoc/>
    public async Task<TResponse> PostAsync<TRequest, TResponse>(
        string url,
        TRequest request,
        string apiKey,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var json = JsonSerializer.Serialize(request, _jsonOptions);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            using var requestMessage = new HttpRequestMessage(HttpMethod.Post, url)
            {
                Content = content
            };
            requestMessage.Headers.Add("x-api-key", apiKey);
            requestMessage.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            Console.WriteLine($"[DEBUG] HTTP POST to {url}");
            Console.WriteLine($"[DEBUG] Request Body: {json}");
            _logger.LogInformation("HTTP POST to {0}", url);
            _logger.LogInformation("Request Body: {0}", json);

            var response = await _httpClient.SendAsync(requestMessage, cancellationToken);
            
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
                _logger.LogError("HTTP {0} Error Response: {1}", null, response.StatusCode, errorContent);
            }
            
            response.EnsureSuccessStatusCode();

            var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);

            _logger.LogDebug("HTTP Response: {0}", responseContent);

            return JsonSerializer.Deserialize<TResponse>(responseContent, _jsonOptions)
                ?? throw new InvalidOperationException("Failed to deserialize response");
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError("HTTP request failed: {0}", ex, url);
            throw;
        }
    }

    /// <inheritdoc/>
    public async Task<TResponse> GetAsync<TResponse>(
        string url,
        string apiKey,
        CancellationToken cancellationToken = default)
    {
        try
        {
            using var requestMessage = new HttpRequestMessage(HttpMethod.Get, url);
            requestMessage.Headers.Add("x-api-key", apiKey);
            requestMessage.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            _logger.LogDebug("HTTP GET from {0}", url);

            var response = await _httpClient.SendAsync(requestMessage, cancellationToken);
            response.EnsureSuccessStatusCode();

            var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);

            return JsonSerializer.Deserialize<TResponse>(responseContent, _jsonOptions)
                ?? throw new InvalidOperationException("Failed to deserialize response");
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError("HTTP GET request failed: {0}", ex, url);
            throw;
        }
    }

    /// <inheritdoc/>
    public async Task<TResponse> DeleteAsync<TRequest, TResponse>(
        string url,
        TRequest request,
        string apiKey,
        CancellationToken cancellationToken = default)
    {
        try
        {
            using var httpRequest = new HttpRequestMessage(HttpMethod.Delete, url);
            httpRequest.Headers.Add("x-api-key", apiKey);
            httpRequest.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            var jsonContent = JsonSerializer.Serialize(request, _jsonOptions);
            httpRequest.Content = new StringContent(jsonContent, System.Text.Encoding.UTF8, "application/json");

            _logger.LogDebug("HTTP DELETE to {0}", url);

            var response = await _httpClient.SendAsync(httpRequest, cancellationToken);
            response.EnsureSuccessStatusCode();

            var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);

            return JsonSerializer.Deserialize<TResponse>(responseContent, _jsonOptions)
                ?? throw new InvalidOperationException("Failed to deserialize response");
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError("HTTP DELETE request failed: {0}", ex, url);
            throw;
        }
    }

    /// <inheritdoc/>
    public async Task<TResponse> UploadFileAsync<TResponse>(
        string url,
        Stream fileContent,
        string fileName,
        Dictionary<string, string>? additionalFields = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            using var content = new MultipartFormDataContent();

            var fileStreamContent = new StreamContent(fileContent);
            fileStreamContent.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
            content.Add(fileStreamContent, "file", fileName);

            if (additionalFields != null)
            {
                foreach (var field in additionalFields)
                {
                    content.Add(new StringContent(field.Value), field.Key);
                }
            }

            _logger.LogDebug("Uploading file {0} to {1}", fileName, url);

            var response = await _httpClient.PostAsync(url, content, cancellationToken);
            response.EnsureSuccessStatusCode();

            var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);

            return JsonSerializer.Deserialize<TResponse>(responseContent, _jsonOptions)
                ?? throw new InvalidOperationException("Failed to deserialize response");
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError("File upload failed: {0}", ex, fileName);
            throw;
        }
    }

    /// <summary>
    /// Disposes the HTTP client resources.
    /// </summary>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// Disposes the HTTP client resources.
    /// </summary>
    /// <param name="disposing">True if disposing managed resources.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (disposing)
        {
            _httpClient?.Dispose();
        }
    }
}
