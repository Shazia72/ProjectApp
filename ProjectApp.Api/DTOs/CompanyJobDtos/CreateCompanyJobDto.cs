using System;
using System.ComponentModel.DataAnnotations;
using ProjectApp.Domain.Enum;

namespace ProjectApp.Api.DTOs.CompanyJobDtos;

public class CreateCompanyJobDto
{
    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid Company Profile.")]
    public int CompanyProfileId { get; set; }

    [Required]
    [Display(Name = "Job Title")]
    [StringLength(100, MinimumLength = 10, ErrorMessage = "{0} Length Must Be between {2} and {1} character")]
    public string JobTitle { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Job Description")]
    [StringLength(int.MaxValue, MinimumLength = 50, ErrorMessage = "{0} Length Must Be between {2} and {1} character")]
    public string JobDescription { get; set; } = string.Empty;

    [Required]
    public Experience JobExperience { get; set; }

    [Required]
    public Qualifications JobQualification { get; set; }

    public string FileAttachment { get; set; } = string.Empty;
    public string DemoFileAttachment { get; set; } = string.Empty;
    public bool IsAttachmentRequired { get; set; }

    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "Please select Country")]
    public int CountryId { get; set; }

    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "Please select Province")]
    public int ProvinceId { get; set; }

    [StringLength(100, MinimumLength = 10, ErrorMessage = "{0} Length Must Be between {2} and {1} character")]
    public string? Street { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Please select City")]
    public int? CityId { get; set; }

    [RegularExpression(@"(^[ABCEGHJKLMNPRSTVXY]\d[ABCEGHJKLMNPRSTVWXYZ]( )?\d[ABCEGHJKLMNPRSTVWXYZ]\d$)|(^\d{5}(-\d{4})?$)", ErrorMessage = "Provided Postal Code number not valid")]
    public string? PostalCode { get; set; }

    [Required]
    public DateTime ExpireDate { get; set; }

    public bool IsCompanyHidden { get; set; }

    [Required]
    [MinLength(1, ErrorMessage = "Please select at least one Sector.")]
    public List<int> SectorIds { get; set; } = [];
}
