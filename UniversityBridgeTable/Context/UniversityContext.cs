using Microsoft.EntityFrameworkCore;
using UniversityBridgeTable.Models;

namespace UniversityBridgeTable.Context
{
    public class UniversityContext : DbContext
    {
        public UniversityContext(DbContextOptions<UniversityContext> options)
            : base(options) { }

        public DbSet<UniversityEntity> UniversityEntities { get; set; }
        public DbSet<UniversityEntityBridge> UniversityEntityBridges { get; set; }
        public DbSet<Professor> Professors { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder
                .Entity<Professor>()
                .HasOne(p => p.ParentUniversityEntity)
                .WithMany(u => u.Professors)
                .HasForeignKey(p => p.ParentUniversityEntityId);

            modelBuilder
                .Entity<UniversityEntityBridge>()
                .HasOne(u => u.Ancestor)
                .WithMany(u => u.AncestorsBridge)
                .HasForeignKey(u => u.AncestorId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder
                .Entity<UniversityEntityBridge>()
                .HasOne(u => u.Descendent)
                .WithMany(u => u.DescendentsBridge)
                .HasForeignKey(u => u.DescendentId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
