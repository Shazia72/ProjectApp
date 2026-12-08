using System.ComponentModel.DataAnnotations;

public enum AcademicLevel
    {
        [Display(Name = "Not Selected")]
        NotSelected = 0,

        [Display(Name = "Certificate")]
        Certificate ,

        [Display(Name = "Diploma")]
        Diploma,

        [Display(Name = "Associate")]
        Associate,

        [Display(Name = "Degree Bachelor")]
        DegreeBachelor,

        [Display(Name = "Master's Degree")]
        MasterDegree,

        [Display(Name = "Medical")]
        Medical

    }