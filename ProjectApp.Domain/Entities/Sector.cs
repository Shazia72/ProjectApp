using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjectApp.Domain.Entities;

public class Sector
{
    [Key]
    [Column("ID")]
    public int Id { get; set; }

    [Required(ErrorMessage = "{0} Is Required Field")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "{0} Lenght Must Be between {1} and {2} character")]
    [Column("Sector_Name")]
    public string SectorName { get; set; } = null!;
}
