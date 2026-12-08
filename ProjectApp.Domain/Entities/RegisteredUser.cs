using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ProjectApp.Domain.Enum;

namespace ProjectApp.Domain.Entities;

public class RegisteredUser
{
    [Key]
    public int Id {get; set;}

    [Required]
    [Display(Name = "First Name")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "{0} Length Must Be between {2} and {1} character")]
    [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Use letters only")]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Last Name")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "{0} Length Must Be between {2} and {1} character")]
    [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Use letters only")]
    public string LastName { get; set; } = null!;

    [Required]
    [StringLength(13, MinimumLength = 10)]
    [RegularExpression(@"^\(?([0-9]{3})\)?[-. ]?([0-9]{3})[-. ]?([0-9]{4})$", ErrorMessage = "Enter the valid phone number.")]
    [Display(Name = "Phone Number")]
    public string UserPhone { get; set; } = null!;

    [Required]
    [Display(Name = "Residency Status")]
    public EnumResidencyStatus ResidencyStatus { get; set; }
    
    [NotMapped]
    public string UserName => $"{FirstName}  {LastName}".Trim();
    
    [Display(Name = "Address", Prompt = "Enter {0}")]
    [StringLength(100, MinimumLength = 5, ErrorMessage = "{0} Length Must Be between {2} and {1} character")]
    public string OrganizationName { get; set; } = string.Empty;
    public virtual ICollection<UserSector>? UserSectors { get; set; }
    public virtual ApplicantProfile? ApplicantProfile { get; set; }
    public virtual CompanyProfile? CompanyProfile { get; set; }
}
