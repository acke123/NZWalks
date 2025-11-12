using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace NZWalks.API.Controllers
{

    //https://localhost:portnumber/api/students
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        //Get: https://localhost:portnumber/api/students
        [HttpGet]
        public IActionResult getAllStudents()
        {
            string[] studentNames = new string[] {"Aleksanda", "Jovana", "Nikola", "Sofija", "Sava", "Matija"};
            return Ok(studentNames);
        }
    }
}
