using RecipeHub.Domain.Common;

namespace RecipeHub.Domain.Entities
{
    public class Recipe : BaseEntity
    {
        public int RecipeId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int ImageUrl { get; set; }
        public int PrepTime { get; set; }
        //public int CookTime { get; set; }
        public string Servings { get; set; } = string.Empty;
        public string DifficultyLevel { get; set; } = string.Empty;


        // Navigation Properties
        public ICollection<Ingredient> Ingredients { get; set; } = new List<Ingredient>();
        public User? User { get; set; }
        public int UserId { get; set; }

    }
}
