
using RecipeHub.Domain.Common;

namespace RecipeHub.Domain.Entities
{
    public class RecipeCategory : BaseEntity
    {
        public int RecipeId { get; set; }
        public int CategoryId { get; set; }


        // Navigation Properties
        public Recipe? Recipe { get; set; } 
        public Category? Category { get; set; }
    }
}
