using System.ComponentModel.DataAnnotations;

public enum EnumGender
    {
        [Display(Name = "Not Selected")]
        NotSelected = 0,
        Male ,
        Female,
        Other

    }