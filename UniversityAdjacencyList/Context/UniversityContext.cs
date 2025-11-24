using Microsoft.EntityFrameworkCore;
using UniversityAdjacencyList.Models;

namespace UniversityMultiTable.Context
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

            modelBuilder
                .Entity<UniversityEntity>()
                .HasOne(u => u.ParentEntity)
                .WithMany(u => u.Children)
                .HasForeignKey(u => u.ParentEntityId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
