using System.ComponentModel.DataAnnotations;

namespace StudentApi.DTOs
{
    public class AverageMarksResponse
    {
        [Required]
        public byte Class { get; set; }

        [Required]
        public string Section { get; set; } = string.Empty;

        [Required]
        public short Year { get; set; }

        public int StudentCount { get; set; }

        public double AverageMarks { get; set; }
    }
}
