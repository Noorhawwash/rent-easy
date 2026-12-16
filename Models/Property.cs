using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RentEasy.Models
{
    [Table("TblProperties", Schema = "rent")]
    [Index(nameof(ListingCode), IsUnique = true)]

    public class Property
    {

        public Int32 PropertyId { get; set; }

        [Required]
        [StringLength(20, MinimumLength = 3)]
        [Display(Name = "Listing Code")]
        public required string ListingCode { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 5)]
        public required string Title { get; set; }

        [Required]
        [Column(TypeName = "VarChar(200)")]
        public required string Address { get; set; }

        [Required]
        [StringLength(60)]
        public required string City { get; set; }

        [Precision(10, 2)]
        [Range(50, 100000)]
        [DataType(DataType.Currency)]
        [Display(Name = "Monthly Rent")]
        public Decimal MonthlyRent { get; set; }

        [Column(TypeName = "tinyint")]
        [Display(Name = "Property Type")]
        public EPropertyType PropertyType { get; set; } = EPropertyType.Apartment;

        //nav
        public PropertyDetails? PropertyDetails { get; set; }
        public ICollection<RentalRequest> RentalRequests { get; set; } = new List<RentalRequest>();
    }

    public enum EPropertyType
    {
        Apartment,
        Studio,
        Office,
        
    }
}

