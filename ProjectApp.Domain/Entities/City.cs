using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjectApp.Domain.Entities;

public class City
    {

        [Key]
        [Column("ID")]
        public int Id { get; set; }

        [Column("Province_ID")]
        public int ProvinceId { get; set; }

        [Column("City_Name")]
        [Required(ErrorMessage = "{0} Is Required Field")]
        [Display(Name = "City Name", Prompt = "Enter {0}")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "{0} Lenght Must Be between {1} and {2} character")]
        public string CityName { get; set; } = null!;

        public virtual Province? Province { get; set; }
        public virtual ICollection<ApplicantProfile> ApplicantProfiles { get; set; } = [];
        public virtual ICollection<CompanyLocation> CompanyLocations { get; set; } = [];
        public virtual ICollection<CompanyJob>  CompanyJobs { get; set; } = [];
        
    }
