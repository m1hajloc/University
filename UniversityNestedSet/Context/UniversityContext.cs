using Microsoft.EntityFrameworkCore;
using UniversityNestedSet.Models;

namespace UniversityNestedSet.Context
{
    public class UniversityContext : DbContext
    {
        public UniversityContext(DbContextOptions<UniversityContext> options)
            : base(options) { }

        public DbSet<UniversityEntity> UniversityEntities { get; set; }
        public DbSet<Professor> Professors { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder
                .Entity<Professor>()
                .HasOne(p => p.ParentUniversityEntity)
                .WithMany(u => u.Professors)
                .HasForeignKey(p => p.ParentUniversityEntityId);
        }
    }
}
