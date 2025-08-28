using Microsoft.AspNetCore.Mvc;
using api_generic.Application.UseCases;
using api_generic.Application.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Configuration.UserSecrets;
using System.Text.RegularExpressions; 
using api_generic.Infrastructure.Services;


namespace api_generic.Api.Controllers;

[ApiController]
[Route("api/users")]

public class UsersController : ControllerBase
{
    private readonly UsersUseCase _usersUseCase;
    protected readonly ApiResponseService _apiResponseService;
    public UsersController(UsersUseCase usersUseCase, ApiResponseService apiResponseService)
    {
        _usersUseCase = usersUseCase;
        _apiResponseService = apiResponseService;
    }

    [HttpGet]
    public Task<IActionResult> GetAll()
    {
        return _apiResponseService.ExecuteAsync(async () =>
        {
            var users = await _usersUseCase.GetAllAsync();
            return Ok(new { users, total = users.Count() });
        });
    }

    [HttpGet("{id}")]
    public Task<IActionResult> GetById([FromRoute] string id)
    {
        return _apiResponseService.ExecuteAsync(async () =>
        {
            if (string.IsNullOrWhiteSpace(id))
                return BadRequest(new { message = "ID es requerido" });

            var user = await _usersUseCase.GetByIdAsync(id);
            
            return user == null 
                ? NotFound(new { message = $"Usuario con ID {id} no encontrado" }) 
                : Ok(user);
        });
    }

    [HttpGet("filter")]
    public Task<IActionResult> GetByStatus([FromQuery] string? status)
    {
        return _apiResponseService.ExecuteAsync(async () =>
        {
            if (string.IsNullOrWhiteSpace(status))
            {
                return BadRequest(new
                {
                    message = "El parámetro 'status' es requerido",
                    example = "?status=active"
                });
            }

            if (!System.Text.RegularExpressions.Regex.IsMatch(status, @"^[a-zA-Z\sáéíóúÁÉÍÓÚñÑ]+$"))
            {
                return BadRequest("El status solo puede contener letras y espacios");
            }

            var users = await _usersUseCase.GetByStatusAsync(status);

            if (users == null || !users.Any())
            {
                return NotFound(new
                {
                    message = $"No se encontraron usuarios con status: {status}",
                    suggestedStatuses = new[] { "active", "inactive", "pending" }
                });
            }

            return Ok(new
            {
                users,
                total = users.Count(),
                status = status
            });
        });
    }

    // Implementa los demás endpoints de la misma manera...
    [HttpGet("role")]
    public Task<IActionResult> GetByRole([FromQuery] string? role)
    {
        return _apiResponseService.ExecuteAsync(async () =>
        {
            // Tu lógica específica aquí
            if (string.IsNullOrWhiteSpace(role))
            {
                return BadRequest(new
                {
                    message = "El parámetro 'role' es requerido",
                    example = "?role=admin"
                });
            }

            var users = await _usersUseCase.GetByRoleAsync(role);
            
            if (users == null || !users.Any())
            {
                return NotFound(new
                {
                    message = $"No se encontraron usuarios con role: {role}"
                });
            }

            return Ok(new { users, total = users.Count() });
        });
    }

    [HttpGet("department")]
    public Task<IActionResult> GetByDepartment([FromQuery] string? department)
    {
        return _apiResponseService.ExecuteAsync(async () =>
        {
            // Tu lógica específica aquí
            if (string.IsNullOrWhiteSpace(department))
            {
                return BadRequest(new
                {
                    message = "El parámetro 'department' es requerido",
                    example = "?department=IT"
                });
            }

            var users = await _usersUseCase.GetByDepartmentAsync(department);
            
            if (users == null || !users.Any())
            {
                return NotFound(new
                {
                    message = $"No se encontraron usuarios con department: {department}"
                });
            }

            return Ok(new { users, total = users.Count() });
        });
    }
}