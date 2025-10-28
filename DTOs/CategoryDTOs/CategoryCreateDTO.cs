using System.ComponentModel.DataAnnotations;

namespace ECommerceWebApplication.DTOs.CategoryDTOs
{
    public class CategoryCreateDTO
    {
        [Required(ErrorMessage = "CategoryName is required")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Category Name must be between 3 and 100 characters.")]
        public string CategoryName { get; set; }

        [StringLength(500, ErrorMessage = "Description cannot 100 characters.")]
        public string Description { get; set; }

    }
}
