using Microsoft.EntityFrameworkCore;
using StudentManagementSystemUsingCQRS.Models;

namespace StudentManagementSystemUsingCQRS.Data
{
    public class AppDbcontext : DbContext
    {
        public AppDbcontext(DbContextOptions<AppDbcontext> options) : base(options)
        {
        }

        public DbSet<Student> Students => Set<Student>();

       
    }
}
