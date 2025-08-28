using Microsoft.AspNetCore.Mvc;
using api_generic.Application.UseCases;
using api_generic.Application.Dtos;
using Microsoft.AspNetCore.Authorization;
namespace api_generic.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly LoginUserUseCase _loginUseCase;
    private readonly RegisterUserUseCase _registerUseCase;

    public AuthController(LoginUserUseCase loginUseCase,RegisterUserUseCase registerUseCase) {
        _loginUseCase = loginUseCase;
        _registerUseCase = registerUseCase;
    } 

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginUserDto dto)
    {
        try
        {
            var user = await _loginUseCase.ExecuteAsync(dto);
            return Ok(new { user });
        }
        catch (Domain.Exceptions.DomainException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
    }

    [HttpPost("register")]
    //[Authorize]
    public async Task<IActionResult> Register([FromBody] RegisterUserDto dto)
    {
        try
        {
            var user = await _registerUseCase.ExecuteAsync(dto);
            return Ok(new { user });
        }
        catch (Domain.Exceptions.DomainException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
    }
}