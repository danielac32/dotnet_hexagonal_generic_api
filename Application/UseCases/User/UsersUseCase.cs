using api_generic.Domain.Entities;
using api_generic.Application.Dtos;
using api_generic.Infrastructure.Repositories;
using api_generic.Infrastructure.Services;



namespace api_generic.Application.UseCases;

public class UsersUseCase
{
    private readonly UserRepository _userRepository;

    public UsersUseCase(UserRepository userRepository)
    {
        _userRepository = userRepository;
    }


    public async Task<List<User>> GetAllAsync()
    {
        var user = await _userRepository.GetAllAsync();
        return user;
    }
    public async Task<User?> GetByIdAsync(string id)
    {
        var user = await _userRepository.GetUserByIdOrEmailAsync(id);
        return user;
    }

    public async Task<List<User>> GetByStatusAsync(string status)
    {
        return await _userRepository.GetByStatusAsync(status);
    }

    public async Task<List<User>> GetByRoleAsync(string role) =>
        await _userRepository.GetByRoleAsync(role);

    public async Task<List<User>> GetByDepartmentAsync(string department) =>
        await _userRepository.GetByDepartmentAsync(department);




}
