using Microsoft.AspNetCore.Mvc;
using RegulationsMvc.Models;
using RegulationsMvc.Services;

namespace RegulationsMvc.Controllers;

public class RegulationsController : Controller
{
    private readonly IRegulationsApiClient _apiClient;

    public RegulationsController(IRegulationsApiClient apiService)
    {
        _apiClient = apiService;
    }

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] RegulationsQueryViewModel vm, string? clear = null)
    {
        // Reset on 'clear=true' or if no meaningful query parameters are provided
        if (clear == "true" || !HasMeaningfulQueryParameters(vm))
        {
            return View(new RegulationsQueryViewModel
            {
                TypeOfRules = "Select",
                OrganizationId = 108,
                Page = 1,
                PageSize = 10,
                Results = new List<RegulationsViewModel>(),
                HasSearched = false
            });
        }

        // Set defaults for fresh load
        vm.Page = Math.Max(1, vm.Page);
        vm.PageSize = vm.PageSize <= 0 ? 10 : vm.PageSize;
        vm.HasSearched = true;

        try
        {
            // Validate OrganizationId
            if (vm.OrganizationId <= 0)
            {
                vm.ErrorMessage = "Organization ID must be a positive number.";
                vm.Results = new List<RegulationsViewModel>();
                return View(vm);
            }

            // Validate SortBy
            if (vm.SortBy != "date_asc" && vm.SortBy != "date_desc")
                vm.SortBy = "date_desc";

            // Call API
            var all = await _apiClient.GetRegulationsAsync(vm.TypeOfRules, vm.OrganizationId, vm.Keyword);
            if (all == null || !all.Any())
            {
                vm.ErrorMessage = "No regulations found for the provided criteria.";
                vm.Results = new List<RegulationsViewModel>();
                return View(vm);
            }

            // Map to view model
            var items = all.Select(a => new RegulationsViewModel
            {
                Title = a.Title,
                RegulationHeading = a.RegulationHeading,
                ChapterName = a.ChapterName,
                OrganizationName = a.OrganizationName,
                Status = a.Status,
                EffectiveDate = a.EffectiveDate,
                FilingNoticeDate = a.FilingNoticeDate,
                SubchapterName = a.SubchapterName,
                DocumentLink = a.DocumentLink,
                PublicCommentStartDate = a.PublicCommentStartDate,
                PublicCommentEndDate = a.PublicCommentEndDate
            }).ToList();
            Console.WriteLine($"API returned {items.Count} items");

            // Populate DistinctStatuses
            vm.DistinctStatuses = items.Select(i => i.Status)
                                      .Where(s => !string.IsNullOrWhiteSpace(s))
                                      .Select(s => s!)
                                      .Distinct()
                                      .OrderBy(s => s)
                                      .ToList();
            Console.WriteLine($"DistinctStatuses: {string.Join(", ", vm.DistinctStatuses)}");

            // Apply status filter
            if (!string.IsNullOrWhiteSpace(vm.StatusFilter))
                items = items.Where(i => i.Status == vm.StatusFilter).ToList();

            // Sorting
            items = vm.SortBy == "date_asc"
                ? items.OrderBy(i => ParseDate(i.EffectiveDate)).ToList()
                : items.OrderByDescending(i => ParseDate(i.EffectiveDate)).ToList();

            // Paging
            vm.TotalCount = items.Count;
            vm.Results = items.Skip((vm.Page - 1) * vm.PageSize).Take(vm.PageSize).ToList();

            return View(vm);
        }
        catch (Exception ex)
        {
            vm.HasSearched = true;
            vm.ErrorMessage = "Sorry — could not fetch regulations. " + ex.Message;
            vm.Results = new List<RegulationsViewModel>();
            return View(vm);
        }
    }

    private bool HasMeaningfulQueryParameters(RegulationsQueryViewModel vm)
    {
        // Consider the query meaningful only if parameters differ from defaults or StatusFilter is set
        return (!string.IsNullOrWhiteSpace(vm.TypeOfRules) && vm.TypeOfRules != "active") ||
               (vm.OrganizationId > 0 && vm.OrganizationId != 108) ||
               !string.IsNullOrWhiteSpace(vm.Keyword) ||
               !string.IsNullOrWhiteSpace(vm.StatusFilter) ||
               Request.Query.ContainsKey("TypeOfRules") ||
               Request.Query.ContainsKey("OrganizationId") ||
               Request.Query.ContainsKey("Keyword") ||
               Request.Query.ContainsKey("StatusFilter");
    }

    private DateTime? ParseDate(string? d)
    {
        if (DateTime.TryParse(d, out var dt)) return dt;
        return null;
    }
}