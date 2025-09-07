
using RecipeHub.Domain.Common;

namespace RecipeHub.Domain.Entities
{
    public class RecipeCategories : BaseEntity
    {
        public int RecipeId { get; set; }
        public int CategoryId { get; set; }
    }
}
