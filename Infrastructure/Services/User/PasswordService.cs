
using BC = BCrypt.Net.BCrypt;


namespace api_generic.Infrastructure.Services;

public class PasswordService  
{
    public string Hash(string password) => BC.HashPassword(password);
    public bool Verify(string hashedPassword, string password) => BC.Verify(password, hashedPassword);
}