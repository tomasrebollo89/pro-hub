using ProHub.Domain.Enums;

namespace ProHub.Domain.Models;

public class User
{
    public Guid Id { get; set; }
    public string ExternalId { get; set; } // For integration with external systems
    public AuthProvider AuthProvider { get; set; }
    public required string Email { get; set; }
    public required string PasswordHash { get; set; }
    public UserType Type { get; set; }
    public required string Name { get; set; }
    public required string LastName { get; set; }
    public required string PhoneNumber { get; set; }
    public required string Country { get; set; }
    public required string Province { get; set; }
    public required string City { get; set; }
    public bool IsActive { get; set; }
    public required DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public virtual Professional ProfessionalProfile { get; set; }
}