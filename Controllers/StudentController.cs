using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchoolApi.Data;
using Microsoft.EntityFrameworkCore;
using SchoolApi.Models;
using Microsoft.AspNetCore.Authorization;


namespace SchoolApi.Controllers
{
    [Authorize]
    [ApiController]
    [Route("Students")]
    public class StudentController : ControllerBase
    {
        private readonly AppDbContext _context;
        public StudentController(AppDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Student>>> GetAllStudents()
        {
            var Students = await _context.Students.ToListAsync();
            return Ok(Students);//200
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<Student>> GetStudentById(int id)
        {
            var Student = await _context.Students.FindAsync(id);
            if(Student == null)
            {
                return NotFound("Elev sa pa la");//400
            }
            return Ok(Student);//200
        }
        [HttpPost]
        public async Task<ActionResult> CreateStudent(StudentDto studentDto)
        {
            var student = new Student
            {
                FirstName = studentDto.FirstName,
                LastName = studentDto.LastName,
                DateOfBirth = studentDto.DateOfBirth
            };
            _context.Students.Add(student);
            await _context.SaveChangesAsync();
            return Created($"/Students/{student.Id}, {student.FirstName}, {student.LastName}, {student.DateOfBirth}", student);//201
        }
        [HttpPut("{id}")]
        public async Task<ActionResult> DeleteStudent(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if(student == null)
            {
                return NotFound("Elev sa pa la");//400
            }
            _context.Students.Remove(student);
            await _context.SaveChangesAsync();
            return NoContent();//204
        }

    }
}