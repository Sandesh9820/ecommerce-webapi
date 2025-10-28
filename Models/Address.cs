using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ECommerceWebApplication.Models;
using Microsoft.EntityFrameworkCore;



namespace ECommerceWebApplication.Models
{
    public class Address
    {

        public int ID { get; set; }

        [Required]
        public int CustomerId { get; set; }

        [ForeignKey("CustomerId")]
        public Customer Customer { get; set; }

        [Required(ErrorMessage = "Address Line 1 is required")]
        [StringLength(100, ErrorMessage = "Address Line 1 cannot exceed 100 characters.")]
        public string AddressLine1 { get; set; }

        [Required(ErrorMessage = "Address Line 2 is required")]
        [StringLength(100, ErrorMessage = "Address Line 2 cannot exceed 100 characters.")]
        public string AddressLine2 { get; set; }

        [Required(ErrorMessage = "City is Required.")]
        [StringLength(50, ErrorMessage = "City cannot be greater than 50")]
        public string City { get; set; }

        [Required(ErrorMessage = "State is Required.")]
        [StringLength(50, ErrorMessage = "State cannot be greater than 50")]
        public string State { get; set; }

        [Required(ErrorMessage = "PostalCode is Required.")]
        [StringLength(50, ErrorMessage = "PostalCode cannot be greater than 50")]
        public string PostalCode {  get; set; }

        [Required(ErrorMessage = "Country is Required.")]
        [StringLength(50, ErrorMessage = "Country cannot be greater than 50")]
        public string Country { get; set; }
    }
}
