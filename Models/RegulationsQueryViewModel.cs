using System.ComponentModel.DataAnnotations;

namespace RegulationsMvc.Models;

public sealed class RegulationsQueryViewModel
{
    [Required(ErrorMessage = "Type of rules is required")]
    [RegularExpression("^(active|proposed|emergency|inactive)$",
        ErrorMessage = "Type must be one of: active, proposed, emergency, inactive")]
    public string TypeOfRules { get; set; } = "active";

    [Display(Name = "Organization Id")]
    [Range(1, int.MaxValue, ErrorMessage = "Organization Id must be a positive number")]
    public int OrganizationId { get; set; } = 108;

    [Display(Name = "Keyword (optional)")]
    [StringLength(2000)]
    public string? Keyword { get; set; }

    // paging and sorting
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public int TotalCount { get; set; }

    // Results and UI state
    public List<RegulationsViewModel> Results { get; set; } = new();
    public bool HasSearched { get; set; }
    public string? ErrorMessage { get; set; }
    public List<string> DistinctStatuses { get; set; } = new();
    public string? StatusFilter { get; set; }
    public string? SortBy { get; set; }
}
