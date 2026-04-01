using Microsoft.EntityFrameworkCore;

namespace MyBoards.Entities
{
    public class MyBoardsContext : DbContext
    {
        public MyBoardsContext(DbContextOptions<MyBoardsContext> options) : base(options)
        { }

        public DbSet<WorkItem> WorkItems { get; set; }
        public DbSet<Address> Addresses { get; set; }
        public DbSet<Comment> Comments { get; set; }
        public DbSet<Tag> Tags { get; set; }
        public DbSet<User> Users { get; set; }

        override protected void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Do invidually for each entity.
            modelBuilder.Entity<WorkItem>()
                .Property(x => x.State)
                .IsRequired();

            // Or use a lambda expression to do for multiple entities.
            modelBuilder.Entity<WorkItem>(eb =>
            {
                eb.Property(wi => wi.Activity)
                    .HasMaxLength(200);
                eb.Property(wi => wi.InterationPath)
                    .HasColumnName("Interation_Path");
                eb.Property(x => x.Effort)
                    .HasPrecision(5, 2);
                eb.Property(x => x.Area)
                    .HasMaxLength(200);
                eb.Property(wi => wi.EndDate)
                    .HasPrecision(3);
                eb.Property(wi => wi.RemainingWork)
                    .HasPrecision(14, 2);
            });
        }
    }
}
