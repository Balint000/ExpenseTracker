using System.ComponentModel.DataAnnotations;

namespace Domain.Entities;

public class User
{
    public int Id { get; set; }
    [MinLength(4), MaxLength(50)]
    public required string Username { get; set; }
    [MinLength(8), MaxLength(50)]
    public string PasswordHash { get; set; } = string.Empty;
    [EmailAddress]
    public required string Email { get; set; }
    public required string Firstname { get; set; }
    public required string Lastname { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}