using ProjectApp.Api.Common;
using ProjectApp.Api.DTOs;
using ProjectApp.Api.DTOs.CompanyJobDtos;
using ProjectApp.Domain.Entities;

namespace ProjectApp.Api.Interfaces.Services;

public interface ICompanyJobService
{
    Task<PagedResponse<CompanyJobResponseDto>>  GetCompanyJobsAsync(PaginationParameters paginationParameters, 
        CancellationToken cancellationToken = default);
    Task<PagedResponse<CompanyJobResponseDto>> GetCompanyJobsByFilterAsync(
        CompanyJobFilterParameters paginationParameters, CancellationToken cancellationToken = default);
    Task<CompanyJobResponseDto> GetCompanyJobByIdAsync(
        int id,
        CancellationToken cancellationToken = default);
    Task<CompanyJobResponseDto> CreateCompanyJobAsync(
        CreateCompanyJobDto request, CancellationToken cancellationToken = default);
    Task<CompanyJobResponseDto> UpdateCompanyJobAsync(
        int id, UpdateCompanyJobDto request, CancellationToken cancellationToken = default);
    Task DeleteCompanyJobAsync(
        int id, CancellationToken cancellationToken = default);
}
