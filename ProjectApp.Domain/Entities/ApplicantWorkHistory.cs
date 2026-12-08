using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjectApp.Domain.Entities;

    [Table("Applicant_Work_History")]
    public class ApplicantWorkHistory
    {
        [Key]
        [Column("ID")]
        public int Id { get; set; }

        [Column("Applicant_Profile_ID")]
        public int ApplicantProfileId { get; set; }

        [Column("Company_Name")]
        [Required]
        [Display(Name = "Company Name")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "{0} Length Must Be between {2} and {1} character")]
        public string CompanyName { get; set; } = null!;

        [Required]
        [Display(Name = "Location")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "{0} Length Must Be between {2} and {1} character")]
        [Column("Location")]
        public string Location { get; set; } = null!;

        [Required]
        [Display(Name = "Job Title")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "{0} Length Must Be between {2} and {1} character")]
        [Column("Job_Title")]
        public string JobTitle { get; set; } = null!;

        [Column("Job_Description")]
        [Display(Name = "Job Description")]
        [StringLength(500, MinimumLength = 3, ErrorMessage = "{0} Length Must Be between {2} and {1} character")]
        public string JobDescription { get; set; } = string.Empty;

        [Required]
        [Column("Start_Month")]
        [Range(1, 12, ErrorMessage = "{0} Must Be between {1} and {2}")]
        public Int16 StartMonth { get; set; }
        [Required]
        [Column("Start_Year")]
        public Int32 StartYear { get; set; }

        [Range(1, 12, ErrorMessage = "{0} Must Be between {1} and {2}")]
        public Int16? EndMonth { get; set; }

        
        [Column("End_Year")]
        public Int32? EndYear { get; set; }

        [Column("Is_Present")]
        public bool IsPresent { get; set; }

        [Column("Time_Stamp")]
        [NotMapped]
        public Byte[]? TimeStamp { get; set; }

        public virtual ApplicantProfile ApplicantProfile { get; set; } = null!;

    }
