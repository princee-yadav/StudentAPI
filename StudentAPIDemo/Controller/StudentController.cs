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
        public async Task<IActionResult> GetStudentMarks()
        {
            var data = _studentRepository.GetStudentMarksAsync();
            return Ok(data);
        }

        [Authorize(Roles = "Admin,User")]
        [HttpGet("GetStudentMarksByID/{Id}")]
        public async Task<IActionResult> GetStudentMarksByID(int Id)
        {
            var data = _studentRepository.GetStudentMarksByIDAsync(Id);
            return Ok(data);
        }

        [Authorize(Roles = "Admin,User")]
        [HttpPost("AddStudentMarks")]
        public async Task<IActionResult> AddStudentMarks(StudentMarksRequest smr)
        {
            var result = _studentRepository.AddStudentMarksAsync(smr);
            return Ok(result);
        }

        [Authorize(Roles = "Admin,User")]
        [HttpPut("UpdateStudentMarks")]
        public async Task<IActionResult> UpdateStudentMarks(StudentMarksRequest smr)
        {
            var result = _studentRepository.UpdateStudentMarksAsync(smr);
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("DeleteStudentMarks/{Id}")]
        public async Task<IActionResult> DeleteStudentMarks(int Id)
        {
            var result = _studentRepository.DeleteStudentMarksAsync(Id);
            return Ok(result);
        }
    }
}
