using EmployeewithSQL.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeewithSQL.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }
        public DbSet<Employees> Employees { get; set; }
    }
}
