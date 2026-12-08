using System.ComponentModel.DataAnnotations;

namespace ProjectApp.Domain.Enum;

public enum EnumResidencyStatus
    {
        [Display(Name = "Canadian Citizen")]
        CanadianCitizen = 1,
        [Display(Name = "Canada PR Holder")]
        CanadaPRHolder,
        [Display(Name = "Open Work Permit")]
        OpenWorkPermit,
        [Display(Name = "US Citizen")]
        USCitizen
    }
