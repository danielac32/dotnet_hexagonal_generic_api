/*using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

namespace api_generic.Infrastructure.Persistence.model
{
    public class Role
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        public Role(string name) => Name = name;

        public Role CopyWith(string? name = null)
        {
            if (name != null) Name = name;
            return this;
        }
    }
 

    public class User
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; }

        [Required]
        [JsonIgnore] // ← No expongas contraseñas
        [StringLength(255)]
        public string Password { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [Required]
        [StringLength(50)]
        public string Role { get; set; } = "USER";

        [Required]
        [StringLength(100)]
        public string Department { get; set; }

        public bool IsActive { get; set; } = true;

        [StringLength(255)]
        public string? ProfileImage { get; set; }

        [Required]
        [StringLength(100)]
        public string Position { get; set; } = "Analista";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        

        public User() { }

        public User(string email, string password, string name, string department, string role, string position, DateTime createdAt, DateTime updatedAt)
        {
            Email = email;
            Password = password;
            Name = name;
            Department = department;
            Role = role;
            Position = position;
            CreatedAt = createdAt;
            UpdatedAt = updatedAt;
        }

        public User CopyWith(string? email = null, string? password = null, string? name = null,
                        string? role = null, string? department = null, bool? isActive = null,
                        string? position = null, string? profileImage = null)
        {
            if (email != null) Email = email;
            if (password != null) Password = password;
            if (name != null) Name = name;
            if (role != null) Role = role;
            if (department != null) Department = department;
            if (isActive != null) IsActive = isActive.Value;
            if (position != null) Position = position;
            if (profileImage != null) ProfileImage = profileImage;

            UpdatedAt = DateTime.UtcNow;
            return this;
        }
    }

}*/