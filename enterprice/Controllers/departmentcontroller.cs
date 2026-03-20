using enterprice.Models;
using Microsoft.AspNetCore.Mvc;

using Microsoft.Data.SqlClient;

using Microsoft.Extensions.Configuration;

using System.Data;

[ApiController]

[Route("api/[controller]")]

public class DepartmentController : ControllerBase

{

    private readonly DbHelper _db;

    private readonly string _connectionString;

    public DepartmentController(DbHelper db, IConfiguration config)

    {

        _db = db;

        _connectionString = config.GetConnectionString("DefaultConnection");

    }

    // GET api/department/list

    [HttpGet("list")]

    public IActionResult GetDepartments()

    {

        try

        {

            var dt = _db.ExecuteSP("getdepartment");

            var departments = new List<department>();

            foreach (DataRow row in dt.Rows)

            {

                departments.Add(new department

                {

                    Id = Convert.ToInt32(row["Id"]),

                    DeptName = row["DeptName"].ToString()

                });

            }

            return Ok(departments);

        }

        catch (Exception ex)

        {

            return BadRequest(ex.Message);

        }

    }

    // POST api/department/add

    [HttpPost("add")]

    public IActionResult AddDepartment(department dept)

    {

        try

        {

            using SqlConnection con = new SqlConnection(_connectionString);

            using SqlCommand cmd = new SqlCommand("adddepartment", con);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@DeptName", dept.DeptName);

            con.Open();

            cmd.ExecuteNonQuery();

            return Ok("Department Added");

        }

        catch (Exception ex)

        {

            return BadRequest(ex.Message);

        }

    }

}


