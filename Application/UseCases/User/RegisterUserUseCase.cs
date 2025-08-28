using api_generic.Domain.Entities;
//using api_generic.Domain.Services;
//using api_generic.Application.Ports;
using api_generic.Application.Dtos;
using api_generic.Infrastructure.Repositories;
using api_generic.Infrastructure.Services;
//using api_generic.Infrastructure.Persistence.model;




namespace api_generic.Application.UseCases;

public class RegisterUserUseCase
{
    private readonly UserRepository _userRepository;
    private readonly PasswordService _passwordService;

    public RegisterUserUseCase(
        UserRepository userRepository,
        PasswordService passwordService)
    {
        _userRepository = userRepository;
        _passwordService = passwordService;
    }

    public async Task<object> ExecuteAsync(RegisterUserDto dto)
    {
        var existingUser = await _userRepository.GetByEmailAsync(dto.Email);
        if (existingUser != null)
            throw new Exception("El correo ya está registrado.");

        var user = new User
        {
            Email = dto.Email,
            Name = dto.Name,
            Department = dto.Department,
            Password = _passwordService.Hash(dto.Password),
            Role = dto.Role ?? "USER",
            Position= dto.Position,
            IsActive = true//createDto.IsActive ?? false //true
        };


        var createdUser = await _userRepository.CreateUserAsync(user);

        return new {
             name = createdUser.Name,
             email = createdUser.Email,
             role = createdUser.Role,
             department = createdUser.Department
        };
    }
}


