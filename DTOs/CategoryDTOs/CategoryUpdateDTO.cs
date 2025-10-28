using System.ComponentModel.DataAnnotations;

namespace ECommerceWebApplication.DTOs.CategoryDTOs
{
    public class CategoryUpdateDTO
    {
        [Required(ErrorMessage ="Category ID is required.")]
        public int Id { get; set; }

        [Required(ErrorMessage = "CategoryName is required")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Category Name must be between 3 and 100 characters.")]
        public string CategoryName { get; set; }

        [StringLength(500, ErrorMessage = "Description cannot 100 characters.")]
        public string Description { get; set; }
    }
}
