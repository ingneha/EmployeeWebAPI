using Dapper;
using EmployeeWebAPI.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace EmployeeApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class EmployeesController : ControllerBase
{
    private readonly IConfiguration _configuration;

    public EmployeesController(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllEmployees()
    {
        var connectionString = _configuration
            .GetConnectionString("DefaultConnection");

        //var assembly = typeof(SqlConnection).Assembly;

        //Console.WriteLine(assembly.FullName);
        //Console.WriteLine(assembly.Location);

        await using var connection = new SqlConnection(connectionString);

        var employees = await connection.QueryAsync<EmployeeDto>(
            "sp_GetAllEmployees",
            commandType: CommandType.StoredProcedure
        );

        return Ok(employees);
    }
}