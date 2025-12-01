using Microsoft.AspNetCore.Mvc;
using StudentApi.Data;
using StudentApi.Models;
using Microsoft.EntityFrameworkCore;
using StudentApi.DTOs;

namespace StudentApi.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class StudentsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public StudentsController(AppDbContext context)
        {
            _context = context;
        }

        // Return the full Student payload (matches Student model)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Student>>> GetAll()
        {
            var students = await _context.Students
                .AsNoTracking()
                .ToListAsync();
            return Ok(students);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Student>> GetById(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null) return NotFound();
            return Ok(student);
        }

        [HttpPost]
        public async Task<ActionResult<Student>> Create(Student student)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            _context.Students.Add(student);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = student.StudentId }, student);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Student updated)
        {
            if (id != updated.StudentId) return BadRequest("ID mismatch");
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var existing = await _context.Students.FindAsync(id);
            if (existing == null) return NotFound();

            // Copy all updatable properties from incoming model
            existing.StudentName = updated.StudentName;
            existing.Class = updated.Class;
            existing.Section = updated.Section;
            existing.Marks = updated.Marks;
            existing.Year = updated.Year;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null) return NotFound();

            _context.Students.Remove(student);
            await _context.SaveChangesAsync();
            return Ok(new { message = $"Student with ID {id} deleted successfully." });
        }

        [HttpPost("average-marks")]
        public async Task<ActionResult<AverageMarksResponse>> GetAverageMarks([FromBody] AverageMarksRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var query = _context.Students
                .Where(s => s.Class == request.Class
                         && s.Section == request.Section
                         && s.Year == request.Year);

            var studentCount = await query.CountAsync();

            if (studentCount == 0)
                return NotFound(new { message = "No students found for the given criteria." });

            var averageMarks = await query.AverageAsync(s => s.Marks);

            var response = new AverageMarksResponse
            {
                Class = request.Class,
                Section = request.Section,
                Year = request.Year,
                StudentCount = studentCount,
                AverageMarks = averageMarks
            };

            return Ok(response);
        }
    }
}
