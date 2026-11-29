using Sirb.CepBrasil.Exceptions;
using Sirb.CepBrasil.Messages;
using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading;
using System.Threading.Tasks;

namespace Sirb.CepBrasil.Services;

/// <summary>
/// Base service class providing common HTTP operations for CEP lookup services.
/// </summary>
internal abstract class BaseService(HttpClient httpClient)
{
    /// <summary>
    /// Creates a request message for the specified URL.
    /// </summary>
    /// <param name="url">The target URL for the HTTP request.</param>
    /// <returns>Configured HTTP GET request message.</returns>
    /// <exception cref="ArgumentNullException">When <paramref name="url"/> is null or empty.</exception>
    /// <exception cref="UriFormatException">When <paramref name="url"/> is not a valid URI format.</exception>
    protected static HttpRequestMessage CreateRequestMessage(string url)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(url);

        return new HttpRequestMessage(HttpMethod.Get, new Uri(url));
    }

    /// <summary>
    /// Executes an HTTP request and validates the response status code.
    /// </summary>
    /// <param name="request">The HTTP request message to send.</param>
    /// <param name="cancellationToken">Cancellation token for the operation.</param>
    /// <returns>The HTTP response message from the service.</returns>
    /// <exception cref="ServiceException">When the request returns an unsuccessful status code.</exception>
    /// <exception cref="OperationCanceledException">When the operation is cancelled.</exception>
    protected async Task<HttpResponseMessage> ExecuteRequestAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        var response = await httpClient
            .SendAsync(request, cancellationToken)
            .ConfigureAwait(false);

        if (!response.IsSuccessStatusCode)
        {
            response.Dispose();
            throw new ServiceException(CepMessages.ExceptionServiceError);
        }

        return response;
    }

    /// <summary>
    /// Deserializes the JSON content from an HTTP response into the specified type.
    /// </summary>
    /// <typeparam name="T">The type to deserialize the response content into.</typeparam>
    /// <param name="response">The HTTP response message containing JSON content.</param>
    /// <param name="cancellationToken">Cancellation token for the operation.</param>
    /// <returns>The deserialized object of type <typeparamref name="T"/>.</returns>
    /// <exception cref="ServiceException">When the response content is null, empty, or cannot be deserialized.</exception>
    /// <exception cref="OperationCanceledException">When the operation is cancelled.</exception>
    protected static async Task<T> GetResponseAsync<T>(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        var responseItem = await response.Content
            .ReadFromJsonAsync<T>(cancellationToken)
            .ConfigureAwait(false);

        if (responseItem is not null)
            return responseItem;

        var responseString = await response.Content
            .ReadAsStringAsync(cancellationToken)
            .ConfigureAwait(false);

        throw new ServiceException(GetDeserializationErrorMessage(responseString));
    }

    /// <summary>
    /// Builds the error message used when a response cannot be deserialized.
    /// </summary>
    /// <param name="responseString">Raw response content returned by the service.</param>
    /// <returns>The error message to include in the <see cref="ServiceException"/>.</returns>
    internal static string GetDeserializationErrorMessage(string responseString)
    {
        return string.IsNullOrWhiteSpace(responseString)
            ? "The service returned an empty or null response."
            : $"Failed to deserialize response: {responseString}";
    }
}
