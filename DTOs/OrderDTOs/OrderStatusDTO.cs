using ECommerceWebApplication.Models;
using System.ComponentModel.DataAnnotations;

namespace ECommerceWebApplication.DTOs.OrderDTO
{
    public class OrderStatusDTO
    {
        [Required(ErrorMessage = "OrderId is Required")]
        public int OrderId { get; set; }
        [Required]
        [EnumDataType(typeof(OrderStatus), ErrorMessage = "Invalid Order Status.")]
        public OrderStatus OrderStatus { get; set; }
    }
}
