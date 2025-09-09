
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RecipeHub.Domain.Entities;

namespace RecipeHub.Infrastructure.Configurations
{
    public class InstructionConfiguration : IEntityTypeConfiguration<Instruction>
    {
        public void Configure(EntityTypeBuilder<Instruction> builder)
        {
            builder.HasKey(i => i.InstructionId);

            builder.HasOne(i => i.Recipe)
                .WithMany(r => r.Instructions)
                .HasForeignKey(i => i.RecipeId)
                .OnDelete(DeleteBehavior.Restrict); //fk

            builder.Property(i => i.StepText)
                .IsRequired()
                .HasMaxLength(1000);

            builder.Property(i => i.StepNumber)
                .IsRequired();
        }
    }
}
