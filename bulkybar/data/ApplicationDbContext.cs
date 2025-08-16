using Microsoft.EntityFrameworkCore;
using bulkybar.Models; // Make sure this matches where your Category model is



namespace bulkybar.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; }

        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{
        //    modelBuilder.Entity<Category>().HasData(
        //        new Category { id = 3, Name = "Action", DisplayOrder = 3 },
        //        new Category { id = 4, Name = "Scifi", DisplayOrder = 4},
        //        new Category { id = 5, Name = "History", DisplayOrder = 5 }
        //    );
        //}
    }
}

