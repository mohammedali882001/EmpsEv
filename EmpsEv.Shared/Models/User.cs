using EmpsEv.Shared.Enums;
using System.ComponentModel.DataAnnotations;

namespace EmpsEv.Shared.Models;

public class User
{
    public int Id { get; set; }

    [Required]
    public string Username { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    [Required]
    public string FullName { get; set; } = string.Empty;

    public UserRole Role { get; set; }

    // Hierarchy
    public int? ManagerId { get; set; }
    public User? Manager { get; set; }

    public int? DepartmentId { get; set; }
     public Department? Department { get; set; } 
}
