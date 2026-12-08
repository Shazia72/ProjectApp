using System.ComponentModel.DataAnnotations;

namespace ProjectApp.Domain.Enum;

public enum ApplicationStatus
    {
        
        [Display(Name = "New")]
        Applied,
        [Display(Name = "Viewed")]
        Viewed,
        [Display(Name = "Short Listed")]
        ShortListed,
        [Display(Name = "Rejected")]
        Rejected,
    }