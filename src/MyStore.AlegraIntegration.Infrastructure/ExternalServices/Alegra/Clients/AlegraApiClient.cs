using System.Net.Http.Headers;
using System.Text;
using Microsoft.Extensions.Options;
using MyStore.AlegraIntegration.Application.Interfaces.External.Alegra;
using MyStore.AlegraIntegration.Infrastructure.ExternalServices.Alegra.Options;

namespace MyStore.AlegraIntegration.Infrastructure.ExternalServices.Alegra.Clients;

public sealed class AlegraApiClient : IAlegraApiClient
{
    private readonly HttpClient _httpClient;
    private readonly AlegraOptions _options;

    public AlegraApiClient(HttpClient httpClient, IOptions<AlegraOptions> options)
    {
        _httpClient = httpClient;
        _options = options.Value;

        _httpClient.BaseAddress = new Uri(_options.BaseUrl);

        var credentials = $"{_options.Email}:{_options.ApiToken}";
        var credentialsBytes = Encoding.UTF8.GetBytes(credentials);
        var credentialsBase64 = Convert.ToBase64String(credentialsBytes);

        _httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Basic", credentialsBase64);
    }

    public async Task<string> GetAsync(string relativePath, CancellationToken cancellationToken = default)
    {
        var response = await _httpClient.GetAsync(relativePath, cancellationToken);

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadAsStringAsync(cancellationToken);
    }
}