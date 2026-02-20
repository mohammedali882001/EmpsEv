using System.ComponentModel.DataAnnotations;

namespace EmpsEv.Shared.Models;

public class Department
{
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;

    public int? ManagerId { get; set; } 
    public User? Manager { get; set; }
}
