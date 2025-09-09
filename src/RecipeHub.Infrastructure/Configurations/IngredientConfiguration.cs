
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RecipeHub.Domain.Entities;

namespace RecipeHub.Infrastructure.Configurations
{
    public class IngredientConfiguration : IEntityTypeConfiguration<Ingredient>
    {
        public void Configure(EntityTypeBuilder<Ingredient> builder)
        {
            builder.HasKey(ing => ing.IngredientId);

            builder.HasOne(ing => ing.Recipe)
                .WithMany(r => r.Ingredients)
                .HasForeignKey(ing => ing.RecipeId)
                .OnDelete(DeleteBehavior.Restrict); // fk

            builder.Property(ing => ing.Name)
                .IsRequired()
                .HasMaxLength(50);

            builder.HasIndex(ing => ing.Name)
                .IsUnique();

            builder.Property(ing => ing.Quantity)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(ing => ing.Unit)
                .IsRequired()
                .HasMaxLength (50);

            builder.Property(ing => ing.SortOrOrder)
                .IsRequired()
                .HasMaxLength(50);







                
        }
    }
}
