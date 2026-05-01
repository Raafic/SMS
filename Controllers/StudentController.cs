using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SMS.Data;
using SMS.Models;

namespace SMS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController : ControllerBase
    {
        private readonly AppDbContext _context;

        public StudentController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/student
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Students>>> GetStudents()
        {
            var students = await _context.Students.ToListAsync();
            return Ok(students);
        }

        // GET: api/student/1
        [HttpGet("{id}")]
        public async Task<ActionResult<Students>> GetStudentById(int id)
        {
            var student = await _context.Students.FindAsync(id);

            if (student == null)
            {
                return NotFound("Student lama helin");
            }

            return Ok(student);
        }

        // POST: api/student
        [HttpPost]
        public async Task<ActionResult<Students>> PostStudent([FromBody] Students student)
        {
            if (student == null)
            {
                return BadRequest("Data student waa madhan tahay");
            }

            _context.Students.Add(student);
            await _context.SaveChangesAsync();

            return Ok(student);
        }

        // PUT: api/student/1
        [HttpPut("{id}")]
        public async Task<IActionResult> PutStudent(int id, [FromBody] Students studentUpdate)
        {
            if (studentUpdate == null)
            {
                return BadRequest("Data update-ka waa madhan tahay");
            }

            var student = await _context.Students.FindAsync(id);

            if (student == null)
            {
                return NotFound("Student lama helin");
            }

            student.Name = studentUpdate.Name;
            student.Address = studentUpdate.Address;
            student.Number = studentUpdate.Number;
            student.Grade = studentUpdate.Grade;
            student.Gender = studentUpdate.Gender;

            await _context.SaveChangesAsync();

            return Ok(student);
        }

        // DELETE: api/student/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            var student = await _context.Students.FindAsync(id);

            if (student == null)
            {
                return NotFound("Student lama helin");
            }

            _context.Students.Remove(student);
            await _context.SaveChangesAsync();

            return Ok($"Student leh Id = {id} waa la delete-gareeyay");
        }
    }
}