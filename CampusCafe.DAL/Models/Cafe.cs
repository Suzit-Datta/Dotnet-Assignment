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
        public Guid id { get; set; }

        [Required(ErrorMessage = "Cafe Name is required")]
        [MaxLength(25, ErrorMessage = "Cafe Name is too long")]
        public required string cafeName { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public required string email { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [MinLength(4, ErrorMessage = "Password must be at least 4 characters long")]
        public required string passwordHash { get; set; }

        public bool IsApproved { get; set; } = false;
    }
}
