using dotnet_employee_management.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace dotnet_employee_management.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        { }

        public DbSet<Employee> Employees { get; set; }
    }
}
