using System.ComponentModel.DataAnnotations;

namespace RentEasy.Models
{
    public class PropertyDetails
    {
        public Int32 PropertyDetailsId { get; set; }

        [Display(Name = "TblProperties Title")]
        public Int32 PropertyId { get; set; }

        [Range(0, 20)]
        public Byte Bedrooms { get; set; }

        [Range(1, 10)]
        public Byte Bathrooms { get; set; }

        [Range(10, 5000)]
        [Display(Name = "Area (sqm)")]
        public Int16 AreaSqm { get; set; }

        public Boolean IsFurnished { get; set; }

        [MaxLength(1000)]
        [DataType(DataType.MultilineText)]
        public string? Description { get; set; }

        //nav
        public Property? Property { get; set; }
    
}
}
