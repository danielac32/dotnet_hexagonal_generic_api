using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace api_generic.Infrastructure.Services
{
    public class ApiResponseService
    {
        private readonly ILogger<ApiResponseService> _logger;

        public ApiResponseService(ILogger<ApiResponseService> logger)
        {
            _logger = logger;
        }

        public async Task<IActionResult> ExecuteAsync(Func<Task<IActionResult>> action)
        {
            try
            {
                return await action();
            }
            catch (Domain.Exceptions.DomainException ex)
            {
                _logger.LogWarning(ex, "Domain exception");
                return new UnauthorizedObjectResult(new { message = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Resource not found");
                return new NotFoundObjectResult(new { message = "Recurso no encontrado" });
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Bad request");
                return new BadRequestObjectResult(new { message = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogWarning(ex, "Unauthorized access");
                return new UnauthorizedObjectResult(new { message = "Acceso no autorizado" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error");
                return new ObjectResult(new { message = "Error interno del servidor" })
                {
                    StatusCode = StatusCodes.Status500InternalServerError
                };
            }
        }
    }
}