using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjectApp.Domain.Entities;

    [Table("Applicant_Educations")]
    public class ApplicantEducation
    {
        [Key]
        [Column("ID")]
        public int Id { get; set; }

        [Column("Applicant_Profile_ID")]
        public int ApplicantProfileId { get; set; }

       
        [Column("Major")]
        [Required]
        [StringLength(100 , MinimumLength = 3, ErrorMessage = "{0} Length Must Be between {2} and {1} character")]
        public string Major { get; set; } = null!;


        [Column("Certificate_Diploma")]
        [Required]
        [Display(Name = "Certificate Diploma")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "{0} Length Must Be between {2} and {1} character")]
        public string CertificateDiploma { get; set; } = string.Empty;


        [Column("Start_Year")]
        [Required]
        [Display(Name = "Start Year")]
        public int StartYear { get; set; }


        [Column("Completion_Year")]
        public int? CompletionYear { get; set; }

        [Column("Is_In_Progress")]
        public bool IsInProgress { get; set; }



        [Column("Time_Stamp")]
        [NotMapped]
        public Byte[] TimeStamp { get; set; } =[];

        public virtual ApplicantProfile ApplicantProfile { get; set; } = null!;
    }
