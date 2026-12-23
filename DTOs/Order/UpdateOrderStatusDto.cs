using System.ComponentModel.DataAnnotations;

namespace CampusCafe.DTOs.Order
{
    public class UpdateOrderStatusDto
    {
        [Required(ErrorMessage = "Status is required")]
        [RegularExpression("^(Pending|Accepted|Preparing|Ready|Completed|Cancelled)$",
            ErrorMessage = "Status must be Pending, Accepted, Preparing, Ready, Completed or Cancelled")]
        public required string Status { get; set; }
    }
}
