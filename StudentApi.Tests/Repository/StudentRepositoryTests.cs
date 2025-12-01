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
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString()) // fresh DB each
                .Options;

            _context = new AppDbContext(options);
        }

        [TearDown]
        public void TearDown()
        {
            _context.Dispose();
        }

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

        [Test]
        public async Task GetAll_ReturnsAllStudents()
        {
            _context.Students.Add(new Student { StudentId = 1, StudentName = "Amit", Class = (byte)10, Section = "A", Marks = (short)90, Year = (short)2024 });
            _context.Students.Add(new Student { StudentId = 2, StudentName = "Neeraj", Class = (byte)11, Section = "B", Marks = (short)85, Year = (short)2025 });
            await _context.SaveChangesAsync();

            var students = _context.Students.ToList();
            Assert.That(students.Count, Is.EqualTo(2));
        }

        [Test]
        public async Task DeleteStudent_RemovesFromDatabase()
        {
            _context.Students.Add(new Student { StudentId = 3, StudentName = "ToDelete", Class = (byte)12, Section = "C", Marks = (short)70, Year = (short)2023 });
            await _context.SaveChangesAsync();

            var student = await _context.Students.FindAsync(3);
            Assert.That(student, Is.Not.Null);
            _context.Students.Remove(student!);
            await _context.SaveChangesAsync();

            var deleted = await _context.Students.FindAsync(3);
            Assert.That(deleted, Is.Null);
        }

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

        [Test]
        public async Task GetById_ReturnsNull_WhenMissing()
        {
            var student = await _context.Students.FindAsync(99);
            Assert.That(student, Is.Null);
        }

        [Test]
        public async Task DeleteStudent_DoesNothing_WhenStudentMissing()
        {
            var student = await _context.Students.FindAsync(99);
            Assert.That(student, Is.Null);

            // Attempting to remove null should not throw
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