
using Microsoft.AspNetCore.Mvc;
using StudentDirectoryAPI.Models;

namespace StudentDirectoryAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        // In-memory student list
        private static List<Student> students = new List<Student>
        {
            new Student
            {
                Id = 1,
                Name = "Vignesh",
                Department = "IT"
            },

            new Student
            {
                Id = 2,
                Name = "Arun",
                Department = "CSE"
            },

            new Student
            {
                Id = 3,
                Name = "Priya",
                Department = "ECE"
            }
        };

        // 1. GET: api/students
        // Get all students

        [HttpGet]
        public IActionResult GetAllStudents()
        {
            return Ok(students);
        }

        // 2. GET: api/students/{id}
        // Get student by ID

        [HttpGet("{id}")]
        public IActionResult GetStudentById(int id)
        {
            var student = students.FirstOrDefault(s => s.Id == id);

            if (student == null)
            {
                return NotFound("Student not found");
            }

            return Ok(student);
        }

        // 3. POST: api/students
        // Add new student

        [HttpPost]
        public IActionResult AddStudent(Student student)
        {
            students.Add(student);

            return CreatedAtAction(
                nameof(GetStudentById),
                new { id = student.Id },
                student
            );
        }

        // 4. DELETE: api/students/{id}
        // Delete student

        [HttpDelete("{id}")]
        public IActionResult DeleteStudent(int id)
        {
            var student = students.FirstOrDefault(s => s.Id == id);

            if (student == null)
            {
                return NotFound("Student not found");
            }

            students.Remove(student);

            return Ok("Student deleted successfully");
        }
    }
}
