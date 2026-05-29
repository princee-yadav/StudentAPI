using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using StudentAPIDemo.Interface;
using StudentAPIDemo.Models;
using System.Data;

namespace StudentAPIDemo.Controller
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        //Implemented Dependency Injection
        private readonly IStudentRepository _studentRepository;

        public StudentController(IStudentRepository studentRepository)
        {
            _studentRepository = studentRepository;
        }

        [Authorize(Roles = "Admin,User")]
        [HttpGet("GetStudentMarks")]
        public IActionResult GetStudentMarks()
        {
            var data = _studentRepository.GetStudentMarks();
            return Ok(data);
        }

        [Authorize(Roles = "Admin,User")]
        [HttpGet("GetStudentMarksByID/{Id}")]
        public IActionResult GetStudentMarksByID(int Id)
        {
            var data = _studentRepository.GetStudentMarksByID(Id);
            return Ok(data);
        }

        [Authorize(Roles = "Admin,User")]
        [HttpPost("AddStudentMarks")]
        public IActionResult AddStudentMarks(StudentMarksRequest smr)
        {
            var result = _studentRepository.AddStudentMarks(smr);
            return Ok(result);
        }

        [Authorize(Roles = "Admin,User")]
        [HttpPut("UpdateStudentMarks")]
        public IActionResult UpdateStudentMarks(StudentMarksRequest smr)
        {
            var result = _studentRepository.UpdateStudentMarks(smr);
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("DeleteStudentMarks/{Id}")]
        public IActionResult DeleteStudentMarks(int Id)
        {
            var result = _studentRepository.DeleteStudentMarks(Id);
            return Ok(result);
        }
    }
}
