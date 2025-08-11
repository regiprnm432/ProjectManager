using System.ComponentModel.DataAnnotations;

namespace ProjectManager.Api.Models.Dtos;

public record RegisterRequest([Required, EmailAddress] string Email, [Required] string Name, [Required, MinLength(6)] string Password);
public record LoginRequest([Required, EmailAddress] string Email, [Required] string Password);
public record AuthResponse(string Token);
