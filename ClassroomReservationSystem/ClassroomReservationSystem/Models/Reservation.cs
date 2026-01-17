using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ClassroomReservationSystem.Models
{
    [Index(nameof(Date))]
    [Index(nameof(Classroom))]
    [Index(nameof(TimeSlot))]
    [Index(nameof(AcademicTermId))]
    public class Reservation
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Classroom { get; set; }

        [Required]
        public DateTime Date { get; set; }

        [Required]
        public string TimeSlot { get; set; }

        [Required]
        public string RequestedBy { get; set; }

        [Required]
        public bool IsApproved { get; set; } = false;

        public bool IsRejected { get; set; } = false;

        public int? AcademicTermId { get; set; }

        [ForeignKey("AcademicTermId")]
        public AcademicTerm? AcademicTerm { get; set; }
    }
}
