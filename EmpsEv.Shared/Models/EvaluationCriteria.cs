using System.ComponentModel.DataAnnotations;

namespace EmpsEv.Shared.Models;

public class EvaluationCriteria
{
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;
    
    public string Description { get; set; } = string.Empty;

    // The Manager who defined this criteria
    public int CreatorId { get; set; } 

    // The Employee this criteria is assigned to
    public int EmployeeId { get; set; }
    
}
