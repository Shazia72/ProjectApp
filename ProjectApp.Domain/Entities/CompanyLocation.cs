using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjectApp.Domain.Entities;

[Table("Company_Locations")]
    public class CompanyLocation
    {
        [Key]
        [Column("ID")]
        public int Id { get; set; }

        [Column("Company_ID")]
        public int CompanyProfileId { get; set; }


        [Required]
        [DisplayName("Country")]
        [Range(1 , int.MaxValue , ErrorMessage ="Please select {0}")]
        [Column("Country_ID")]
        public int CountryId { get; set; }


        [Required]
        [DisplayName("Province")]
        [Column("Province_ID")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select {0}")]
        public int ProvinceId { get; set; }

        [StringLength(100, MinimumLength = 10, ErrorMessage = "{0} Length Must Be between {2} and {1} character")]
        [Column("Street_Address")]
        [Required]
        public string Street { get; set; } = null!;
        
        [Column("City_ID")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select {0}")]
        public int CityId { get; set; }


        [DataType(DataType.PostalCode, ErrorMessage = "Provided Postal Code number not valid")]
        [Required]
        [RegularExpression(@"(^[ABCEGHJKLMNPRSTVXY]\d[ABCEGHJKLMNPRSTVWXYZ]( )?\d[ABCEGHJKLMNPRSTVWXYZ]\d$)|(^\d{5}(-\d{4})?$)", ErrorMessage = "Provided Postal Code number not valid")]
        [Column("Zip_Postal_Code")]
        public string PostalCode { get; set; } = null!;



        [Column("Time_Stamp")]
        [NotMapped]
        public Byte[]? TimeStamp { get; set; }



        public virtual CompanyProfile CompanyProfile { get; set; } = null!;
        public virtual City? City { get; set; }
        public virtual Country? Country { get; set; }
        public virtual Province? Province { get; set; }
    }