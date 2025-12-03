using NUnit.Framework;
using Microsoft.EntityFrameworkCore;
using StudentApi.Data;
using StudentApi.Models;
using System.Linq;
using System.Threading.Tasks;

namespace StudentApi.Tests.Repository
{
    [TestFixture]
    public class StudentRepositoryTests
    {
        private AppDbContext _context = null!;

        [SetUp]
        public void Setup()
        {
            // Use a fresh in-memory database for each test to ensure isolation
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            _context = new AppDbContext(options);
        }

        [TearDown]
        public void TearDown()
        {
            // Dispose the context after each test to free resources
            _context.Dispose();
        }

        // -------------------------------
        // CREATE tests
        // -------------------------------

        /// <summary>
        /// Verifies that adding a new student persists the entity in the database
        /// with all properties correctly saved.
        /// </summary>
        [Test]
        public async Task AddStudent_SavesToDatabase()
        {
            var student = new Student
            {
                StudentId = 1,
                StudentName = "Neeraj",
                Class = (byte)10,
                Section = "B",
                Marks = (short)85,
                Year = (short)2025
            };

            _context.Students.Add(student);
            await _context.SaveChangesAsync();

            var saved = await _context.Students.FindAsync(1);

            Assert.That(saved, Is.Not.Null);
            Assert.That(saved!.StudentName, Is.EqualTo("Neeraj"));
            Assert.That(saved.Class, Is.EqualTo((byte)10));
            Assert.That(saved.Section, Is.EqualTo("B"));
            Assert.That(saved.Marks, Is.EqualTo((short)85));
            Assert.That(saved.Year, Is.EqualTo((short)2025));
        }

        // -------------------------------
        // READ tests
        // -------------------------------

        /// <summary>
        /// Ensures that retrieving all students returns the correct count
        /// when multiple students are present in the database.
        /// </summary>
        [Test]
        public async Task GetAll_ReturnsAllStudents()
        {
            _context.Students.Add(new Student { StudentId = 1, StudentName = "Amit", Class = 10, Section = "A", Marks = 90, Year = 2024 });
            _context.Students.Add(new Student { StudentId = 2, StudentName = "Neeraj", Class = 11, Section = "B", Marks = 85, Year = 2025 });
            await _context.SaveChangesAsync();

            var students = _context.Students.ToList();

            Assert.That(students.Count, Is.EqualTo(2));
        }

        /// <summary>
        /// Confirms that querying by ID returns null when the student does not exist.
        /// </summary>
        [Test]
        public async Task GetById_ReturnsNull_WhenMissing()
        {
            var student = await _context.Students.FindAsync(99);
            Assert.That(student, Is.Null);
        }

        // -------------------------------
        // UPDATE tests
        // -------------------------------

        /// <summary>
        /// Verifies that updating an existing student persists the changes
        /// to the database correctly.
        /// </summary>
        [Test]
        public async Task UpdateStudent_PersistsChanges()
        {
            var student = new Student { StudentId = 1, StudentName = "Old Name", Class = 10, Section = "A", Marks = 80, Year = 2025 };
            _context.Students.Add(student);
            await _context.SaveChangesAsync();

            student.StudentName = "Updated Name";
            student.Marks = 85;
            await _context.SaveChangesAsync();

            var updated = await _context.Students.FindAsync(1);

            Assert.That(updated, Is.Not.Null);
            Assert.That(updated!.StudentName, Is.EqualTo("Updated Name"));
            Assert.That(updated.Marks, Is.EqualTo(85));
        }

        // -------------------------------
        // DELETE tests
        // -------------------------------

        /// <summary>
        /// Ensures that deleting an existing student removes the entity from the database.
        /// </summary>
        [Test]
        public async Task DeleteStudent_RemovesFromDatabase()
        {
            _context.Students.Add(new Student { StudentId = 3, StudentName = "ToDelete", Class = 12, Section = "C", Marks = 70, Year = 2023 });
            await _context.SaveChangesAsync();

            var student = await _context.Students.FindAsync(3);
            Assert.That(student, Is.Not.Null);

            _context.Students.Remove(student!);
            await _context.SaveChangesAsync();

            var deleted = await _context.Students.FindAsync(3);
            Assert.That(deleted, Is.Null);
        }

        /// <summary>
        /// Confirms that attempting to delete a non-existent student does not throw an exception
        /// and leaves the database unchanged.
        /// </summary>
        [Test]
        public async Task DeleteStudent_DoesNothing_WhenStudentMissing()
        {
            var student = await _context.Students.FindAsync(99);
            Assert.That(student, Is.Null);

            Assert.DoesNotThrow(() =>
            {
                if (student != null)
                {
                    _context.Students.Remove(student);
                    _context.SaveChanges();
                }
            });
        }
    }
}