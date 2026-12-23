using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CampusCafe.DAL.Models
{
    [Table("fooditems")]
    public class FoodItem
    {
        [Key]
        public Guid Id  { get; set; }

        [Required(ErrorMessage = "Name Required"), MaxLength(100)]
        public required string Name { get; set; }

        [Required(ErrorMessage = "Price is required")]
        [Column(TypeName = "decimal(10,2)")]
        [Range(0.01, 999999.99)]
        public decimal Price { get; set; }

        [MaxLength(500)]
        public string? Description { get; set; }
        public bool IsApproved { get; set; } = false;

        [Required]
        public Guid CafeId { get; set; }

        [ForeignKey(nameof(CafeId))]
        public Cafe Cafe { get; set; } = null!;

    }
}
