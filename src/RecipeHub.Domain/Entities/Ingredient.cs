using RecipeHub.Domain.Common;

namespace RecipeHub.Domain.Entities
{
    public class Ingredient : BaseEntity
    {
        public int IngredientId { get; set; }
        public int RecipeId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Quantity { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
        public string SortOrOrder { get; set; } = string.Empty;


        // Navigation Properties
        public ICollection<Recipe> Recipes { get; set; } = new List<Recipe>();
        public User? User { get; set; }
        public int UserId { get; set; }
    }
}
