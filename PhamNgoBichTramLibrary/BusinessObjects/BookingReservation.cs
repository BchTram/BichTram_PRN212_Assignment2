using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BusinessObjects
{
    [Table("BookingReservation")]
    public class BookingReservation
    {
        [Key]
        public int BookingReservationID { get; set; }

        [Required]
        public DateTime? BookingDate { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal? TotalPrice { get; set; }

        public int CustomerID { get; set; }

        [ForeignKey("CustomerID")]
        public Customer Customer { get; set; }

        public byte? BookingStatus { get; set; }

        public ICollection<BookingDetail> BookingDetails { get; set; }
    }
}