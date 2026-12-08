using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjectApp.Domain.Entities;

public class CompanyJobSector
{
    [Key]
    [Column("ID")]
    public int Id { get; set; }


    [Column("Company_Job_ID")]
    public int CompanyJobId { get; set; }
    public virtual CompanyJob CompanyJob { get; set; } = null!;
    

    [Column("Sector_ID")]
    public int SectorId { get; set; }
    public virtual Sector Sector { get; set; } = null!;
}
