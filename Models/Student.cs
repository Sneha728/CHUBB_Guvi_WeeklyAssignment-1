using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystemUsingCQRS.Models
{
    public class Student
    {
        
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public string Course { get; set; } = default!;
    }
}
