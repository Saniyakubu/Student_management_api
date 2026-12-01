using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagementApi.Data;
using StudentManagementApi.DTO;
using StudentManagementApi.Model;
using StudentManagementApi.Service;

namespace StudentManagementApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Students(IStudentService studentService) : ControllerBase
    {
        private const string ID = "{studentId}";

        [HttpGet]
      public async Task<ActionResult<List<StudentModel>>> GetAll()
        {
            return Ok(await studentService.GetAllStudentAsync());
        }

        [HttpGet(ID)]
        public async Task<ActionResult<List<StudentModel>>> GetById(string ID)
        {
            var student = await studentService.GetStudentByIdAsync(ID);

            if (student == null) return NotFound();

            return Ok(student);
        }

        [HttpPost]
        public async Task<ActionResult<List<StudentModel>>> Create(StudentCreateDTO studentData)
        {
            var student = await studentService.CreateStudentAsync(studentData);

            if (student == null) return NotFound();

            return CreatedAtAction(nameof(GetById), new { studentId = student.Id }, student);
        }
    }
}
