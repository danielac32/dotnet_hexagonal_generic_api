namespace api_generic.Domain.Entities;

public class User
{
    public int Id { get; set; }
    public required string Email { get; set; }
    public required string Password { get; set; }
    public required string Name { get; set; }
    public string Role { get; set; } = "USER";
    public required string Department { get; set; }
    public bool IsActive { get; set; } = true;
    public string? ProfileImage { get; set; }
    public string Position { get; set; } = "Analista";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;


    public User() { }
    
    /*public User(string email, string password, string name, string department, string role, string position)
    {
        Email = email;
        Password = password;
        Name = name;
        Department = department;
        Role = role;
        Position = position;
    }*/
 
}