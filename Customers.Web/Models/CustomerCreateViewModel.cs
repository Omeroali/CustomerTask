using System.ComponentModel.DataAnnotations;

namespace Customers.Web.Models
{
    public class CustomerCreateViewModel
    {
        [Required(ErrorMessage = "Full name is required")]
        public string FullName { get; set; } = string.Empty;



        [Required(ErrorMessage = "Phone number is required")]
        [RegularExpression(@"^\d+$", ErrorMessage = "Phone number must contain digits only")]
        [StringLength(15, MinimumLength = 8, ErrorMessage = "Phone number length is invalid")]
        public string PhoneNumber { get; set; } = string.Empty;



        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string? Email { get; set; }

        public string? Address { get; set; }
    }
}
