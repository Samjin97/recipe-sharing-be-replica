using RecipeHub.Domain.Common;

namespace RecipeHub.Domain.Entities
{
    public class Instruction : BaseEntity
    {
        public int InstructionId { get; set; }
        public int RecipeId { get; set; }
        public string StepText { get; set; } = string.Empty;
        public int StepNumber { get; set; }

        // Navigation Properties
        public Recipe? Recipe { get; set; }


    }
}
