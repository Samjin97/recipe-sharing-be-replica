
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RecipeHub.Domain.Entities;

namespace RecipeHub.Infrastructure.Configurations
{
    public class UserSavedRecipeConfiguration : IEntityTypeConfiguration<UserSavedRecipe>
    {
        public void Configure(EntityTypeBuilder<UserSavedRecipe> builder)
        {
            builder.HasKey(us => new { us.UserId, us.RecipeId });

            builder.HasOne(us => us.SavedUser)
                .WithMany(u => u.SavedRecipes)
                .HasForeignKey(u => u.UserId)
                .OnDelete(DeleteBehavior.Restrict);


            builder.HasOne(us => us.SavedRecipe)
                .WithMany(u => u.SavedRecipes)
                .HasForeignKey(u => u.RecipeId)
                .OnDelete(DeleteBehavior.Restrict);


        }
    }
}
