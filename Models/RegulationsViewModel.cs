using System.Text.Json.Serialization;

namespace RegulationsMvc.Models;

public sealed class RegulationsViewModel
{
 
    // API response fields
    
    [JsonPropertyName("title")]
    public string? Title { get; set; }


    [JsonPropertyName("org_name")]
    public string? OrganizationName { get; set; }

    [JsonPropertyName("org_website")]
    public string? OrganizationWebsite { get; set; }

    [JsonPropertyName("chapter")]
    public string? Chapter { get; set; }

    [JsonPropertyName("chapter_name")]
    public string? ChapterName { get; set; }

    [JsonPropertyName("subchapter")]
    public string? Subchapter { get; set; }

    [JsonPropertyName("subchapter_name")]
    public string? SubchapterName { get; set; }

    [JsonPropertyName("part")]
    public string? Part { get; set; }

    [JsonPropertyName("promulgation_type_desc")]
    public string? PromulgationTypeDescription { get; set; }

    [JsonPropertyName("promulgation_action_type_desc")]
    public string? Status { get; set; }

    [JsonPropertyName("reg_heading")]
    public string? RegulationHeading { get; set; }

    [JsonPropertyName("reg_subheading")]
    public string? RegulationSubheading { get; set; }

    [JsonPropertyName("promu_reg_effective_date")]
    public string? EffectiveDate { get; set; }

    [JsonPropertyName("promu_reg_expiration_date")]
    public string? ExpirationDate { get; set; }

    [JsonPropertyName("public_comment_term_type_desc")]
    public string? PublicCommentTermTypeDescription { get; set; }

    [JsonPropertyName("pub_com_term_start_date")]
    public string? PublicCommentStartDate { get; set; }

    [JsonPropertyName("pub_com_term_end_date")]
    public string? PublicCommentEndDate { get; set; }

    [JsonPropertyName("promu_reg_filing_notice_date")]
    public string? FilingNoticeDate { get; set; }


    [JsonPropertyName("comment_date")]
    public string? CommentDate { get; set; }

    [JsonPropertyName("notice_date")]
    public string? NoticeDate { get; set; }

    [JsonPropertyName("document_link")]
    public string? DocumentLink { get; set; }

   
}
