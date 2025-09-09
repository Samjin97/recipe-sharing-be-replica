using RecipeHub.Domain.Common;


namespace RecipeHub.Domain.Entities
{
    public class User : BaseEntity
    {
        public int UserId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public byte[] PasswordHash { get; set; } = Array.Empty<byte>();
        public string? Bio { get; set; }
        public string? ProfileImageUrl { get; set; }

        // Navigation Properties
        public ICollection<Recipe> Recipes { get; set; } = new List<Recipe>();
        public ICollection<UserSavedRecipe> SavedRecipes { get; set; } = new List<UserSavedRecipe>();
        public ICollection<Category> Categories { get; set; } = new List<Category>();
    }
}
