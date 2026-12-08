using System;

namespace ProjectApp.Api.DTOs;

public class CompanyJobResponseDto
{
    public int JobId { get; set; }
    public string JobTitle { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;
    public List<string> CompanyJobSector {get; set; } = new List<string>();
    public string RegisteredUserName { get; set; } = string.Empty;
    public string CityName { get; set; } = string.Empty;
    public string ProvinceName { get; set; } = string.Empty;
    public string CountryName { get; set; } = string.Empty;
}
