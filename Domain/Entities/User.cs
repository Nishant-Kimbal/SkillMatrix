using System;
using System.ComponentModel.DataAnnotations;

namespace Domain.Entities;

public class User : AuditableEntity<Guid>
{
    
    [Required]
    [MaxLength(100)]
    public string FirstName { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(100)]
    public string LastName { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(150)]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(255)]
    public string PasswordHash { get; set; } = string.Empty;
    
    [MaxLength(255)]
    public string? PhoneNumber { get; set; }
    public DateTime? LastLoginAt { get; set; }
    
    // Navigation properties
    public Guid RoleId { get; set; }
    public Role Role { get; set; } = null!;
}
