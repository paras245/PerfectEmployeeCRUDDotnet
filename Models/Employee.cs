using System.ComponentModel.DataAnnotations;

namespace PerfectEmployeeCRUDDotnet.Models
{
    public class Employee
    {
        [Key]
        public int Id { get; set; }
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required string Email { get; set; }
        public string? Department { get; set; }
        public string? Position { get; set; }
        public decimal Salary { get; set; }
        public DateTime HireDate { get; set; } = DateTime.UtcNow;
    }
}
