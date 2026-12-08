using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjectApp.Domain.Entities;

[Table("Applicant_Testimonial")]

    public class ApplicantTestimonial
    {
        [Key]
        [Column("ID")]
        public int Id { get; set; }

        [Column("Applicant_Profile_ID")]
        public int ApplicantProfileId { get; set; }

        [Column("Testimonial")]
        [Required]
        public string Testimonial { get; set; } = null!;

        [Column("Description")]
        [Required]
        public string Description { get; set; } = null!;

        [Column("IsApprove")]
        public bool IsApprove { get; set; }
        public virtual ApplicantProfile ApplicantProfile { get; set; } = null!;

    }
