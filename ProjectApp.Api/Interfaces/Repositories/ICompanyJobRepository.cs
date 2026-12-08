using System;
using ProjectApp.Api.Common;
using ProjectApp.Api.DTOs;
using ProjectApp.Domain.Entities;

namespace ProjectApp.Api.Interfaces.Repositories;

public interface ICompanyJobRepository
{
    Task<PagedResponse<CompanyJobResponseDto>> GetCompanyJobsAsync(PaginationParameters paginationParameters, 
        CancellationToken cancellationToken );

    Task<PagedResponse<CompanyJobResponseDto>> GetCompanyJobsByFilterAsync(CompanyJobFilterParameters filterParameters, 
        CancellationToken cancellationToken);
    Task<CompanyJobResponseDto?> GetCompanyJobByIdAsync(
        int Id, CancellationToken cancellationToken = default);
    Task<CompanyJobResponseDto> CreateCompanyJobAsync(
        CompanyJob job, CancellationToken cancellationToken = default);
    Task<bool> CompanyProfileExistsAsync(
        int companyProfileId, CancellationToken cancellationToken = default);
    Task<int> CountValidSectorsAsync(
        IEnumerable<int> sectorIds, CancellationToken cancellationToken = default);
    Task<CompanyJob?> GetTrackedCompanyJobByIdAsync(
        int id,CancellationToken cancellationToken = default);
    Task<CompanyJobResponseDto> UpdateCompanyJobAsync(
        CompanyJob job, CancellationToken cancellationToken = default);
    Task DeleteCompanyJobAsync(
        CompanyJob job, CancellationToken cancellationToken = default);
}
