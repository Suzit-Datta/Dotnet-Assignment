using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CampusCafe.DAL.Models
{
    [Table("admins")]
    public class Admin
    {
        [Key]
        public Guid Id { get; set; }

        [Required(ErrorMessage = "Name is Requied"), MaxLength(100)]
        public required string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is Requied"), EmailAddress, MaxLength(150)]
        public required string Email { get; set; } = string.Empty;

        [Required]
        public required string PasswordHash { get; set; } = string.Empty;

        public Profile? Profile { get; set; }

    }
}
