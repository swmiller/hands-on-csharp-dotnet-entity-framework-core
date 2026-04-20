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
        public DbSet<WorkItemTag> WorkItemTags { get; set; }
        public DbSet<WorkItemState> WorkItemStates { get; set; }
        public DbSet<Epic> Epics { get; set; }
        public DbSet<Issue> Issues { get; set; }
        public DbSet<Task> Tasks { get; set; }

        override protected void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<WorkItem>(eb =>
            {
                eb.Property(wi => wi.IterationPath)
                    .HasColumnName("Iteration_Path");
                eb.Property(x => x.Area)
                    .HasMaxLength(200);
                eb.Property(wi => wi.Priority)
                    .HasDefaultValue(1);
                eb.Property(wi => wi.StateId)
                    .IsRequired();
            });

            modelBuilder.Entity<Epic>(eb => 
            {
                eb.Property(e => e.EndDate)
                    .HasPrecision(3);
            });

            modelBuilder.Entity<Issue>(eb =>
            {
                eb.Property(i => i.Effort)
                    .HasPrecision(5,2);
            });

            modelBuilder.Entity<Comment>(eb =>
            {
                eb.Property(c => c.CreatedDate)
                    .HasDefaultValueSql("getutcdate()");    // SQL server side default value.

                eb.Property(c => c.UpdatedDate)
                    .ValueGeneratedOnUpdate();    // Entity Framework value generated on update.
            });

            modelBuilder.Entity<WorkItemState>(eb => 
            {
                eb.Property(s => s.Value)
                    .HasMaxLength(60)
                    .IsRequired();
            });

            modelBuilder.Entity<Task>(eb => 
            {
                eb.Property(wi => wi.Activity)
                    .HasMaxLength(200);
                eb.Property(wi => wi.RemainingWork)
                    .HasPrecision(14, 2);
            });

            // Relationships
            modelBuilder.Entity<User>()
                .HasOne(u => u.Address)
                .WithOne(a => a.User)
                .HasForeignKey<Address>(a => a.UserId);

            modelBuilder.Entity<WorkItem>()
                .HasMany(wi => wi.Comments)
                .WithOne(c => c.WorkItem)
                .HasForeignKey(c => c.WorkItemId);

            modelBuilder.Entity<WorkItemState>()
                .HasMany(s => s.WorkItems)
                .WithOne(wi => wi.State)
                .HasForeignKey(wi => wi.StateId);

            modelBuilder.Entity<User>()
                .HasMany(u =>u.WorkItems)
                .WithOne(wi => wi.Author)
                .HasForeignKey(wi => wi.AuthorId);

            modelBuilder.Entity<WorkItemTag>(eb =>
            { 
                eb.HasKey(wit => new { wit.WorkItemId, wit.TagId });

                eb.HasOne(wit => wit.WorkItem)
                    .WithMany(wi => wi.WorkItemTags)
                    .HasForeignKey(wit => wit.WorkItemId);

                eb.HasOne(wit => wit.Tag)
                    .WithMany(t => t.WorkItemTags)
                    .HasForeignKey(wit => wit.TagId);
            });


        }
    }
}
