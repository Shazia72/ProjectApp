using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Http;
using ProjectApp.Domain.DataAnnotations;

namespace ProjectApp.Domain.Entities;

    [Table("Applicant_Profiles")]
    public class ApplicantProfile
    {
        [Key]
        [Column("ID")]
        public int Id { get; set; }

        [Column("Registered_User_ID")]
        public int RegisteredUserId { get; set; }

        [Column("Country_ID")]
        public int? CountryId { get; set; }

        [Column("Province_ID")]
        public int? ProvinceId { get; set; }

        [Column("Street_Address")]
        [StringLength(100, MinimumLength = 10, ErrorMessage = "{0} Length Must Be between {2} and {1} character")]
        public string? Street { get; set; }

        [Column("City_ID")]
        public int? CityId { get; set; }

        [DataType(DataType.PostalCode, ErrorMessage = "Provided Postal Code number not valid")]
        [Column("Zip_Postal_Code")]
        [RegularExpression(@"(^[ABCEGHJKLMNPRSTVXY]\d[ABCEGHJKLMNPRSTVWXYZ]( )?\d[ABCEGHJKLMNPRSTVWXYZ]\d$)|(^\d{5}(-\d{4})?$)", ErrorMessage = "Provided Postal Code number not valid")]
        public string PostalCode { get; set; } = string.Empty;

        [Column("Time_Stamp")]
        [NotMapped]
        public Byte[] TimeStamp { get; set; } =[];

        [Required]
        [Display(Name = "Gender")]
        [Range(1, 3, ErrorMessage = "Please Seclect The Gender")]
        [Column("Gender")]
        public EnumGender Gender { get; set; }

        [Column("LinkedIn_URL")]
        [StringLength(100, MinimumLength = 10, ErrorMessage = "{0} Length Must Be between {2} and {1} character")]
        public string? LinkedInUrl { get; set; }


        [Column("GitHub_URL")]
        [StringLength(100, MinimumLength = 10, ErrorMessage = "{0} Length Must Be between {2} and {1} character")]
        public string? GitHubUrl { get; set; }

        [Column("Profile_URL")]
        [StringLength(100, MinimumLength = 10, ErrorMessage = "{0} Length Must Be between {2} and {1} character")]
        public string? ProfileUrl { get; set; }

        [Column("Profile_Is_Public")]
        public bool ProfileIsPublic { get; set; }

        [Column("Job_Title")]
        [Required(AllowEmptyStrings = true)]
        [StringLength(100, MinimumLength = 10, ErrorMessage = "{0} Length Must Be between {2} and {1} character")]
        public string JobTitle { get; set; } = string.Empty;

        [Column("Academic_Level")]
        [Range(1, 6 ,ErrorMessage = "Please Seclect The Academic Level"), Display(Name = "Academic Level")]
        public AcademicLevel AcademicLevel { get; set; }

        [Column("Resume_Location")]
        public string? ResumeLocation { get; set; }

        [Column("Profile_Img")]
        public Byte[]? ProfileImg { get; set; }

        [Column("RegistrationDate")]
        public DateTime RegistrationDate { get; set; }

        [NotMapped]
        [DataType(DataType.Upload)]
        [MaxFileSize(50 * 1024)]
        [AllowedExtensions(new string[] { ".jpg", ".png" , ".gif" , ".svg" })]
        public IFormFile? ImageFile { get; set; }

        public virtual ICollection<ApplicantEducation> ApplicantEducations { get; set; } = [];
        public virtual ICollection<ApplicantWorkHistory> ApplicantWorkHistories { get; set; } = [];
        public virtual ICollection<ApplicantSkill> ApplicantSkills { get; set; } = [];
        public virtual ICollection<ApplicantJobApplication> ApplicantJobApplications { get; set; } = [];

        public virtual ICollection<ApplicantTestimonial> ApplicantTestimonials { get; set; } = [];
        public virtual City? City { get; set; }
        public virtual Country? Country { get; set; }
        public virtual Province? Province { get; set; }
        public virtual RegisteredUser? RegisteredUser { get; set; }
    }

