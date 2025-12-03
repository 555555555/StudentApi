using NUnit.Framework;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using StudentApi.Controllers;
using StudentApi.Data;
using StudentApi.DTOs;
using StudentApi.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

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
            // Use a fresh in-memory database for each test to ensure isolation
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            _context = new AppDbContext(options);
            _controller = new StudentsController(_context);
        }

        [TearDown]
        public void TearDown()
        {
            // Dispose context after each test to free resources
            _context.Dispose();
        }

        // -------------------------------
        // GET ALL
        // -------------------------------

        /// <summary>
        /// Ensures that GetAll returns all students as a projection when records exist.
        /// </summary>
        [Test]
        public async Task GetAll_ReturnsStudentsProjection()
        {
            _context.Students.Add(new Student { StudentId = 1, StudentName = "Neeraj", Class = 10, Section = "A", Marks = 80, Year = 2025 });
            _context.Students.Add(new Student { StudentId = 2, StudentName = "Amit", Class = 11, Section = "B", Marks = 90, Year = 2024 });
            await _context.SaveChangesAsync();

            var result = await _controller.GetAll();
            var okResult = result.Result as OkObjectResult;

            Assert.That(okResult, Is.Not.Null);
            var students = okResult!.Value as IEnumerable<object>;
            Assert.That(students, Is.Not.Null);
            Assert.That(students!.Count(), Is.EqualTo(2));
        }

        /// <summary>
        /// Ensures that GetAll returns an empty list when no students exist.
        /// </summary>
        [Test]
        public async Task GetAll_ReturnsEmptyList_WhenNoStudents()
        {
            var result = await _controller.GetAll();
            var okResult = result.Result as OkObjectResult;

            Assert.That(okResult, Is.Not.Null);
            var students = okResult!.Value as IEnumerable<object>;
            Assert.That(students, Is.Not.Null);
            Assert.That(students!.Any(), Is.False);
        }

        // -------------------------------
        // GET BY ID
        // -------------------------------

        /// <summary>
        /// Verifies that GetById returns the correct student when the student exists.
        /// </summary>
        [Test]
        public async Task GetById_ReturnsStudent_WhenExists()
        {
            var student = new Student { StudentId = 1, StudentName = "Neeraj", Class = 10, Section = "A", Marks = 80, Year = 2025 };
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

        /// <summary>
        /// Confirms that GetById returns NotFound when the student does not exist.
        /// </summary>
        [Test]
        public async Task GetById_ReturnsNotFound_WhenMissing()
        {
            var result = await _controller.GetById(99);
            Assert.That(result.Result, Is.InstanceOf<NotFoundResult>());
        }

        // -------------------------------
        // CREATE
        // -------------------------------

        /// <summary>
        /// Verifies that creating a valid student returns CreatedAtActionResult
        /// and persists the student in the database.
        /// </summary>
        [Test]
        public async Task Create_AddsStudentAndReturnsCreated()
        {
            var student = new Student { StudentId = 1, StudentName = "New Student", Class = 12, Section = "C", Marks = 75, Year = 2023 };

            var result = await _controller.Create(student);
            var createdResult = result.Result as CreatedAtActionResult;

            Assert.That(createdResult, Is.Not.Null);
            Assert.That(createdResult!.ActionName, Is.EqualTo("GetById"));
            Assert.That(createdResult.Value, Is.Not.Null);

            var saved = await _context.Students.FindAsync(1);
            Assert.That(saved, Is.Not.Null);
            Assert.That(saved!.Section, Is.EqualTo("C"));
        }

        /// <summary>
        /// Ensures that creating a student with invalid model state returns BadRequest.
        /// </summary>
        [Test]
        public async Task Create_ReturnsBadRequest_WhenModelInvalid()
        {
            var student = new Student { StudentId = 1, StudentName = "", Class = 0, Section = "", Marks = -1, Year = 0 };
            _controller.ModelState.AddModelError("StudentName", "Required");

            var result = await _controller.Create(student);
            var badRequestResult = result.Result as BadRequestObjectResult;

            Assert.That(badRequestResult, Is.Not.Null);
        }

        // -------------------------------
        // UPDATE
        // -------------------------------

        /// <summary>
        /// Verifies that updating an existing student modifies the record and returns NoContent.
        /// </summary>
        [Test]
        public async Task Update_ModifiesExistingStudent()
        {
            var student = new Student { StudentId = 1, StudentName = "Old Name", Class = 10, Section = "A", Marks = 80, Year = 2025 };
            _context.Students.Add(student);
            await _context.SaveChangesAsync();

            var updated = new Student { StudentId = 1, StudentName = "Updated Name", Class = 10, Section = "A", Marks = 85, Year = 2025 };
            var result = await _controller.Update(1, updated);

            Assert.That(result, Is.InstanceOf<NoContentResult>());

            var saved = await _context.Students.FindAsync(1);
            Assert.That(saved, Is.Not.Null);
            Assert.That(saved!.StudentName, Is.EqualTo("Updated Name"));
            Assert.That(saved.Marks, Is.EqualTo(85));
        }

        /// <summary>
        /// Ensures that updating with mismatched IDs returns BadRequest with "ID mismatch".
        /// </summary>
        [Test]
        public async Task Update_ReturnsBadRequest_WhenIdMismatch()
        {
            var updated = new Student { StudentId = 2, StudentName = "Mismatch", Class = 10, Section = "A", Marks = 85, Year = 2025 };

            var result = await _controller.Update(1, updated);
            var badRequestResult = result as BadRequestObjectResult;

            Assert.That(badRequestResult, Is.Not.Null);
            Assert.That(badRequestResult!.Value, Is.EqualTo("ID mismatch"));
        }

        /// <summary>
        /// Confirms that updating a non-existent student returns NotFound.
        /// </summary>
        [Test]
        public async Task Update_ReturnsNotFound_WhenStudentMissing()
        {
            var updated = new Student { StudentId = 1, StudentName = "DoesNotExist", Class = 10, Section = "A", Marks = 85, Year = 2025 };

            var result = await _controller.Update(1, updated);
            Assert.That(result, Is.InstanceOf<NotFoundResult>());
        }

        /// <summary>
        /// Ensures that updating with invalid model state returns BadRequest.
        /// </summary>
        [Test]
        public async Task Update_ReturnsBadRequest_WhenModelInvalid()
        {
            var updated = new Student { StudentId = 1, StudentName = "", Class = 0, Section = "", Marks = -1, Year = 0 };
            _controller.ModelState.AddModelError("StudentName", "Required");

            var result = await _controller.Update(1, updated);
            Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
        }

        // -------------------------------
        // DELETE
        // -------------------------------

        /// <summary>
        /// Verifies that deleting an existing student removes the record and returns Ok.
        /// </summary>
        [Test]
        public async Task Delete_RemovesStudent()
        {
            var student = new Student { StudentId = 1, StudentName = "ToDelete", Class = 10, Section = "A", Marks = 70, Year = 2023 };
            _context.Students.Add(student);
            await _context.SaveChangesAsync();

            var result = await _controller.Delete(1);
            var okResult = result as OkObjectResult;

            Assert.That(okResult, Is.Not.Null);
            Assert.That(_context.Students.Count(), Is.EqualTo(0));
        }

        /// <summary>
        /// Ensures that deleting a non-existent student returns NotFound.
        /// </summary>
        [Test]
        public async Task Delete_ReturnsNotFound_WhenStudentMissing()
        {
            var result = await _controller.Delete(99);
            Assert.That(result, Is.InstanceOf<NotFoundResult>());
        }

        // -------------------------------
        // AVERAGE MARKS
        // -------------------------------

        /// <summary>
        /// Verifies that GetAverageMarks returns the correct average and student count when records exist.
        /// </summary>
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

        /// <summary>
        /// Ensures that GetAverageMarks returns NotFound when no matching students exist.
        /// </summary>
        [Test]
        public async Task GetAverageMarks_ReturnsNotFound_WhenNoStudents()
        {
            var request = new AverageMarksRequest { Class = 11, Section = "B", Year = 2024 };
            var result = await _controller.GetAverageMarks(request);

            var notFoundResult = result.Result as NotFoundObjectResult;
            Assert.That(notFoundResult, Is.Not.Null);
            Assert.That(notFoundResult!.Value, Is.Not.Null);
        }

        /// <summary>
        /// Ensures that invalid request model for GetAverageMarks returns BadRequest.
        /// </summary>
        [Test]
        public async Task GetAverageMarks_ReturnsBadRequest_WhenModelInvalid()
        {
            var request = new AverageMarksRequest { Class = 0, Section = "", Year = 0 }; // invalid
            _controller.ModelState.AddModelError("Class", "Required");

            var result = await _controller.GetAverageMarks(request);

            var badRequestResult = result.Result as BadRequestObjectResult;
            Assert.That(badRequestResult, Is.Not.Null);
        }

        // -------------------------------
        // AVERAGE MARKS - Additional Tests
        // -------------------------------

        /// <summary>
        /// Ensures average calculation works correctly when all marks are zero.
        /// This validates boundary condition handling.
        /// </summary>
        [Test]
        public async Task GetAverageMarks_ReturnsZero_WhenAllMarksZero()
        {
            _context.Students.Add(new Student { StudentId = 1, StudentName = "Zero1", Class = 10, Section = "A", Marks = 0, Year = 2025 });
            _context.Students.Add(new Student { StudentId = 2, StudentName = "Zero2", Class = 10, Section = "A", Marks = 0, Year = 2025 });
            await _context.SaveChangesAsync();

            var request = new AverageMarksRequest { Class = 10, Section = "A", Year = 2025 };
            var result = await _controller.GetAverageMarks(request);

            var okResult = result.Result as OkObjectResult;
            Assert.That(okResult, Is.Not.Null);

            var response = okResult!.Value as AverageMarksResponse;
            Assert.That(response, Is.Not.Null);
            Assert.That(response!.AverageMarks, Is.EqualTo(0.0));
            Assert.That(response.StudentCount, Is.EqualTo(2));
        }

        /// <summary>
        /// Ensures average calculation works correctly when all marks are 100.
        /// This validates upper boundary condition handling.
        /// </summary>
        [Test]
        public async Task GetAverageMarks_ReturnsMax_WhenAllMarks100()
        {
            _context.Students.Add(new Student { StudentId = 1, StudentName = "Max1", Class = 10, Section = "A", Marks = 100, Year = 2025 });
            _context.Students.Add(new Student { StudentId = 2, StudentName = "Max2", Class = 10, Section = "A", Marks = 100, Year = 2025 });
            await _context.SaveChangesAsync();

            var request = new AverageMarksRequest { Class = 10, Section = "A", Year = 2025 };
            var result = await _controller.GetAverageMarks(request);

            var okResult = result.Result as OkObjectResult;
            Assert.That(okResult, Is.Not.Null);

            var response = okResult!.Value as AverageMarksResponse;
            Assert.That(response, Is.Not.Null);
            Assert.That(response!.AverageMarks, Is.EqualTo(100.0));
            Assert.That(response.StudentCount, Is.EqualTo(2));
        }

        /// <summary>
        /// Ensures average equals the single student's marks when only one student exists.
        /// This validates edge case handling.
        /// </summary>
        [Test]
        public async Task GetAverageMarks_ReturnsSingleStudentMarks_WhenOnlyOneStudent()
        {
            _context.Students.Add(new Student { StudentId = 1, StudentName = "Solo", Class = 10, Section = "A", Marks = 75, Year = 2025 });
            await _context.SaveChangesAsync();

            var request = new AverageMarksRequest { Class = 10, Section = "A", Year = 2025 };
            var result = await _controller.GetAverageMarks(request);

            var okResult = result.Result as OkObjectResult;
            Assert.That(okResult, Is.Not.Null);

            var response = okResult!.Value as AverageMarksResponse;
            Assert.That(response, Is.Not.Null);
            Assert.That(response!.AverageMarks, Is.EqualTo(75.0));
            Assert.That(response.StudentCount, Is.EqualTo(1));
        }

        /// <summary>
        /// Ensures filtering by class/section/year is applied correctly.
        /// Students outside the filter should not affect the average.
        /// </summary>
        [Test]
        public async Task GetAverageMarks_IgnoresDifferentSectionOrYear()
        {
            _context.Students.Add(new Student { StudentId = 1, StudentName = "Valid", Class = 10, Section = "A", Marks = 80, Year = 2025 });
            _context.Students.Add(new Student { StudentId = 2, StudentName = "WrongSection", Class = 10, Section = "B", Marks = 100, Year = 2025 });
            _context.Students.Add(new Student { StudentId = 3, StudentName = "WrongYear", Class = 10, Section = "A", Marks = 100, Year = 2024 });
            await _context.SaveChangesAsync();

            var request = new AverageMarksRequest { Class = 10, Section = "A", Year = 2025 };
            var result = await _controller.GetAverageMarks(request);

            var okResult = result.Result as OkObjectResult;
            Assert.That(okResult, Is.Not.Null);

            var response = okResult!.Value as AverageMarksResponse;
            Assert.That(response, Is.Not.Null);
            Assert.That(response!.AverageMarks, Is.EqualTo(80.0)); // Only "Valid" student counts
            Assert.That(response.StudentCount, Is.EqualTo(1));
        }

        /// <summary>
        /// Ensures invalid request with null section returns BadRequest.
        /// This validates input validation logic.
        /// </summary>
        [Test]
        public async Task GetAverageMarks_ReturnsBadRequest_WhenSectionNull()
        {
            var request = new AverageMarksRequest { Class = 10, Section = null!, Year = 2025 };
            _controller.ModelState.AddModelError("Section", "Required");

            var result = await _controller.GetAverageMarks(request);
            var badRequestResult = result.Result as BadRequestObjectResult;

            Assert.That(badRequestResult, Is.Not.Null);
        }

        /// <summary>
        /// Ensures invalid request with negative year returns BadRequest.
        /// This validates input validation logic.
        /// </summary>
        [Test]
        public async Task GetAverageMarks_ReturnsBadRequest_WhenYearNegative()
        {
            var request = new AverageMarksRequest { Class = 10, Section = "A", Year = -2025 };
            _controller.ModelState.AddModelError("Year", "Must be positive");

            var result = await _controller.GetAverageMarks(request);
            var badRequestResult = result.Result as BadRequestObjectResult;

            Assert.That(badRequestResult, Is.Not.Null);
        }

        /// <summary>
        /// Ensures invalid request with out-of-range class returns BadRequest.
        /// This validates input validation logic.
        /// </summary>
        [Test]
        public async Task GetAverageMarks_ReturnsBadRequest_WhenClassOutOfRange()
        {
            var request = new AverageMarksRequest { Class = 0, Section = "A", Year = 2025 };
            _controller.ModelState.AddModelError("Class", "Must be between 1 and 12");

            var result = await _controller.GetAverageMarks(request);
            var badRequestResult = result.Result as BadRequestObjectResult;

            Assert.That(badRequestResult, Is.Not.Null);
        }

        /// <summary>
        /// Ensures repeated calls with same input return identical results.
        /// This validates idempotency of the aggregate endpoint.
        /// </summary>
        [Test]
        public async Task GetAverageMarks_ReturnsSameResult_OnRepeatedCalls()
        {
            _context.Students.Add(new Student { StudentId = 1, StudentName = "Neeraj", Class = 10, Section = "A", Marks = 80, Year = 2025 });
            _context.Students.Add(new Student { StudentId = 2, StudentName = "Amit", Class = 10, Section = "A", Marks = 90, Year = 2025 });
            await _context.SaveChangesAsync();

            var request = new AverageMarksRequest { Class = 10, Section = "A", Year = 2025 };

            var result1 = await _controller.GetAverageMarks(request);
            var result2 = await _controller.GetAverageMarks(request);

            var response1 = (result1.Result as OkObjectResult)!.Value as AverageMarksResponse;
            var response2 = (result2.Result as OkObjectResult)!.Value as AverageMarksResponse;

            Assert.That(response1!.AverageMarks, Is.EqualTo(response2!.AverageMarks));
            Assert.That(response1.StudentCount, Is.EqualTo(response2.StudentCount));
        }

        /// <summary>
        /// Ensures aggregate queries do not modify the database.
        /// This validates read-only behavior.
        /// </summary>
        [Test]
        public async Task GetAverageMarks_DoesNotModifyDatabase()
        {
            _context.Students.Add(new Student { StudentId = 1, StudentName = "Neeraj", Class = 10, Section = "A", Marks = 80, Year = 2025 });
            await _context.SaveChangesAsync();

            var request = new AverageMarksRequest { Class = 10, Section = "A", Year = 2025 };
            await _controller.GetAverageMarks(request);

            // Assert DB still contains the same student
            var student = await _context.Students.FindAsync(1);
            Assert.That(student, Is.Not.Null);
            Assert.That(student!.StudentName, Is.EqualTo("Neeraj"));
        }
    }
}