using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RentEasy.Models
{
    [Index(nameof(Email), IsUnique = true)]
    public class Tenant
    {
        public Int32 TenantId { get; set; }

        [Required]
        [StringLength(80, MinimumLength = 3)]
        [Display(Name = "Full Name")]
        public required string FullName { get; set; }

        [Required]
        [EmailAddress]
        [Column(TypeName = "VarChar(120)")]
        public required string Email { get; set; }

        [Phone]
        [Display(Name = "Phone Number")]
        public string? PhoneNumber { get; set; }

        //nav
        public ICollection<RentalRequest> RentalRequests { get; set; } = new List<RentalRequest>();
    }
}
