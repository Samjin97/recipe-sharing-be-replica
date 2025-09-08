
using Microsoft.EntityFrameworkCore;
using RecipeHub.Domain.Entities;

namespace RecipeHub.Infrastructure.Data
{
    public class RecipeHubDBContext : DbContext
    {
        public RecipeHubDBContext(DbContextOptions<RecipeHubDBContext> options): base
        (options) { }
       
        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Ingredient> Ingredients { get; set; }
        public DbSet<Instruction> Instructions { get; set; }
        public DbSet<Recipe> Recipes { get; set; }
        public DbSet<RecipeCategory> RecipeCategories { get; set; }
        public DbSet<UserSavedRecipe> UserSavedRecipes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(RecipeHubDBContext).Assembly);
            base.OnModelCreating(modelBuilder);
        }

    }
}
