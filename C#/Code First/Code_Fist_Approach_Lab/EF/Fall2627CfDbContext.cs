using Microsoft.EntityFrameworkCore;

namespace Code_First_Approach_Lab.EF
{
    public class Fall2627CfDbContext:DbContext
    {
        public Fall2627CfDbContext(DbContextOptions<Fall2627CfDbContext> options):base(options) 
        { 
        }

        public virtual DbSet<Department> Departments { get; set; }
        public virtual DbSet<Student> Students { get; set; }
    }
}
