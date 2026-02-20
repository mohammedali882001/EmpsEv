using EmpsEv.Server.Data;
using EmpsEv.Shared.DTOs;
using EmpsEv.Shared.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmpsEv.Server.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class DepartmentsController(AppDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Department>>> GetDepartments()
    {
        return await context.Departments.Include(d => d.Manager).ToListAsync();
    }

    [HttpPost]
    public async Task<ActionResult<Department>> CreateDepartment(Department department)
    {
        var exist=context.Departments.Any(d => d.Name == department.Name);
        if (exist) 
        {
            return BadRequest("This Departement Exist");
        }
        context.Departments.Add(department);
        await context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetDepartments), new { id = department.Id }, department);
    }

    [HttpPut]
    public async Task<ActionResult<Department>> AssignDepartmentToManager(AssignDeptToManagerDto assign)
    {
        var dept= context.Departments.FirstOrDefault(d=>d.Id==assign.DeptId);
        dept.ManagerId=assign.ManagerId;
        context.Departments.Update(dept);
        await context.SaveChangesAsync();
        return CreatedAtAction(nameof(AssignDepartmentToManager), new { deptId = assign.DeptId }, dept);
    }
}
