using Microsoft.AspNetCore.Mvc;

using StudentManagementAPI.Data;

using StudentManagementAPI.Models;
namespace StudentManagementAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class StudentController : ControllerBase

{
    private readonly DataContextDapper _dapper;
    public StudentController(IConfiguration config)
{
    _dapper = new DataContextDapper(config);
}
[HttpGet("GetStudents")]
public IEnumerable<Student> GetStudents()
{
    string sql =
        "SELECT * FROM Students";

    return _dapper.LoadData<Student>(sql);
}
[HttpPost("AddStudent")]
public bool AddStudent(Student student)
{
    string sql = @"
        INSERT INTO Students
        (
            FirstName,
            LastName,
            Email,
            Department,
            Age
        )
        VALUES
        (
            '" + student.FirstName + @"',
            '" + student.LastName + @"',
            '" + student.Email + @"',
            '" + student.Department + @"',
            " + student.Age + ")";

    return _dapper.Execute(sql);
}

}