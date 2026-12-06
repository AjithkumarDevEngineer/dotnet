namespace DOTNET.Controllers;

using Microsoft.AspNetCore.Mvc;
using DOTNET.Models;

[ApiController]
[Route("api/v1/[controller]")]
public class JobsController: ControllerBase
{
    [HttpGet]
    public IActionResult GetJobs()
    {
        var jobs = new List<Job>
        {
            new Job { Id = 1, Title = "Software Engineer", Company = "TechCorp", Location = "New York" },
            new Job { Id = 2, Title = "Data Scientist", Company = "DataWorks", Location = "San Francisco" },
            new Job { Id = 3, Title = "Product Manager", Company = "InnovateX", Location = "Boston" }
        };

        return Ok(jobs);
    }
}