

using api_generic.Domain.Entities;
using api_generic.Application.Dtos;
using api_generic.Infrastructure.Repositories;
using api_generic.Infrastructure.Services;


namespace api_generic.Application.UseCases;

public class LoginUserUseCase
{
    private readonly UserRepository _userRepository;
    private readonly PasswordService _passwordService;
    private readonly TokenService _tokenService;


    public LoginUserUseCase(
           UserRepository userRepository,
           PasswordService passwordService,
           TokenService tokenService)
    {
        _userRepository = userRepository;
        _passwordService = passwordService;
        _tokenService = tokenService;
    }

    public async Task<object> ExecuteAsync(LoginUserDto dto)
    {
        var user = await _userRepository.GetByEmailAsync(dto.Email);
        if (user == null || !user.IsActive)
            throw new Domain.Exceptions.DomainException("Credenciales inválidas 1.");

        if (!_passwordService.Verify(user.Password, dto.Password))
            throw new Domain.Exceptions.DomainException("Credenciales inválidas 2.");

        //return _tokenService.GenerateJwtToken(user.Email,user.Role,user.Id);
        /*return new AuthResponseDto(
            Token: _tokenService.GenerateJwtToken(user.Email, user.Role, user.Id),
            UserId: user.Id, // Use actual user ID instead of 0
            Name: user.Name, // Use actual name or fallback to email
            Email: user.Email,
            Role: user.Role
        );*/
        return new
        {
            Token = _tokenService.GenerateJwtToken(user.Email, user.Role, user.Id),
            name = user.Name,
            email = user.Email,
            role = user.Role,
            department = user.Department
        };
    }


 


}