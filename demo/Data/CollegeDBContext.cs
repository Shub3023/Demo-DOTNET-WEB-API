using demo.Data.Config;
using DemoApp.Data;
using Microsoft.EntityFrameworkCore;

namespace demo.Data

{
    public class CollegeDBContext : DbContext
    {

        public CollegeDBContext(DbContextOptions<CollegeDBContext> options) : base(options) 
        {
            
        }
       public DbSet<Student> Students { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new StudentConfig());
        }


    }
}
