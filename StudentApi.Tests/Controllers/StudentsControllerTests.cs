using NUnit.Framework;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
using StudentApi.Controllers;
using StudentApi.Data;
using StudentApi.DTOs;
using StudentApi.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace StudentApi.Tests.Controllers
{
    [TestFixture]
    public class StudentsControllerTests
    {
        private AppDbContext _context = null!;
        private StudentsController _controller = null!;

        [SetUp]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString()) // fresh DB each 
                .Options;

            _context = new AppDbContext(options);
            _controller = new StudentsController(_context);
        }

        [TearDown]
        public void TearDown()
        {
            // dispose context after each test
            _context.Dispose();
        }

        [Test]
        public async Task GetAll_ReturnsStudentsProjection()
        {
            _context.Students.Add(new Student { StudentId = 1, StudentName = "Neeraj", Class = (byte)10, Section = "A", Marks = (short)80, Year = (short)2025 });
            _context.Students.Add(new Student { StudentId = 2, StudentName = "Amit", Class = (byte)11, Section = "B", Marks = (short)90, Year = (short)2024 });
            await _context.SaveChangesAsync();

            var result = await _controller.GetAll();
            var okResult = result.Result as OkObjectResult;

            Assert.That(okResult, Is.Not.Null);
            var students = okResult!.Value as IEnumerable<object>;

            Assert.That(students, Is.Not.Null);
            Assert.That(students!.Count(), Is.EqualTo(2));
        }

        [Test]
        public async Task GetById_ReturnsStudent_WhenExists()
        {
            var student = new Student { StudentId = 1, StudentName = "Neeraj", Class = (byte)10, Section = "A", Marks = (short)80, Year = (short)2025 };
            _context.Students.Add(student);
            await _context.SaveChangesAsync();

            var result = await _controller.GetById(1);
            var okResult = result.Result as OkObjectResult;

            Assert.That(okResult, Is.Not.Null);
            var returned = okResult!.Value as Student;
            Assert.That(returned, Is.Not.Null);
            Assert.That(returned!.StudentId, Is.EqualTo(1));
            Assert.That(returned.StudentName, Is.EqualTo("Neeraj"));
        }

        [Test]
        public async Task GetById_ReturnsNotFound_WhenMissing()
        {
            var result = await _controller.GetById(99);
            Assert.That(result.Result, Is.InstanceOf<NotFoundResult>());
        }

        [Test]
        public async Task Create_AddsStudentAndReturnsCreated()
        {
            var student = new Student { StudentId = 1, StudentName = "New Student", Class = (byte)12, Section = "C", Marks = (short)75, Year = (short)2023 };

            var result = await _controller.Create(student);
            var createdResult = result.Result as CreatedAtActionResult;

            Assert.That(createdResult, Is.Not.Null);
            Assert.That(createdResult!.ActionName, Is.EqualTo("GetById"));
            Assert.That(createdResult.Value, Is.Not.Null);

            // verify saved
            var saved = await _context.Students.FindAsync(1);
            Assert.That(saved, Is.Not.Null);
            Assert.That(saved!.Section, Is.EqualTo("C"));
        }

        [Test]
        public async Task Update_ModifiesExistingStudent()
        {
            var student = new Student { StudentId = 1, StudentName = "Old Name", Class = (byte)10, Section = "A", Marks = (short)80, Year = (short)2025 };
            _context.Students.Add(student);
            await _context.SaveChangesAsync();

            var updated = new Student { StudentId = 1, StudentName = "Updated Name", Class = (byte)10, Section = "A", Marks = (short)85, Year = (short)2025 };
            var result = await _controller.Update(1, updated);

            Assert.That(result, Is.InstanceOf<NoContentResult>());

            var saved = await _context.Students.FindAsync(1);
            Assert.That(saved, Is.Not.Null);
            Assert.That(saved!.StudentName, Is.EqualTo("Updated Name"));
            Assert.That(saved.Marks, Is.EqualTo((short)85));
        }

        [Test]
        public async Task Delete_RemovesStudent()
        {
            var student = new Student { StudentId = 1, StudentName = "ToDelete", Class = (byte)10, Section = "A", Marks = (short)70, Year = (short)2023 };
            _context.Students.Add(student);
            await _context.SaveChangesAsync();

            var result = await _controller.Delete(1);
            var okResult = result as OkObjectResult;

            Assert.That(okResult, Is.Not.Null);
            Assert.That(_context.Students.Count(), Is.EqualTo(0));
        }

        [Test]
        public async Task GetAverageMarks_ReturnsCorrectAverage()
        {
            _context.Students.Add(new Student { StudentId = 1, StudentName = "Neeraj", Class = 10, Section = "A", Marks = 80, Year = 2025 });
            _context.Students.Add(new Student { StudentId = 2, StudentName = "Amit", Class = 10, Section = "A", Marks = 90, Year = 2025 });
            await _context.SaveChangesAsync();

            var request = new AverageMarksRequest { Class = 10, Section = "A", Year = 2025 };
            var result = await _controller.GetAverageMarks(request);

            var okResult = result.Result as OkObjectResult;
            Assert.That(okResult, Is.Not.Null);

            var response = okResult!.Value as AverageMarksResponse;
            Assert.That(response, Is.Not.Null);
            Assert.That(response!.AverageMarks, Is.EqualTo(85.0));
            Assert.That(response.StudentCount, Is.EqualTo(2));
        }

        [Test]
        public async Task GetAverageMarks_ReturnsNotFound_WhenNoStudents()
        {
            var request = new AverageMarksRequest { Class = 11, Section = "B", Year = 2024 };
            var result = await _controller.GetAverageMarks(request);

            var notFoundResult = result.Result as NotFoundObjectResult;
            Assert.That(notFoundResult, Is.Not.Null);
            Assert.That(notFoundResult!.Value, Is.Not.Null);
        }

        [Test]
        public async Task GetAverageMarks_ReturnsBadRequest_WhenModelInvalid()
        {
            var request = new AverageMarksRequest { Class = 0, Section = "", Year = 0 }; // invalid
            _controller.ModelState.AddModelError("Class", "Required");

            var result = await _controller.GetAverageMarks(request);

            var badRequestResult = result.Result as BadRequestObjectResult;
            Assert.That(badRequestResult, Is.Not.Null);
        }

        [Test]
        public async Task Create_ReturnsBadRequest_WhenModelInvalid()
        {
            var student = new Student { StudentId = 1, StudentName = "", Class = 0, Section = "", Marks = -1, Year = 0 };
            _controller.ModelState.AddModelError("StudentName", "Required");

            var result = await _controller.Create(student);

            var badRequestResult = result.Result as BadRequestObjectResult;
            Assert.That(badRequestResult, Is.Not.Null);
        }

        [Test]
        public async Task Update_ReturnsBadRequest_WhenIdMismatch()
        {
            var updated = new Student { StudentId = 2, StudentName = "Mismatch", Class = 10, Section = "A", Marks = 85, Year = 2025 };

            var result = await _controller.Update(1, updated);

            var badRequestResult = result as BadRequestObjectResult;
            Assert.That(badRequestResult, Is.Not.Null);
            Assert.That(badRequestResult!.Value, Is.EqualTo("ID mismatch"));
        }

        [Test]
        public async Task Delete_ReturnsNotFound_WhenStudentMissing()
        {
            var result = await _controller.Delete(99);

            Assert.That(result, Is.InstanceOf<NotFoundResult>());
        }

        [Test]
        public async Task Update_ReturnsNotFound_WhenStudentMissing()
        {
            var updated = new Student { StudentId = 1, StudentName = "DoesNotExist", Class = 10, Section = "A", Marks = 85, Year = 2025 };

            var result = await _controller.Update(1, updated);

            Assert.That(result, Is.InstanceOf<NotFoundResult>());
        }
    }
}