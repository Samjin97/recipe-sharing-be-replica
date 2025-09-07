
using RecipeHub.Domain.Common;

namespace RecipeHub.Domain.Entities
{
    public class Category : BaseEntity
    {
        public int CategoryId { get; set; } //Pk
        public string? Name { get; set; } //Uk
        public string? Description { get; set; }
        public int CreatedByUserId { get; set; } //Fk
    }
}
