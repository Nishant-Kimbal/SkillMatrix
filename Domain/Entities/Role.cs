using System;
using System.ComponentModel.DataAnnotations;

namespace Domain.Entities;

public class Role : AuditableEntity<Guid>
{
    
    [Required]
    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;
    
    [MaxLength(200)]
    public string? Description { get; set; }
    
    // Collections
    public ICollection<User> Users { get; set; } = new List<User>();
}
