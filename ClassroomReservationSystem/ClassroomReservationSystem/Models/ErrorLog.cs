using System.ComponentModel.DataAnnotations;

namespace ClassroomReservationSystem.Models
{
    public class ErrorLog
    {
        [Key]
        public int Id { get; set; }
        public string? UserName { get; set; }
        public string Message { get; set; } = string.Empty;
        public string StackTrace { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; }
    }
}
