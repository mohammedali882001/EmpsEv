using EmpsEv.Shared.Enums;
using System.ComponentModel.DataAnnotations;

namespace EmpsEv.Shared.Models;

public class Evaluation
{
    public int Id { get; set; }

    public int EvaluatorId { get; set; } // Manager who did the evaluation
    public User? Evaluator { get; set; }

    public int EmployeeId { get; set; } // Employee being evaluated
    public User? Employee { get; set; }

    public DateTime Date { get; set; } = DateTime.UtcNow;

    public string? Comments { get; set; }

    public List<EvaluationRating> Ratings { get; set; } = new();
}

public class EvaluationRating
{
    public int Id { get; set; }

    public int EvaluationId { get; set; }

    public int CriteriaId { get; set; }
    public EvaluationCriteria? Criteria { get; set; }

    public RatingLevel Rating { get; set; }
}
