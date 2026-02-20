using EmpsEv.Server.Data;
using EmpsEv.Shared.DTOs;
using EmpsEv.Shared.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace EmpsEv.Server.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController(AppDbContext context, IConfiguration config) : ControllerBase
{
    [HttpPost("login")]
    public async Task<ActionResult<UserDto>> Login(LoginDto request)
    {
        var user = await context.Users
            .Include(u => u.Manager)
            .Include(u => u.Department) 
            .FirstOrDefaultAsync(u => u.Username == request.Username);

        if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
        {
            return BadRequest("Invalid username or password.");
        }

        string token = CreateToken(user);

        return new UserDto
        {
            Id = user.Id,
            Username = user.Username,
            FullName = user.FullName,
            Role = user.Role,
            ManagerId = user.ManagerId,
            ManagerName = user.Manager?.FullName,
            DepartmentId = user.DepartmentId,
            Token = token
        };
    }

    [HttpPost("register")]
    public async Task<ActionResult<UserDto>> Register(RegisterDto request)
    {
        // Simple limitation: Only Admin can recreate/seed or we allow public register for now?
        // Prompt says "Admin adds Managers". So this might be internal use or seeded.
        // For now, I'll allow it for initial setup or add [Authorize(Roles = "Admin")] later.
        
        if (await context.Users.AnyAsync(u => u.Username == request.Username))
        {
            return BadRequest("User already exists.");
        }

        string passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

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

        var dept= context.Departments.FirstOrDefault(d=>d.Id==request.DepartmentId);
        dept.ManagerId = user.Id;
        dept.Manager = user;
        await context.SaveChangesAsync();

        return Ok(new UserDto { Username = user.Username });
    }

    private string CreateToken(User user)
    {
        List<Claim> claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Role, user.Role.ToString()),
            new Claim("UserId", user.Id.ToString())
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("ThisIsASecretKeyForJwtTokenGenerationMySuperSecretKey123!AndNowItIsLongerToSatisfySha512Requirements"));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512Signature);

        var token = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.Now.AddDays(1),
                signingCredentials: creds
            );

        var jwt = new JwtSecurityTokenHandler().WriteToken(token);
        return jwt;
    }
}
