using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RentEasy.Models
{
    // tenant -property >> manytomany
    [Index(nameof(TenantId), nameof(PropertyId), nameof(RequestDate), IsUnique = true)]
    public class RentalRequest
    {
        public Int32 RentalRequestId { get; set; }

        [Display(Name = "TblTenants Name")]
        public Int32 TenantId { get; set; }

        [Display(Name = "TblProperties Title")]
        public Int32 PropertyId { get; set; }

        [Precision(10, 2)]
        [Range(1, 100000)]
        [DataType(DataType.Currency)]
        [Display(Name = "Proposed Rent")]
        public Decimal ProposedRent { get; set; }

        [Range(1, 60)]
        [Display(Name = "Duration (months)")]
        public Int16 DurationMonths { get; set; } = 12;

        [Column(TypeName = "tinyint")]
        public ERequestStatus Status { get; set; } = ERequestStatus.Pending;

        [DataType(DataType.Date)]
        [Display(Name = "Request Date")]
        public DateTime RequestDate { get; set; } = DateTime.Today;

        [StringLength(500)]
        public string? Message { get; set; }

        //Navigation
        public Tenant? Tenant { get; set; }
        public Property? Property { get; set; }
    }

    public enum ERequestStatus
    {
        Pending,
        Approved,
        Rejected,
        Cancelled
    }
}
