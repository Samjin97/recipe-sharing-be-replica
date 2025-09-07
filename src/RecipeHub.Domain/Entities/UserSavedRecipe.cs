using RecipeHub.Domain.Common;

namespace RecipeHub.Domain.Entities
{
    public class UserSavedRecipe : BaseEntity
    {
        public int UserId { get; set; }
        public int RecipeId { get; set; }
        public DateTime SaveAt { get; set; } = DateTime.UtcNow;


        // Navigation Properties
        public User? SavedUser { get; set; }
        public Recipe? SavedRecipe { get; set; }
    }
}
