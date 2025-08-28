using System.ComponentModel.DataAnnotations;

namespace api_generic.Application.Dtos;

public record RegisterUserDto(
    [Required(ErrorMessage = "El email es obligatorio.")]
    [EmailAddress(ErrorMessage = "El formato del email no es válido.")]
    [StringLength(50, ErrorMessage = "El email no puede exceder 50 caracteres.")]
    string Email,

    [Required(ErrorMessage = "La contraseña es obligatoria.")]
    [MinLength(6, ErrorMessage = "La contraseña debe tener al menos 6 caracteres.")]
    [MaxLength(20, ErrorMessage = "La contraseña no puede exceder 20 caracteres.")]
    [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).+$", 
        ErrorMessage = "La contraseña debe contener mayúsculas, minúsculas y números.")]
    string Password,

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 100 caracteres.")]
    string Name,

    [Required(ErrorMessage = "El departamento es obligatorio.")]
    [StringLength(50, ErrorMessage = "El departamento no puede exceder 50 caracteres.")]
    string Department,

    [Required(ErrorMessage = "El rol es obligatorio.")]
    string Role,

    [Required(ErrorMessage = "El cargo es obligatorio.")]
    string Position,

    string? ProfileImage,

    bool? IsActive
);



public record LoginUserDto(
    [Required(ErrorMessage = "El email es obligatorio.")]
    [EmailAddress(ErrorMessage = "El formato del email no es válido.")]
    string Email,

    [Required(ErrorMessage = "La contraseña es obligatoria.")]
    string Password
);

public record AuthResponseDto(
    string? Token,
    int UserId,
    string Name,
    string Email,
    string Role
); 