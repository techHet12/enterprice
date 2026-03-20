using enterprice.NewFolder;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

[ApiController]
[Route("api/[controller]")]
public class EmployeeController : ControllerBase
{
    private readonly DbHelper _db;
    private readonly string _connectionString;

    public EmployeeController(DbHelper db, IConfiguration config)
    {
        _db = db;
        _connectionString = config.GetConnectionString("DefaultConnection");

    }

    [HttpGet("list")]
    public IActionResult GetEmployees()
    {
        var dt = _db.ExecuteSP("GETEMPLOYEE");
        var employees = new List<Employee>();

        foreach (DataRow row in dt.Rows)
        {
            employees.Add(new Employee
            {
                Id = Convert.ToInt32(row["Id"]),
                Name = row["Name"].ToString(),
                Department = row["Department"].ToString(),
                Salary = Convert.ToDecimal(row["Salary"])
            });
        }

        return Ok(employees);
    }
    [HttpPost("add")]
    public IActionResult AddEmployee(Employee emp)
    {




        using SqlConnection con = new SqlConnection(_connectionString);
        using SqlCommand cmd = new SqlCommand("AddEmployee", con);
        cmd.CommandType = CommandType.StoredProcedure;
        
        cmd.Parameters.AddWithValue("@Id", emp.Id);
        cmd.Parameters.AddWithValue("@Name", emp.Name);
        cmd.Parameters.AddWithValue("@Department", emp.Department);
        cmd.Parameters.AddWithValue("@Salary", emp.Salary);

        con.Open();
        cmd.ExecuteNonQuery();

        return Ok("Employee Added");
    }

}
