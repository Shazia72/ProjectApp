using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjectApp.Domain.Entities;

    public class Province
    {
        [Key]
        [Column("ID")]
        public int Id { get; set; }

        [Required(ErrorMessage = "{0} Is Required Field")]
        [Display(Name = "Province Name", Prompt = "Enter {0}")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "{0} Length Must Be between {1} and {2} character")]
        [Column("Province_Name")]
        public string ProvinceName { get; set; } = null!;

        [Display(Name = "Province Abbreviation")]
        [StringLength(3)]
        [Column("Province_Abbreviation")]
        public string ProvinceAbbreviation { get; set; } = null!;

        [Column("Country_ID")]
        public int CountryId { get; set; }

     
        public virtual Country Country { get; set; } = null!;
        public virtual ICollection<City> Cities { get; set; } =[];
        public virtual ICollection<ApplicantProfile> ApplicantProfiles { get; set; } = [];
        public virtual ICollection<CompanyLocation> CompanyLocations { get; set; } = [];
        public virtual ICollection<CompanyJob> CompanyJobs { get; set; } = [];
    }
