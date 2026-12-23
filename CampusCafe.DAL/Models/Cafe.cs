using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CampusCafe.DAL.Models
{
    [Table("cafes")]
    public class Cafe
    {
        [Key]
        public Guid Id { get; set; }

        [Required(ErrorMessage = "Cafe Name is required")]
        [MaxLength(25, ErrorMessage = "Cafe Name is too long")]
        public required string CafeName { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public required string Email { get; set; }

        [Required(ErrorMessage = "Password is required")]
        public required string PasswordHash { get; set; }

        public bool IsApproved { get; set; } = false;

        public Profile? Profile { get; set; }

        public ICollection<Order> Orders { get; set; } = new List<Order>();

        public ICollection<FoodItem> FoodItems { get; set; } = new List<FoodItem>();
    }
}
