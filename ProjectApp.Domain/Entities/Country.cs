using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;

namespace ProjectApp.Domain.Entities;

    public class Country      
    {
        [Key]
        [Column("ID")]
        public int Id { get; set; }

        [Column("Name")]
        public string Name { get; set; } = null!;

        public virtual ICollection<Province> Provinces { get; set; } = null!;
        public virtual ICollection<ApplicantProfile> ApplicantProfiles { get; set; } = [];
        public virtual ICollection<CompanyLocation> CompanyLocations { get; set; } = [];
        public virtual ICollection<CompanyJob>  CompanyJobs { get; set; } =[];

    }

