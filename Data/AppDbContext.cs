using Microsoft.EntityFrameworkCore;
using PerfectEmployeeCRUDDotnet.Models;

namespace PerfectEmployeeCRUDDotnet.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; }
    }
}
