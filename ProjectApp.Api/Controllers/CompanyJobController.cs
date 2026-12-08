using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProjectApp.Api.Common;
using ProjectApp.Api.DTOs;
using ProjectApp.Api.DTOs.CompanyJobDtos;
using ProjectApp.Api.Interfaces.Services;
using ProjectApp.Domain.Entities;

namespace ProjectApp.Api.Controllers
{
    [Route("api/CompanyJob")]
    [ApiController]
    public class CompanyJobController( ICompanyJobService service, ILogger<CompanyJobController> logger) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<PagedResponse<CompanyJobResponseDto>>> GetCompanyJobsAsync([FromQuery] PaginationParameters paginationParameters, 
            CancellationToken cancellationToken)
        {
            var jobs  = await service.GetCompanyJobsAsync(paginationParameters, cancellationToken);
            logger.LogInformation($"{paginationParameters.PageSize}");
            return Ok(jobs);
        }

        // GET: api/CompanyJob?PageNumber=1&PageSize=10&ProvinceId=1&SectorId=2
        [HttpGet("filter/")]
        [ProducesResponseType(typeof(PagedResponse<CompanyJobResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<PagedResponse<CompanyJobResponseDto>>> GetCompanyJobsByfilterAsync([FromQuery] CompanyJobFilterParameters parameters, 
             CancellationToken cancellationToken)
        {
            var jobs = await service.GetCompanyJobsByFilterAsync(parameters, cancellationToken);
            if(jobs == null)
            {
                return NotFound(new {Message = $" No Jobs found in this province {parameters.ProvinceId}"});
            }
            return Ok(jobs);
        }

        // POST: api/CompanyJob
        [HttpPost]
        [ProducesResponseType(typeof(CompanyJobResponseDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<CompanyJobResponseDto>> CreateCompanyJob(
            [FromBody] CreateCompanyJobDto request,
            CancellationToken cancellationToken)
        {
            var createdJob = await service.CreateCompanyJobAsync(request, cancellationToken);

            return CreatedAtAction(
                nameof(GetCompanyJobById),
                new { id = createdJob.JobId },
                createdJob);
        }

        // GET: api/CompanyJob/101
        [HttpGet("{id:int:min(1)}")]
        [ProducesResponseType(typeof(CompanyJobResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<CompanyJobResponseDto>> GetCompanyJobById(
            int id,CancellationToken cancellationToken)
        {
            var job = await service.GetCompanyJobByIdAsync(id, cancellationToken);
            return Ok(job);
        }

        // PUT: api/CompanyJob/101
        [HttpPut("{id:int:min(1)}")]
        [ProducesResponseType(typeof(CompanyJobResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<CompanyJobResponseDto>> UpdateCompanyJob(
            int id,
            [FromBody] UpdateCompanyJobDto request,
            CancellationToken cancellationToken)
        {
            var updatedJob = await service.UpdateCompanyJobAsync(id, request, cancellationToken);
            return Ok(updatedJob);
        }

        // DELETE: api/CompanyJob/101
        [HttpDelete("{id:int:min(1)}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteCompanyJob(
            int id,
            CancellationToken cancellationToken)
        {
            await service.DeleteCompanyJobAsync(id, cancellationToken);
            return NoContent();
        }

    }
}
