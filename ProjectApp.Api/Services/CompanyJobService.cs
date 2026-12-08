using System;
using System.Reflection.Metadata;
using Microsoft.Extensions.Caching.Memory;
using ProjectApp.Api.Common;
using ProjectApp.Api.Data;
using ProjectApp.Api.DTOs;
using ProjectApp.Api.DTOs.CompanyJobDtos;
using ProjectApp.Api.Interfaces.Repositories;
using ProjectApp.Domain.Entities;

namespace ProjectApp.Api.Interfaces.Services;

public class CompanyJobService: ICompanyJobService
{
    private readonly ICompanyJobRepository _companyJobRepository;
    private readonly IMemoryCache _cache;
    private const string CacheVersionKey = "jobs_cache_version";
    public CompanyJobService(ICompanyJobRepository companyJobRepository, IMemoryCache cache)
    {
        _companyJobRepository = companyJobRepository;
        _cache = cache;
    }
    public async Task<PagedResponse<CompanyJobResponseDto>> GetCompanyJobsAsync(PaginationParameters paginationParameters,
            CancellationToken cancellationToken = default)
    {
        int version = _cache.GetOrCreate("jobs_cache_version", entry => 1);
        string cacheKey = $"jobs_v{version}_p{paginationParameters.PageNumber}_s{paginationParameters.PageSize}";

         if (!_cache.TryGetValue(cacheKey, out PagedResponse<CompanyJobResponseDto>? pagedResult))
        {
            pagedResult = await _companyJobRepository.GetCompanyJobsAsync(paginationParameters, cancellationToken);

            var cacheOptions = new MemoryCacheEntryOptions()
                .SetSlidingExpiration(TimeSpan.FromMinutes(2))
                .SetAbsoluteExpiration(TimeSpan.FromMinutes(10));

            _cache.Set(cacheKey, pagedResult, cacheOptions);
        }

        return pagedResult!;
    }
    public async Task<PagedResponse<CompanyJobResponseDto>> GetCompanyJobsByFilterAsync(CompanyJobFilterParameters parameters,
            CancellationToken cancellationToken)
    {
        if (parameters.ProvinceId <=0 && parameters.ProvinceId > 30)
        {
            throw new ArgumentOutOfRangeException(nameof(parameters.ProvinceId), parameters.ProvinceId, "Province ID must be greater than 0.");
        }

        int version = _cache.GetOrCreate("jobs_cache_version", entry =>
        {
            entry.Priority = CacheItemPriority.NeverRemove;
            return 1;
        });
        //string cacheKey = $"jobs_v{version}_prov{parameters.ProvinceId}_p{parameters.PageNumber}_s{parameters.PageSize}";
        string cacheKey = $"jobs_v{version}" +
                      $"_c{parameters.CountryId?.ToString() ?? "all"}" +
                      $"_pr{parameters.ProvinceId?.ToString() ?? "all"}" +
                      $"_ci{parameters.CityId?.ToString() ?? "all"}" +
                      $"_sec{parameters.SectorId?.ToString() ?? "all"}" +
                      $"_p{parameters.PageNumber}_s{parameters.PageSize}";


        if (!_cache.TryGetValue(cacheKey, out PagedResponse<CompanyJobResponseDto>? pagedResult))
        {
            pagedResult = await _companyJobRepository.GetCompanyJobsByFilterAsync(parameters, cancellationToken);

            // Return 404 via GlobalExceptionHandler if no jobs exist for that province
            if (parameters.ProvinceId <= 0  && pagedResult.TotalCount == 0)
            {
                throw new KeyNotFoundException($"No jobs found for province ID {parameters.ProvinceId}.");
            }

            var cacheOptions = new MemoryCacheEntryOptions()
                .SetSlidingExpiration(TimeSpan.FromMinutes(2))
                .SetAbsoluteExpiration(TimeSpan.FromMinutes(10));

            _cache.Set(cacheKey, pagedResult, cacheOptions);
        }

    return pagedResult!;
    }

    public async Task<CompanyJobResponseDto> CreateCompanyJobAsync(CreateCompanyJobDto request, CancellationToken cancellationToken = default)
    {
        if (request.ExpireDate <= DateTime.UtcNow)
        {
            throw new ArgumentException("Expire date must be in the future.", nameof(request.ExpireDate));
        }

        var distinctSectorIds = request.SectorIds.Distinct().ToList();
        if (distinctSectorIds.Count is < 1 or > 3)
        {
            throw new ArgumentException("A job must have between 1 and 3 unique sectors.", nameof(request.SectorIds));
        }

        if (!await _companyJobRepository.CompanyProfileExistsAsync(request.CompanyProfileId, cancellationToken))
        {
            throw new KeyNotFoundException($"CompanyProfile with ID {request.CompanyProfileId} was not found.");
        }

        int validSectorCount = await _companyJobRepository.CountValidSectorsAsync(distinctSectorIds, cancellationToken);
        if (validSectorCount != distinctSectorIds.Count)
        {
            throw new ArgumentException("One or more selected Sector IDs do not exist.", nameof(request.SectorIds));
        }

        var jobEntity = new CompanyJob
        {
            CompanyProfileId = request.CompanyProfileId,
            JobTitle = request.JobTitle.Trim(),
            JobDescription = request.JobDescription.Trim(),
            JobExperience = request.JobExperience,
            JobQualification = request.JobQualification,
            FileAttachment = request.FileAttachment,
            DemoFileAttachment = request.DemoFileAttachment,
            IsAttachmentRequired = request.IsAttachmentRequired,
            CountryId = request.CountryId,
            ProvinceId = request.ProvinceId,
            Street = request.Street?.Trim(),
            CityId = request.CityId,
            PostalCode = request.PostalCode?.Trim().ToUpperInvariant(),
            PostingDate = DateTime.UtcNow,
            ExpireDate = request.ExpireDate,
            IsInactive = false,
            IsCompanyHidden = request.IsCompanyHidden,
            CompanyJobSectors = distinctSectorIds
                .Select(sectorId => new CompanyJobSector { SectorId = sectorId })
                .ToList()
        };

        var createdJob = await _companyJobRepository.CreateCompanyJobAsync(jobEntity, cancellationToken);

        // Clear all cached paginated lists so the new job appears immediately
        InvalidateJobsCache();

        return createdJob;
    }

    private int GetCacheVersion()
    {
        return _cache.GetOrCreate(CacheVersionKey, entry =>
        {
            entry.Priority = CacheItemPriority.NeverRemove;
            return 1;
        });
    }

    private void InvalidateJobsCache()
    {
        int currentVersion = GetCacheVersion();
        _cache.Set(CacheVersionKey, currentVersion + 1, new MemoryCacheEntryOptions
        {
            Priority = CacheItemPriority.NeverRemove
        });
    }

    public async Task<CompanyJobResponseDto> GetCompanyJobByIdAsync(int id, 
        CancellationToken cancellationToken = default)
    {
        if (id < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(id), id, "Job ID must be greater than 0.");
        }
        var job = await _companyJobRepository.GetCompanyJobByIdAsync(id, cancellationToken);
        if (job is null)
        {
            // Caught by GlobalExceptionHandler -> 404 Not Found ProblemDetails
            throw new KeyNotFoundException($"Company job with ID {id} was not found.");
        }
        return job;
    }

    public async Task<CompanyJobResponseDto> UpdateCompanyJobAsync(
        int id, UpdateCompanyJobDto request, CancellationToken cancellationToken = default)
    {
        if (id < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(id), id, "Job ID must be greater than 0.");
        }

        var distinctSectorIds = request.SectorIds.Distinct().ToList();
        if (distinctSectorIds.Count is < 1 or > 3)
        {
            throw new ArgumentException("A job must have between 1 and 3 unique sectors.", nameof(request.SectorIds));
        }

        // 1. Load tracked entity (throws 404 via GlobalExceptionHandler if missing)
        var existingJob = await _companyJobRepository.GetTrackedCompanyJobByIdAsync(id, cancellationToken) ?? throw new KeyNotFoundException($"Company job with ID {id} was not found.");

        // 2. Validate that all requested SectorIds exist in the database
        int validSectorCount = await _companyJobRepository.CountValidSectorsAsync(distinctSectorIds, cancellationToken);
        if (validSectorCount != distinctSectorIds.Count)
        {
            throw new ArgumentException("One or more selected Sector IDs do not exist.", nameof(request.SectorIds));
        }

        // 3. Update scalar properties
        existingJob.JobTitle = request.JobTitle.Trim();
        existingJob.JobDescription = request.JobDescription.Trim();
        existingJob.JobExperience = request.JobExperience;
        existingJob.JobQualification = request.JobQualification;
        existingJob.FileAttachment = request.FileAttachment;
        existingJob.DemoFileAttachment = request.DemoFileAttachment;
        existingJob.IsAttachmentRequired = request.IsAttachmentRequired;
        existingJob.CountryId = request.CountryId;
        existingJob.ProvinceId = request.ProvinceId;
        existingJob.Street = request.Street?.Trim();
        existingJob.CityId = request.CityId;
        existingJob.PostalCode = request.PostalCode?.Trim().ToUpperInvariant();
        existingJob.ExpireDate = request.ExpireDate;
        existingJob.IsInactive = request.IsInactive;
        existingJob.IsCompanyHidden = request.IsCompanyHidden;

        // 4. Sync many-to-many CompanyJobSectors cleanly
        var sectorsToRemove = existingJob.CompanyJobSectors
            .Where(cjs => !distinctSectorIds.Contains(cjs.SectorId))
            .ToList();

        foreach (var removed in sectorsToRemove)
        {
            existingJob.CompanyJobSectors.Remove(removed);
        }

        var existingSectorIds = existingJob.CompanyJobSectors.Select(cjs => cjs.SectorId).ToHashSet();
        foreach (var sectorId in distinctSectorIds.Where(sid => !existingSectorIds.Contains(sid)))
        {
            existingJob.CompanyJobSectors.Add(new CompanyJobSector
            {
                CompanyJobId = existingJob.Id,
                SectorId = sectorId
            });
        }

        // 5. Save and invalidate cached pages
        var updatedJob = await _companyJobRepository.UpdateCompanyJobAsync(existingJob, cancellationToken);
        InvalidateJobsCache();

        return updatedJob;
    }

    public async Task DeleteCompanyJobAsync(int id, CancellationToken cancellationToken = default)
    {
        if (id < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(id), id, "Job ID must be greater than 0.");
        }

        var existingJob = await _companyJobRepository.GetTrackedCompanyJobByIdAsync(id, cancellationToken);
        if (existingJob is null)
        {
            throw new KeyNotFoundException($"Company job with ID {id} was not found.");
        }

        await _companyJobRepository.DeleteCompanyJobAsync(existingJob, cancellationToken);
        InvalidateJobsCache();
    }
}
