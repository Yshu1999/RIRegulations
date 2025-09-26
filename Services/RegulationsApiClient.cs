
using System.Net;
using System.Net.Http.Json;
using System.Text.Encodings.Web;
using RegulationsMvc.Models;

namespace RegulationsMvc.Services;

public sealed class RegulationsApiClient : IRegulationsApiClient
{
    private readonly HttpClient _httpClient;

    public RegulationsApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<IReadOnlyList<RegulationsViewModel>> GetRegulationsAsync(
        string typeOfRules,
        int organizationId,
        string? keyword,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(typeOfRules))
        {
            throw new ArgumentException("Please select a rule");
        }

        var type = typeOfRules.Trim().ToLowerInvariant();
        if (type is not ("active" or "proposed" or "emergency" or "inactive"))
        {
            throw new ArgumentException("Invalid type. Must be active, proposed, emergency, or inactive.", nameof(typeOfRules));
        }

        if (organizationId <= 0)
        {
            throw new ArgumentException("organizationId must be positive.", nameof(organizationId));
        }


        string path = $"https://rules.sos.ri.gov/regulations/api_get_rules_by_org_id_and_keyword/{type}/{organizationId}";
        //if (!string.IsNullOrWhiteSpace(keyword))
        //{
        // path += $"/{Uri.EscapeDataString(keyword)}";
        //}

        using var request = new HttpRequestMessage(HttpMethod.Get, path);
        using var response = await _httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return Array.Empty<RegulationsViewModel>();
        }

        response.EnsureSuccessStatusCode();

        // API returns an array of objects
        var items = await response.Content.ReadFromJsonAsync<List<RegulationsViewModel>>(cancellationToken: cancellationToken)
         ?? new List<RegulationsViewModel>();
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            items = items.Where(r =>
                r.ChapterName?.Contains(keyword, StringComparison.OrdinalIgnoreCase) == true ||
                r.SubchapterName?.Contains(keyword, StringComparison.OrdinalIgnoreCase) == true ||
                r.OrganizationName?.Contains(keyword, StringComparison.OrdinalIgnoreCase) == true ||
                r.DocumentLink?.Contains(keyword, StringComparison.OrdinalIgnoreCase) == true
            ).ToList();
        }

        return items;
    }
}