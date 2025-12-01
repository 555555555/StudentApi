using System.ComponentModel.DataAnnotations;

namespace StudentApi.DTOs
{
    public class AverageMarksRequest
    {
        [Required]
        public byte Class { get; set; }

        [Required]
        public string Section { get; set; } = string.Empty;

        [Required]
        public short Year { get; set; }
    }
}
