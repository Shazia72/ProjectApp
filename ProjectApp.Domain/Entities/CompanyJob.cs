using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ProjectApp.Domain.Enum;

namespace ProjectApp.Domain.Entities;

[Table("Company_Jobs")]
    public class CompanyJob
    {
        [Key]
        [Column("ID")]
        public int Id { get; set; }
        [NotMapped]
        public string EncryptedId { get; set; } = string.Empty;

        [Column("Company_Profile_ID")]
        public int CompanyProfileId { get; set; }
        [NotMapped]
        public string EncryptCoId { get; set; } = string.Empty;

        [Column("Job_Title")]
        [Display(Name = "Job Title")]
        [Required]
        [StringLength(100, MinimumLength = 10, ErrorMessage = "{0} Length Must Be between {2} and {1} character")]
        public string JobTitle { get; set; } = null!;

        //[AllowHtml]
        [Column("Job_Description")]
        [Display(Name = "Job Description")]
        [Required]
        [StringLength(int.MaxValue, MinimumLength = 50, ErrorMessage = "{0} Length Must Be between {2} and {1} character")]
        public string JobDescription { get; set; } = null!;

        [Column("Job_Experience")]
        [Display(Name = "Job Experience")]
        [Required]
        public Experience JobExperience { get; set; }

        [Column("Job_Qualification")]
        [Display(Name = "Job Qualification")]
        [Required]
        public Qualifications JobQualification { get; set; }

        [Column("File_Attachment")]
        [Display(Name = "File Attachment")]
        public string FileAttachment { get; set; } = string.Empty;

        [Column("Is_Attachment_Required")]
        [DefaultValue("false")]
        [Display(Name = "Is Required")]
        public bool IsAttachmentRequired { get; set; }

        [Required]
        [Column("Country_ID")]
        [Display(Name = "Country")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select {0}")]
        public int CountryId { get; set; }

        [Required]
        [Column("Province_ID")]
        [Display(Name = "Province")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select {0}")]
        public int ProvinceId { get; set; }

        [Column("Street_Address")]
        [StringLength(100, MinimumLength = 10, ErrorMessage = "{0} Length Must Be between {2} and {1} character")]
        public string? Street { get; set; }

        [Column("City_ID")]
        [Display(Name = "City")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select {0}")]
        public int? CityId { get; set; }

        [Column("Zip_Postal_Code")]
        [DataType(DataType.PostalCode, ErrorMessage = "Provided Postal Code number not valid")]
        [RegularExpression(@"(^[ABCEGHJKLMNPRSTVXY]\d[ABCEGHJKLMNPRSTVWXYZ]( )?\d[ABCEGHJKLMNPRSTVWXYZ]\d$)|(^\d{5}(-\d{4})?$)", ErrorMessage = "Provided Postal Code number not valid")]
        public string? PostalCode { get; set; }

        [Column("Posting_Date")]
        public DateTime PostingDate { get; set; }

        [Column("Expire_Date")]
        [Display(Name = "Expire Date")]
        public DateTime ExpireDate { get; set; }

        [Column("Is_Inactive")]
        public Boolean IsInactive { get; set; }

        [Column("Is_Company_Hidden")]
        public Boolean IsCompanyHidden { get; set; }

        [Column("Demo_File_Attachment")]
        [Display(Name = "Demo File Attachment")]
        public string DemoFileAttachment { get; set; } = string.Empty;

        [Column("Time_Stamp")]
        [NotMapped]
        public byte[] TimeStamp { get; set; } =[];

        public virtual CompanyProfile CompanyProfile { get; set; } = null!;
        public virtual City? City { get; set; }
        public virtual Country? Country { get; set; }
        public virtual Province? Province { get; set; }
        public virtual ICollection<ApplicantJobApplication> ApplicantJobApplications { get; set; } =[];
        [Required]
        [Display(Name = "Job Sectors")]
        public virtual ICollection<CompanyJobSector> CompanyJobSectors { get; set; } = [];
    }
    