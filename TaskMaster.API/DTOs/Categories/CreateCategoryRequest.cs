using System.ComponentModel.DataAnnotations;

namespace TaskMaster.API.DTOs.Categories
{
    public class CreateCategoryRequest
    {
        [Required(AllowEmptyStrings = false)]
        public required string Name { get; set; }
    }
}
