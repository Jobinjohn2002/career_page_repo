using Microsoft.AspNetCore.Mvc;

namespace CareerPage.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HomeController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new { 
            message = "API is running",
            version = "1.0",
            timestamp = DateTime.UtcNow 
        });
    }
    
    [HttpGet("health")]
    public IActionResult Health()
    {
        return Ok(new { status = "healthy" });
    }
}