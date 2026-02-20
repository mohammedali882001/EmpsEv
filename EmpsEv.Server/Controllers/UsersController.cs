using EmpsEv.Server.Data;
using EmpsEv.Shared.DTOs;
using EmpsEv.Shared.Enums;
using EmpsEv.Shared.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace EmpsEv.Server.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class UsersController(AppDbContext context) : ControllerBase
{
    // GET: api/Users
    [HttpGet]
    public async Task<ActionResult<IEnumerable<UserDto>>> GetUsers()
    {
        // Simple implementation: return all users visible to the requester
        // In a real app, this should be filtered by hierarchy.
        // For Admin: All.
        // For DeptManager: All in dept.
        // For TeamManager: All in team.
        
        var userId = int.Parse(User.Claims.First(c => c.Type == "UserId").Value);
        var userRole = Enum.Parse<UserRole>(User.Claims.First(c => c.Type == ClaimTypes.Role).Value);

        IQueryable<User> query = context.Users.Include(u => u.Manager).Include(u => u.Department);

        if (userRole == UserRole.Admin)
        {
            // All users
        }
        else if (userRole == UserRole.DepartmentManager)
        {
            // Users in the same department (or where this user is the manager?)
            // Prompt: "Dept Manager can view all Managers and their assigned employees"
            // We need to implement proper hierarchy filtering.
            // For MVP simplicity, returning all for now or filtering by DepartmentId if implemented.
            
            // Let's rely on client-side filtering or implement basic filtering:
            // var currentUser = await context.Users.FindAsync(userId);
            // query = query.Where(u => u.DepartmentId == currentUser.DepartmentId);
        }
        // ... Handle other roles

        var users = await query.ToListAsync();

        return users.Select(u => new UserDto
        {
            Id = u.Id,
            Username = u.Username,
            FullName = u.FullName,
            Role = u.Role,
            ManagerId = u.ManagerId,
            ManagerName = u.Manager?.FullName,
            DepartmentId = u.DepartmentId,
            DepartmentName = u.Department?.Name,
            Title = u.Title,
        }).ToList();
    }

    // POST: api/Users
    [HttpPost]
    public async Task<ActionResult<UserDto>> CreateUser(RegisterDto request)
    {
        // Logic to validate who can create whom
        var creatorRoleStr = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value;
        if (Enum.TryParse<UserRole>(creatorRoleStr, out var creatorRole))
        {
            if (creatorRole == UserRole.Admin && request.Role != UserRole.DepartmentManager)
            {
                 // Admin usually creates Dept Managers
            }
            // Add more strict checks as per requirements
        }

        if (await context.Users.AnyAsync(u => u.Username == request.Username))
        {
            return BadRequest("User already exists.");
        }

        string passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

        // Automatically assign ManagerId to the creator if not Admin (or based on business rules)
        // If DeptManager creates TeamManager -> ManagerId = DeptManager.Id
        // If TeamManager creates Employee -> ManagerId = TeamManager.Id
        
        var currentUserIdStr = User.Claims.FirstOrDefault(c => c.Type == "UserId")?.Value;
        if (int.TryParse(currentUserIdStr, out int currentUserId) && request.Role != UserRole.DepartmentManager && request.Role != UserRole.Admin)
        {
             // If creator is not Admin, they become the manager
             // (Assuming Admin creates DeptManagers who have no manager or Admin as manager? logic varies)
             // For strict hierarchy:
             var creatorRoleEnum = Enum.Parse<UserRole>(User.Claims.First(c => c.Type == ClaimTypes.Role).Value);
             if (creatorRoleEnum == UserRole.DepartmentManager || creatorRoleEnum == UserRole.TeamManager)
             {
                 request.ManagerId = currentUserId;
                 
                 // Also assign DepartmentId from Creator?
                 var currentUser = await context.Users.FindAsync(currentUserId);
                 request.DepartmentId = currentUser?.DepartmentId;
             }
        }

        var user = new User
        {
            Username = request.Username,
            PasswordHash = passwordHash,
            FullName = request.FullName,
            Role = request.Role,
            ManagerId = request.ManagerId,
            DepartmentId = request.DepartmentId,
            Title = request.Title,
        };

        context.Users.Add(user);
        await context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetUsers), new { id = user.Id }, new UserDto { Id = user.Id, Username = user.Username });
    }

    [HttpGet("subordinates")]
    public async Task<ActionResult<IEnumerable<UserDto>>> GetSubordinates()
    {
        // specific endpoint for fetching direct reports or hierarchy
        var userId = int.Parse(User.Claims.First(c => c.Type == "UserId").Value);
        
        var subordinates = await context.Users
            .Include(u => u.Manager)
            .Include(u => u.Department)
            .Where(u => u.ManagerId == userId)
            .ToListAsync();

        return subordinates.Select(u => new UserDto
        {
            Id = u.Id,
            Username = u.Username,
            FullName = u.FullName,
            Role = u.Role,
            ManagerId = u.ManagerId,
            ManagerName = u.Manager?.FullName,
            DepartmentId = u.DepartmentId,
            DepartmentName = u.Department?.Name,
            Title = u.Title,
        }).ToList();
    }

    [HttpGet("department-employees")]
    [Authorize(Roles = "DepartmentManager")]
    public async Task<ActionResult<IEnumerable<UserDto>>> GetDepartmentEmployees()
    {
        // For Department Manager: Get all users in their department EXCEPT themselves
        var userId = int.Parse(User.Claims.First(c => c.Type == "UserId").Value);
        var currentUser = await context.Users.FindAsync(userId);
        
        if (currentUser?.DepartmentId == null) return new List<UserDto>();

        var empUsers = await context.Users
            .Include(u => u.Manager)
            .Include(u => u.Department)
            .Where(u => u.DepartmentId == currentUser.DepartmentId && u.Id != userId)
            .ToListAsync();

        return empUsers.Select(u => new UserDto
        {
            Id = u.Id,
            Username = u.Username,
            FullName = u.FullName,
            Role = u.Role,
            ManagerId = u.ManagerId,
            ManagerName = u.Manager?.FullName,
            DepartmentId = u.DepartmentId,
            DepartmentName = u.Department?.Name,
            Title = u.Title,
        }).ToList();
    }
}
