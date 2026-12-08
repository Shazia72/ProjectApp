using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjectApp.Domain.Entities;

    [Table("Applicant_Skills")]
    public class ApplicantSkill
    {
        [Key]
        [Column("ID")]
        public int Id { get; set; }

        [Column("Applicant_Profile_ID")]
        public int ApplicantProfileId { get; set; }

        [Column("SkillName")]
        [Required]
        [Display(Name = "Skill Name")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "{0} Length Must Be between {2} and {1} character")]
        public string SkillName { get; set; } = null!;

        [Column("Time_Stamp")]
        [NotMapped]
        public Byte[]? TimeStamp { get; set; } 
        public virtual ApplicantProfile ApplicantProfile { get; set; } = null!;
    }