using System.ComponentModel.DataAnnotations;

namespace ProjectApp.Domain.Enum;

public enum Experience
    {
        [Display(Name = "Less Than 2 Year")]
        Less2 = 1,

        [Display(Name = "From 2 to 5 Year")]
        From2To5,

        [Display(Name = "From 5 to 7 Year")]
        From5To7,

        [Display(Name = "From 7 to 9 Year")]
        From7To9,

        [Display(Name = "Greater Than 10 Year ")]
        Over10
    }
