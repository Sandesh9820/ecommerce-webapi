using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using ECommerceWebApplication.Models;

namespace ECommerceWebApplication.Models
{
    public class Category
    {

        public int Id { get; set; }

        [Required(ErrorMessage ="CategoryName is required.")]
        [StringLength(50,ErrorMessage = "CategorName cannot exceed 50 characters.")]
        public string CategoryName { get; set; }

        [StringLength(100, MinimumLength = 10, ErrorMessage = "Description must be between 3 and 100 characters.")]
        public string Description { get; set; }

        public bool IsActive { get; set; } = true;

        public ICollection<Product> Products { get; set; }
    }
}
