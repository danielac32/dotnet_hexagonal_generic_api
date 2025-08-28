using Microsoft.AspNetCore.Mvc;
using api_generic.seeder;

namespace api_generic.Api.Controllers;

[ApiController]
[Route("api/seed")]
public class SeedController : ControllerBase
{
    private readonly Seeder _seeder;

    public SeedController(Seeder seeder) =>  _seeder = seeder;

    [HttpGet]
    public async Task<IActionResult> seed()
    {
        try
        {
           await _seeder.Run();
            return Ok(new { success="ok"  });
        }
        catch (Domain.Exceptions.DomainException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
    }
}