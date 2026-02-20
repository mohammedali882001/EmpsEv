using EmpsEv.Shared.Enums;
using EmpsEv.Shared.Models;

namespace EmpsEv.Server.Data;

public static class DbInitializer
{
    public static void Initialize(AppDbContext context)
    {
        // context.Database.EnsureCreated(); // Or rely on migrations

        if (context.Users.Any())
        {
            return;
        }

        // 1. Admin
        var admin = new User
        {
            Username = "admin",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
            FullName = "System Administrator",
            Role = UserRole.Admin
        };
        context.Users.Add(admin);
        context.SaveChanges();

        //// 2. Department & Dept Manager
        //var deptMgr = new User
        //{
        //    Username = "deptmgr",
        //    PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456"),
        //    FullName = "Ahmed (Dept Mgr)",
        //    Role = UserRole.DepartmentManager,
        //    ManagerId = admin.Id
        //};
        //context.Users.Add(deptMgr);
        //context.SaveChanges();

        //var dept = new Department { Name = "IT Department", ManagerId = deptMgr.Id };
        //context.Departments.Add(dept);
        //context.SaveChanges();

        //deptMgr.DepartmentId = dept.Id;
        //context.SaveChanges();

        //// 3. Team Manager
        //var teamMgr = new User
        //{
        //    Username = "teammgr",
        //    PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456"),
        //    FullName = "Sarah (Team Mgr)",
        //    Role = UserRole.TeamManager,
        //    ManagerId = deptMgr.Id,
        //    DepartmentId = dept.Id
        //};
        //context.Users.Add(teamMgr);
        //context.SaveChanges();

        //// 4. Employee
        //var emp = new User
        //{
        //    Username = "employee",
        //    PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456"),
        //    FullName = "Ali (Developer)",
        //    Role = UserRole.Employee,
        //    ManagerId = teamMgr.Id,
        //    DepartmentId = dept.Id
        //};
        //context.Users.Add(emp);
        //context.SaveChanges();

        //// 5. Criteria
        //var criteria1 = new EvaluationCriteria
        //{
        //    Name = "Coding Quality",
        //    Description = "Writes clean, maintainable code",
        //    EmployeeId = emp.Id,
        //    CreatorId = teamMgr.Id
        //};
        //var criteria2 = new EvaluationCriteria
        //{
        //    Name = "Punctuality",
        //    Description = "Attends meetings on time",
        //    EmployeeId = emp.Id,
        //    CreatorId = teamMgr.Id
        //};
        //context.EvaluationCriteria.AddRange(criteria1, criteria2);
        //context.SaveChanges();

        //// 6. Evaluation
        //var evaluation = new Evaluation
        //{
        //    EvaluatorId = teamMgr.Id,
        //    EmployeeId = emp.Id,
        //    Date = DateTime.UtcNow.AddDays(-2),
        //    Comments = "Good performance overall.",
        //    Ratings = new List<EvaluationRating>
        //    {
        //        new EvaluationRating { Criteria = criteria1, Rating = RatingLevel.OnTarget },
        //        new EvaluationRating { Criteria = criteria2, Rating = RatingLevel.S1 }
        //    }
        //};
        //context.Evaluations.Add(evaluation);
        //context.SaveChanges();
    }
}
