using EmpsEv.Shared.Enums;
using System.ComponentModel.DataAnnotations;

namespace EmpsEv.Shared.DTOs;

public class CreateCriteriaDto
{
    [Required]
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int EmployeeId { get; set; }
}

public class SubmitEvaluationDto
{
    public int EmployeeId { get; set; }
    public string? Comments { get; set; }
    public List<RatingDto> Ratings { get; set; } = new();
}

public class RatingDto
{
    public int CriteriaId { get; set; }
    public RatingLevel Rating { get; set; }
}

public class EvaluationViewDto
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public int EvaluatorId { get; set; }
    public string EvaluatorName { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public string? Comments { get; set; }
    public List<RatingViewDto> Ratings { get; set; } = new();
    public string OverallStatus { get; set; } = string.Empty; 
}

public class RatingViewDto
{
    public string CriteriaName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public RatingLevel Rating { get; set; }
}
