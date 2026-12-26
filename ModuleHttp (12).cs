using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;
using Contoso.Logistics.Shipments.Api.Domain;
using Microsoft.AspNetCore.Mvc;

namespace Contoso.Logistics.Shipments.Api.Infrastructure.Clients;

/// <summary>
/// Shared handling for calls to other modules: 404 = not found, 400/409/422 = the other module refused the request
/// (its problem detail becomes a business rule failure here), anything else or no answer = dependency unavailable.
/// </summary>
internal static class ModuleHttp
{
    public static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    public static async Task<HttpResponseMessage> SendAsync(string module, Func<Task<HttpResponseMessage>> send, CancellationToken cancellationToken)
    {
        try
        {
            return await send();
        }
        catch (Exception ex) when (ex is HttpRequestException or Polly.Timeout.TimeoutRejectedException
                                   || (ex is TaskCanceledException && !cancellationToken.IsCancellationRequested))
        {
            throw new DependencyUnavailableException(module, ex);
        }
    }

    public static async Task<T?> ReadAsync<T>(HttpResponseMessage response, string module, CancellationToken cancellationToken)
        where T : class
    {
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }
        await EnsureSuccessAsync(response, module, cancellationToken);
        return await response.Content.ReadFromJsonAsync<T>(Json, cancellationToken);
    }

    public static async Task EnsureSuccessAsync(HttpResponseMessage response, string module, CancellationToken cancellationToken)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }
        if (response.StatusCode is HttpStatusCode.BadRequest or HttpStatusCode.Conflict or HttpStatusCode.UnprocessableEntity)
        {
            ProblemDetails? problem = null;
            try
            {
                problem = await response.Content.ReadFromJsonAsync<ProblemDetails>(Json, cancellationToken);
            }
            catch (JsonException)
            {
                // not a problem document; fall back to the status line
            }
            throw new BusinessRuleException($"{module}: {problem?.Detail ?? problem?.Title ?? response.ReasonPhrase}");
        }
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            throw new BusinessRuleException($"{module}: the requested resource does not exist.");
        }
        throw new DependencyUnavailableException(module, (int)response.StatusCode);
    }
}
