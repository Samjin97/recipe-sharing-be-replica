
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RecipeHub.Domain.Entities;

namespace RecipeHub.Infrastructure.Configurations
{
    public class RecipeConfiguration : IEntityTypeConfiguration<Recipe>
    {
        public void Configure(EntityTypeBuilder<Recipe> builder)
        {
            builder.HasKey(r => r.RecipeId);

            builder.Property(r => r.Title)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(r =>r.Description)
                .HasMaxLength(50);

            builder.Property(r => r.ImageUrl)
                .HasMaxLength(500);

            builder.Property(r => r.PrepTime)
                .IsRequired();


            builder.Property(r => r.CookTime)
                .IsRequired();

            builder.HasIndex(r => r.Title)
                .IsUnique();

            builder.Property(r => r.Servings)
                .IsRequired();

            builder.Property(r => r.DifficultyLevel)
                .IsRequired()
                .HasMaxLength(50);

            builder.HasOne(r => r.User)
                .WithMany(u => u.Recipes)
                .HasForeignKey(r => r.UserId) //fk
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
