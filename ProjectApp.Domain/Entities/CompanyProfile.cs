using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Http;
using ProjectApp.Domain.DataAnnotations;

namespace ProjectApp.Domain.Entities;

[Table("Company_Profiles")]
    public class CompanyProfile
    {
        [Key]
        [Column("ID")]
        public int Id { get; set; }
        [NotMapped]
        public string EncryptedId { get; set; } = string.Empty;

        [NotMapped]
        public string EncryptCoId { get; set; } = string.Empty;

        [Column("Registered_User_ID")]
        public int RegisteredUserId { get; set; }

        [Column("Company_Website")]
        [Url]
        [Required]
        public string CompanyWebsite { get; set; } = string.Empty;

        [Required]
        [StringLength(13, MinimumLength = 10)]
        [RegularExpression(@"^\(?([0-9]{3})\)?[-. ]?([0-9]{3})[-. ]?([0-9]{4})$", ErrorMessage = "Enter the valid phone number.")]
        [Display(Name = "Phone Number")]
        [Column("Contact_Phone")]
        public string ContactPhone { get; set; } = null!;

        [Required]
        [Column("Contact_Name")]
        [Display(Name = "Contact Name")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "{0} Length Must Be between {2} and {1} character")]
        public string ContactName { get; set; } = null!;


        [Column("Email1")]
        [RegularExpression("^[a-z0-9_\\+-]+(\\.[a-z0-9_\\+-]+)*@[a-z0-9-]+(\\.[a-z0-9]+)*\\.([a-z]{2,4})$", ErrorMessage = "Invalid email format.")]
        public string Email1 { get; set; } = string.Empty;


        [Column("Email2")]
        [RegularExpression("^[a-z0-9_\\+-]+(\\.[a-z0-9_\\+-]+)*@[a-z0-9-]+(\\.[a-z0-9]+)*\\.([a-z]{2,4})$", ErrorMessage = "Invalid email format.")]

        public string Email2 { get; set; } = string.Empty;

        [Column("Description")]
        [StringLength(2000, MinimumLength = 3, ErrorMessage = "{0} Length Must Be between {2} and {1} character")]
        public string Description { get; set; } = string.Empty;

        [Column("Company_Logo")]
        public Byte[]? CompanyLogo { get; set; } 

        [Column("LinkedInURL")]
        public string LinkedIn { get; set; } = string.Empty;

        [Column("Is_Inactive")]
        public Boolean IsInactive { get; set; }

        [Column("Is_Approved")]
        [DefaultValue("false")]
        public bool IsApproved { get; set; }

        [Column("Time_Stamp")]
        [NotMapped]
        public Byte[]? TimeStamp { get; set; }

        [Column("RegistrationDate")]
        public DateTime RegistrationDate { get; set; }

        [NotMapped]
        [DataType(DataType.Upload)]
        [MaxFileSize(50 * 1024)]
        [AllowedExtensions(new string[] { ".jpg", ".png", ".gif", ".svg" })]
        public IFormFile? LogoFile { get; set; }

        [NotMapped]
        [Required]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "{0} Length Must Be between {2} and {1} character")]
        public string OrganizationName { get; set; } = string.Empty;

         public virtual RegisteredUser RegisteredUser { get; set; } = null!;
        public virtual ICollection<CompanyJob>? CompanyJobs { get; set; }
        public virtual ICollection<CompanyLocation>? CompanyLocations { get; set; }
    }

    