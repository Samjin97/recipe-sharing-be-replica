
using RecipeHub.Domain.Common;

namespace RecipeHub.Domain.Entities
{
    public class Category : BaseEntity
    {
        public int CategoryId { get; set; } //Pk
        public string Name { get; set; } = string.Empty; //Uk
        public string? Description { get; set; }
        public int CreatedByUserId { get; set; } //Fk


        // Navigation Properties
        public User? CreatedByUser { get; set; }
        public ICollection<RecipeCategory> RecipeCategories { get; set; } = new List<RecipeCategory>();
    }
}
