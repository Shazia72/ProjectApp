using System.ComponentModel.DataAnnotations;

namespace ProjectApp.Domain.Enum;

public enum Qualifications
    {
        [Display(Name = "Certificate")]
        Certificate = 1,
        [Display(Name = "Diploma")]
        Diploma,
        [Display(Name = "Associate")]
        Associate,
        [Display(Name = "Bachelor Degree")]
        BachelorDegree,
        [Display(Name = "Master Degree")]
        MasterDegree
    }