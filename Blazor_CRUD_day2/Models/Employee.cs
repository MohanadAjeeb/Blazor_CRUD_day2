using System.ComponentModel.DataAnnotations;

namespace Blazor_CRUD_day2.Models
{
    public class Employee
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [MaxLength(250)]
        public string Name { get; set; }= string.Empty;
        public string Position { get; set; } = string.Empty;
        public string Office { get; set; } = string.Empty;
        public int Salary { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
