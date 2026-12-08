using System;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using ProjectApp.Api.Common;
using ProjectApp.Api.Data;
using ProjectApp.Api.DTOs;
using ProjectApp.Api.Interfaces.Repositories;
using ProjectApp.Domain.Entities;

namespace ProjectApp.Api.Repositories;

public class CompanyJobRepository: ICompanyJobRepository
{
    private readonly AppDbContext _dbContext;
    public CompanyJobRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    public async Task<PagedResponse<CompanyJobResponseDto>> GetCompanyJobsAsync(
        PaginationParameters paginationParams, CancellationToken cancellationToken)
    {
        return await _dbContext.CompanyJobs
            .AsNoTracking()
            .OrderBy(job => job.Id)
            .Select(job => new CompanyJobResponseDto
            {
                JobId = job.Id,
                JobTitle = job.JobTitle ?? string.Empty,
                CompanyName = job.CompanyProfile != null ? (job.CompanyProfile.CompanyWebsite ?? string.Empty) : string.Empty,
                RegisteredUserName = job.CompanyProfile != null && job.CompanyProfile.RegisteredUser != null
                    ? (job.CompanyProfile.RegisteredUser.UserName ?? string.Empty)
                    : string.Empty,
                CityName = job.City != null ? (job.City.CityName ?? string.Empty) : string.Empty,
                ProvinceName = job.Province != null ? (job.Province.ProvinceName ?? string.Empty) : string.Empty,
                CountryName = job.Country != null ? (job.Country.Name ?? string.Empty) : string.Empty
            })
            .ToPagedResponseAsync(paginationParams, cancellationToken);
    }

    public async Task<PagedResponse<CompanyJobResponseDto>> GetCompanyJobsByFilterAsync(
            CompanyJobFilterParameters filterParams, CancellationToken cancellationToken)
    {
        var query = _dbContext.CompanyJobs.AsNoTracking();

        if (filterParams.ProvinceId <= 0 && filterParams.ProvinceId > 30 )
            query = query.Where(job => job.ProvinceId == filterParams.ProvinceId.Value);

        if (filterParams.CityId <= 0 && filterParams.CityId > 30 )
            query = query.Where(job => job.CityId == filterParams.CityId.Value);
        
        if (filterParams.CountryId.HasValue)
                query = query.Where(j => j.CountryId == filterParams.CountryId.Value);

        if (filterParams.SectorId.HasValue)
            query = query.Where(j => j.CompanyJobSectors.Any(cjs => cjs.SectorId == filterParams.SectorId.Value));

        return await query
            .OrderBy(job => job.Id)
            .Select(job => new CompanyJobResponseDto
            {
                JobId = job.Id,
                JobTitle = job.JobTitle ?? string.Empty,
                CompanyName = job.CompanyProfile != null ? (job.CompanyProfile.CompanyWebsite ?? string.Empty) : string.Empty,
                CompanyJobSector = job.CompanyJobSectors.Select(s=> s.Sector.SectorName ?? string.Empty).ToList(),
                RegisteredUserName = job.CompanyProfile != null && job.CompanyProfile.RegisteredUser != null
                    ? (job.CompanyProfile.RegisteredUser.UserName ?? string.Empty)
                    : string.Empty,
                CityName = job.City != null ? (job.City.CityName ?? string.Empty) : string.Empty,
                ProvinceName = job.Province != null ? (job.Province.ProvinceName ?? string.Empty) : string.Empty,
                CountryName = job.Country != null ? (job.Country.Name ?? string.Empty) : string.Empty
            })
            .ToPagedResponseAsync(filterParams, cancellationToken);           
    }

    
    public async Task<bool> CompanyProfileExistsAsync(
        int companyProfileId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.CompanyProfiles
            .AsNoTracking()
            .AnyAsync(c => c.Id == companyProfileId, cancellationToken);
    }
    // Reusable DTO projection so GetAll, Filter, GetById, and Create return the exact same shape
    private static Expression<Func<CompanyJob, CompanyJobResponseDto>> MapToDto => job => new CompanyJobResponseDto
    {
        JobId = job.Id,
        JobTitle = job.JobTitle ?? string.Empty,
        CompanyName = job.CompanyProfile != null ? (job.CompanyProfile.CompanyWebsite ?? string.Empty) : string.Empty,
        RegisteredUserName = job.CompanyProfile != null && job.CompanyProfile.RegisteredUser != null
            ? (job.CompanyProfile.RegisteredUser.UserName ?? string.Empty)
            : string.Empty,
        CityName = job.City != null ? (job.City.CityName ?? string.Empty) : string.Empty,
        ProvinceName = job.Province != null ? (job.Province.ProvinceName ?? string.Empty) : string.Empty,
        CountryName = job.Country != null ? (job.Country.Name ?? string.Empty) : string.Empty,
        CompanyJobSector = job.CompanyJobSectors
            .Select(cjs => cjs.Sector.SectorName ?? string.Empty)
            .ToList()
    }; 

    public async Task<int> CountValidSectorsAsync(IEnumerable<int> sectorIds, 
        CancellationToken cancellationToken = default)
    {
        var distinctIds = sectorIds.Distinct().ToList();
        return await _dbContext.Sectors
            .AsNoTracking()
            .CountAsync(s => distinctIds.Contains(s.Id), cancellationToken);
    }

    public async Task<CompanyJobResponseDto> CreateCompanyJobAsync(CompanyJob job, 
        CancellationToken cancellationToken = default)
    {
        await _dbContext.CompanyJobs.AddAsync(job, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return await _dbContext.CompanyJobs
            .AsNoTracking()
            .Where(j => j.Id == job.Id)
            .Select(MapToDto)
            .FirstAsync(cancellationToken);
    }

    public async Task<CompanyJobResponseDto?> GetCompanyJobByIdAsync(int Id, 
        CancellationToken cancellationToken = default)
    {
        var companyJob  = await _dbContext.CompanyJobs
        .AsNoTracking()
        .Where(j=> j.Id == Id)
        .Select(MapToDto)
        .FirstOrDefaultAsync(cancellationToken);
        return companyJob;
    }

    public async Task<CompanyJob?> GetTrackedCompanyJobByIdAsync(
        int id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.CompanyJobs
            .Include(j => j.CompanyJobSectors)
            .FirstOrDefaultAsync(j => j.Id == id, cancellationToken);
    }
    public async Task<CompanyJobResponseDto> UpdateCompanyJobAsync(
        CompanyJob job, CancellationToken cancellationToken = default)
    {
        await _dbContext.SaveChangesAsync(cancellationToken);

        return await _dbContext.CompanyJobs
            .AsNoTracking()
            .Where(j => j.Id == job.Id)
            .Select(MapToDto)
            .FirstAsync(cancellationToken);
    }

    public async Task DeleteCompanyJobAsync(
        CompanyJob job, CancellationToken cancellationToken = default)
    {
        _dbContext.CompanyJobs.Remove(job);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
