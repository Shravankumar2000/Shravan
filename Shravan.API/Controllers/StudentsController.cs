using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Shravan.API.Controllers
{
    //https://localhost:7105/api/students
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        //GET  : https://localhost:7105/api/students

        [HttpGet]
        public IActionResult GetAllStudents() 
        {
            string[] studentNames = new string[] {"john", "jane", "Mark", "Emily", "david" };
            return Ok(studentNames);
        }
    }
}
