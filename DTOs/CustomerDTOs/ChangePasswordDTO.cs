using System.ComponentModel.DataAnnotations;

namespace ECommerceWebApplication.DTOs.CustomerDTOs
{
    public class ChangePasswordDTO
    {
        [Required(ErrorMessage = "CustomerId is required.")]
        public int CustomerId { get; set; }

        [Required(ErrorMessage = "Current password is required.")]      
        public string CurrentPassword { get; set; }

        [Required(ErrorMessage = "NewPassword is required.")]
        [StringLength(8, ErrorMessage = "NewPassword must be grater than 8 characters.")]
        public string NewPassword { get; set; }

        [Required(ErrorMessage ="ConfirmNewPassword is required.")]
        [Compare("NewPassword", ErrorMessage = "Password do not match")]
        public string ConfirmNewPassword { get; set; }
    }
}
