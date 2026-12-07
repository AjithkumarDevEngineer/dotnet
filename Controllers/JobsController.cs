namespace DOTNET.Controllers;

using Microsoft.AspNetCore.Mvc;
using DOTNET.Models;
using Microsoft.EntityFrameworkCore;
using DOTNET.Data;

[ApiController]
[Route("api/v1/[controller]")]
public class JobsController : ControllerBase
{
    private readonly AppDbContext _context;

    public JobsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/v1/jobs
    [HttpGet]
    public async Task<IActionResult> GetJobs()
    {
        var jobs = await _context.Jobs.ToListAsync();

        return Ok(jobs);
    }

    // GET: api/v1/jobs/1
    [HttpGet("{id}")]
    public async Task<IActionResult> GetJob(int id)
    {
        var job = await _context.Jobs.FindAsync(id);

        if (job == null)
        {
            return NotFound(new
            {
                message = "Job not found"
            });
        }

        return Ok(job);
    }

    // POST: api/v1/jobs
    [HttpPost]
    public async Task<IActionResult> CreateJob(Job job)
    {
        _context.Jobs.Add(job);

        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetJob),
            new { id = job.Id },
            job
        );
    }

    // PUT: api/v1/jobs/1
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateJob(int id, Job updatedJob)
    {
        var job = await _context.Jobs.FindAsync(id);

        if (job == null)
        {
            return NotFound(new
            {
                message = "Job not found"
            });
        }

        job.Title = updatedJob.Title;
        job.Company = updatedJob.Company;
        job.Location = updatedJob.Location;

        await _context.SaveChangesAsync();

        return Ok(job);
    }

    // DELETE: api/v1/jobs/1
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteJob(int id)
    {
        var job = await _context.Jobs.FindAsync(id);

        if (job == null)
        {
            return NotFound(new
            {
                message = "Job not found"
            });
        }

        _context.Jobs.Remove(job);

        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "Job deleted successfully"
        });
    }
}