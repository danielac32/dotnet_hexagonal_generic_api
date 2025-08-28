using Microsoft.EntityFrameworkCore;
using api_generic.Infrastructure.Persistence;
using api_generic.Domain.Entities;
//using api_generic.Infrastructure.Persistence.model;
 


namespace api_generic.Infrastructure.Repositories;

public class UserRepository
{
    private readonly AppDbContext _context;

    public UserRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<User>> GetAllAsync() =>
        await _context.Users.ToListAsync();

    public async Task<User?> GetByIdAsync(int id) =>
        await _context.Users.FindAsync(id);// BUSCA DIRECTAMENTE POR PRIMARY KEY


    public async Task<User?> GetUserByIdOrEmailAsync(string identifier)
    {
        if (string.IsNullOrWhiteSpace(identifier))
            throw new ArgumentException("El identificador no puede estar vacío");

        // Verifica si el parámetro es un ID numérico
        if (int.TryParse(identifier, out int userId))
        {

            return await _context.Users.FindAsync(userId);
        }
        // Si no es numérico, asume que es un Email (sin validar formato para mayor flexibilidad)
        else
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Email == identifier);
        }
    }
    public async Task<User?> GetByEmailAsync(string email) =>
        await _context.Users.FirstOrDefaultAsync(u => u.Email == email);

    public async Task<List<User>> GetByStatusAsync(string status)
    {
        return status.ToLower() switch
        {
            "active" => await _context.Users.Where(u => u.IsActive).ToListAsync(),
            "inactive" => await _context.Users.Where(u => !u.IsActive).ToListAsync(),
            "all" => await _context.Users.ToListAsync(),
            _ => throw new ArgumentException("Status inválido. Usa 'active', 'inactive' o 'all'")
        };
    }

    public async Task<List<User>> GetByRoleAsync(string role) =>
        await _context.Users.Where(u => u.Role == role).ToListAsync();

    public async Task<List<User>> GetByDepartmentAsync(string department) =>
        await _context.Users.Where(u => u.Department == department).ToListAsync();

    public async Task<User> CreateUserAsync(User user)
    {
        user.CreatedAt = DateTime.UtcNow;
        user.UpdatedAt = DateTime.UtcNow;

        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        return user;
    }

}