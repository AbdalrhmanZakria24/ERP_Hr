using Employee.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Employee.Infrastructure.Persistence
{
    public class EmployeeDBContext : DbContext
    {
        public EmployeeDBContext(DbContextOptions<EmployeeDBContext> options):base(options)
        {  
        }

        public DbSet<Employee.Domain.Entities.Employee> employees { get; set; }
        public DbSet<Department> departments { get; set; }
        public DbSet<Position> positions { get; set; }
        public DbSet<Branch> branches { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(EmployeeDBContext).Assembly);
        }
    }
}
