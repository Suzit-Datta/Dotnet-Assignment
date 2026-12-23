using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CampusCafe.DAL.Models
{
    [Table("profiles")]
    public class Profile
    {
        [Key]
        public Guid Id { get; set; }

        [Phone]
        [MaxLength(30)]
        public string? PhoneNumber { get; set; }

        [MaxLength(300)]
        public string? Address { get; set; }

        public Guid? AdminId { get; set; }

        [ForeignKey(nameof(AdminId))]
        public Admin? Admin { get; set; }

        public Guid? CafeId { get; set; }

        [ForeignKey(nameof(CafeId))]
        public Cafe? Cafe { get; set; }

        public Guid? CustomerId { get; set; }

        [ForeignKey(nameof(CustomerId))]
        public Customer? Customer { get; set; }
    }
}
