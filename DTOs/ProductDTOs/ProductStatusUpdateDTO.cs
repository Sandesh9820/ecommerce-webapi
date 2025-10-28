using System.ComponentModel.DataAnnotations;

namespace ECommerceWebApplication.DTOs.ProductDTOs
{
    public class ProductStatusUpdateDTO
    {
        [Required(ErrorMessage ="ProductId is required.")]
        public int ProductId {  get; set; }

        [Required(ErrorMessage = "Availability is required.")]
        public bool IsAvailable { get; set; }
    }
}
