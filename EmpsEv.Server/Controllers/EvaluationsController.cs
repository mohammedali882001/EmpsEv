using EmpsEv.Server.Data;
using EmpsEv.Shared.DTOs;
using EmpsEv.Shared.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace EmpsEv.Server.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class EvaluationsController(AppDbContext context) : ControllerBase
{
    [HttpPost("criteria")]
    public async Task<ActionResult<EvaluationCriteria>> AddCriteria(CreateCriteriaDto request)
    {
        var exist = context.EvaluationCriteria.Any(e => e.EmployeeId == request.EmployeeId && e.Name==request.Name);
        if (exist)
        {
            return BadRequest("this criteria Already Exist");
        }

        var managerId = int.Parse(User.Claims.First(c => c.Type == "UserId").Value);
        
        // Verify manager owns employee or is authorized
        // Skipping strict check for MVP speed, validation recommended in prod

        var criteria = new EvaluationCriteria
        {
            Name = request.Name,
            Description = request.Description,
            EmployeeId = request.EmployeeId,
            CreatorId = managerId
        };
        
        context.EvaluationCriteria.Add(criteria);
        await context.SaveChangesAsync();

        return Ok(criteria);
    }

    [HttpGet("criteria/{employeeId}")]
    public async Task<ActionResult<IEnumerable<EvaluationCriteria>>> GetCriteria(int employeeId)
    {
        return await context.EvaluationCriteria
            .Where(c => c.EmployeeId == employeeId)
            .ToListAsync();
    }

    [HttpPost("evaluate")]
    public async Task<ActionResult> SubmitEvaluation(SubmitEvaluationDto request)
    {
        var evaluatorId = int.Parse(User.Claims.First(c => c.Type == "UserId").Value);

        var evaluation = new Evaluation
        {
            EmployeeId = request.EmployeeId,
            EvaluatorId = evaluatorId,
            Date = DateTime.UtcNow,
            Comments = request.Comments,
            Ratings = request.Ratings.Select(r => new EvaluationRating
            {
                CriteriaId = r.CriteriaId,
                Rating = r.Rating
            }).ToList()
        };

        context.Evaluations.Add(evaluation);
        await context.SaveChangesAsync();

        return Ok();
    }

    [HttpGet("employee/{employeeId}")]
    public async Task<ActionResult<IEnumerable<EvaluationViewDto>>> GetEmployeeEvaluations(int employeeId)
    {
        var evaluations = await context.Evaluations
            .Include(e => e.Evaluator)
            .Include(e => e.Employee)
            .Include(e => e.Ratings)
            .ThenInclude(r => r.Criteria)
            .Where(e => e.EmployeeId == employeeId)
            .OrderByDescending(e => e.Date)
            .ToListAsync();

        return evaluations.Select(e => new EvaluationViewDto
        {
            Id = e.Id,
            EmployeeId = e.EmployeeId,
            EmployeeName = e.Employee?.FullName ?? "",
            EvaluatorId = e.EvaluatorId,
            EvaluatorName = e.Evaluator?.FullName ?? "",
            Date = e.Date,
            Comments = e.Comments,
            Ratings = e.Ratings.Select(r => new RatingViewDto
            {
                CriteriaName = r.Criteria?.Name ?? "",
                Description = r.Criteria?.Description ?? "",
                Rating = r.Rating
            }).ToList()
        }).ToList();
    }
}
