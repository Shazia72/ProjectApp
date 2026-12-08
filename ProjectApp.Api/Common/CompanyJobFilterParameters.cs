using System.ComponentModel.DataAnnotations;

namespace ProjectApp.Api.Common;

public class CompanyJobFilterParameters: PaginationParameters
{
    [Range(1, 98, ErrorMessage = "ProvinceId must be greater than 0 and less than 99.")]
    public int? ProvinceId { get; set; }

    [Range(1, 200, ErrorMessage = "CityId must be greater than 0.")]
    public int? CityId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "SectorId must be greater than 0.")]
    public int? SectorId { get; set; }

    [Range(1, 5, ErrorMessage = "CountryId must be greater than 0.")]
    public int? CountryId { get; set; }
}
