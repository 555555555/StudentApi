using System.ComponentModel.DataAnnotations;

namespace StudentApi.Models
{
    public class Student
    {
        [Key]
        public int StudentId { get; set; }

        [Required]
        public required string StudentName { get; set; }

        [Required]
        public byte Class { get; set; }

        [Required]
        public required string Section { get; set; }

        public short Marks { get; set; }

        public short Year { get; set; }
    }
}
