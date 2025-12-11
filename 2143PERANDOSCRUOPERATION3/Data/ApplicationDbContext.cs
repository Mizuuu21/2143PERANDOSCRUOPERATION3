using _2143PERANDOSCRUOPERATION3.Models;
using Microsoft.EntityFrameworkCore;

namespace _2143PERANDOSCRUOPERATION3.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<_2143PERANDOSSTUDENT> Students { get; set; }
        public DbSet<_2143PERANDOSCOURSE> Courses { get; set; }
        public DbSet<_2143PERANDOSUSER> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<_2143PERANDOSSTUDENT>()
                .HasOne(s => s.Course)
                .WithMany(c => c.Students)
                .HasForeignKey(s => s.COURSEID);
        }
    }
}
