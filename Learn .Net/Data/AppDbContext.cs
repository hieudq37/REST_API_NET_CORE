using Learn_.Net.Models;
using Microsoft.EntityFrameworkCore;

namespace Learn_.Net.Data
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }
        public DbSet<Models.Task> Tasks { get; set; }

        public DbSet<Category> Categories { get; set; }

        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name="Work" },
                new Category { Id = 2, Name = "Personal" },
                new Category { Id = 3, Name = "Urgent" }
                );
        }

    }
}
