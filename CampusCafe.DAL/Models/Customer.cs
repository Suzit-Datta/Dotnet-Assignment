using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace CampusCafe.DAL.Models
{
    [Table("customers")]
    public class Customer
    {
        [Key]
        public Guid Id { get; set; }

        [Required(ErrorMessage = "Customer name is required")]
        [MaxLength(50, ErrorMessage = "Cutomer name is too lerge")]
        public required string Name { get; set; }

        [Required(ErrorMessage = "Customer email is required")]
        [EmailAddress(ErrorMessage = "Need a valid email address")]
        public required string Email { get; set; }

        [Required(ErrorMessage = "Customer password is required")]
        public required string PasswordHash { get; set; }

        [Required(ErrorMessage = "Customer password is required")]
        [MaxLength(10, ErrorMessage = "Id number is too lerge")]
        public required string StudentId { get; set; }

        public Profile? Profile { get; set; }

        public Cart? Cart { get; set; }

        public ICollection<Order> Orders { get; set; } = new List<Order>();

    }
}
