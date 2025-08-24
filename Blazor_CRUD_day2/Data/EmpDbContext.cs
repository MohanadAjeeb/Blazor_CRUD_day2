using Blazor_CRUD_day2.Models;
using Microsoft.EntityFrameworkCore;

namespace Blazor_CRUD_day2.Data
{
    public class EmpDbContext:DbContext
    {
        public EmpDbContext(DbContextOptions<EmpDbContext> options) : base(options)
        {
        }
        public DbSet<Employee> Employees { get; set; }
    }
  
}
