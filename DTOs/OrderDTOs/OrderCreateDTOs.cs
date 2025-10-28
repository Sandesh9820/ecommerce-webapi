using System.ComponentModel.DataAnnotations;

namespace ECommerceWebApplication.DTOs.OrderDTO
{
    public class OrderCreateDTOs
    {
        [Required(ErrorMessage ="CustomerId is required.")]
        public int CustomerId { get; set; }

        [Required(ErrorMessage ="BillingAddress is required.")]
        public int BillingAddressID { get; set; }

        [Required(ErrorMessage ="ShippingAddress is required.")]
        public int ShippingAddressId { get; set; }

        [Required(ErrorMessage = "At least one order item is required.")]
        [MinLength(1, ErrorMessage = "At least one order item is required.")]
        public List<OrderItemCreateDTO> OrderItems { get; set; }
    }
}
