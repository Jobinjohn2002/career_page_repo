using Microsoft.AspNetCore.Mvc;
using CareerPage.Core.Interfaces;
using CareerPage.Core.DTOs;

namespace CareerPage.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class JobsController : ControllerBase
{
    private readonly IJobRepository _jobRepository;

    public JobsController(IJobRepository jobRepository)
    {
        _jobRepository = jobRepository;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<JobDto>>> GetJobs(
        [FromQuery] string? keyword, 
        [FromQuery] string? location, 
        [FromQuery] string? function)
    {
        var jobs = await _jobRepository.GetAllAsync();

        if (!string.IsNullOrEmpty(keyword))
        {
            jobs = jobs.Where(j => 
                j.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                j.Description.Contains(keyword, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrEmpty(location))
        {
            jobs = jobs.Where(j => j.Location.Equals(location, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrEmpty(function))
        {
            jobs = jobs.Where(j => j.JobFunction.Equals(function, StringComparison.OrdinalIgnoreCase));
        }

        var jobDtos = jobs.Select(j => new JobDto
        {
            Id = j.Id,
            Title = j.Title,
            Location = j.Location,
            JobFunction = j.JobFunction,
            PostingDate = j.PostingDate,
            Description = j.Description,
            Responsibilities = j.Responsibilities,
            Qualifications = j.Qualifications
        });

        return Ok(jobDtos);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<JobDto>> GetJob(int id)
    {
        var job = await _jobRepository.GetByIdAsync(id);

        if (job == null)
        {
            return NotFound();
        }

        var jobDto = new JobDto
        {
            Id = job.Id,
            Title = job.Title,
            Location = job.Location,
            JobFunction = job.JobFunction,
            PostingDate = job.PostingDate,
            Description = job.Description,
            Responsibilities = job.Responsibilities,
            Qualifications = job.Qualifications
        };

        return Ok(jobDto);
    }
}