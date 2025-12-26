using Microsoft.EntityFrameworkCore;

namespace RestApplication1.EFModel
{
    public class TreeDbContext : DbContext
    {
        public TreeDbContext(DbContextOptions<TreeDbContext> options) : base(options) { }

        public DbSet<Node> Nodes { get; set; }
        public DbSet<JournalEntry> JournalEntry { get; set; }
        public DbSet<Partner> Partners { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 1. Define the Hierarchical Relationship
            modelBuilder.Entity<Node>()
                .HasOne(n => n.Parent)
                .WithMany(n => n.Children)
                .HasForeignKey(n => n.ParentId)
                .OnDelete(DeleteBehavior.Restrict); // Prevent accidental cascade deletes at DB level

            // 2. Enforce the "Unique Name among Siblings" within the same Tree
            // This covers both:
            // - Only one root (ParentId = null) with a specific name per TreeId
            // - Unique child names under the same parent
            modelBuilder.Entity<Node>()
                .HasIndex(n => new { n.TreeName, n.ParentId, n.Name })
                .IsUnique();

            /*
            modelBuilder.Entity<JournalEntry>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.EventId).IsRequired();
            });
            */

        }
    }
}
