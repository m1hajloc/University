using Microsoft.EntityFrameworkCore;
using UniversityMultiTable.Models;

namespace UniversityMultiTable.Context
{
    public class UniversityContext : DbContext
    {
        public UniversityContext(DbContextOptions<UniversityContext> options)
            : base(options) { }

        public DbSet<University> Universities { get; set; }
        public DbSet<Faculty> Faculties { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Laboratory> Laboratories { get; set; }
        public DbSet<Professor> Professors { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder
                .Entity<Faculty>()
                .HasOne(f => f.University)
                .WithMany(u => u.Faculties)
                .HasForeignKey(f => f.UniversityId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder
                .Entity<Department>()
                .HasOne(d => d.Faculty)
                .WithMany(f => f.Departments)
                .HasForeignKey(d => d.FacultyId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder
                .Entity<Laboratory>()
                .HasOne(l => l.Department)
                .WithMany(d => d.Laboratories)
                .HasForeignKey(l => l.DepartmentId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
