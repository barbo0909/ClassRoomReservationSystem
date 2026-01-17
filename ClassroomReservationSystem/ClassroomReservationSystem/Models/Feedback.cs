namespace ClassroomReservationSystem.Models
{
    public class Feedback
    {
        public int Id { get; set; }
        public string ClassName { get; set; }
       public string SubmittedBy { get; set; } = string.Empty;

        public int StarRating { get; set; }  
        public string Comment { get; set; } = string.Empty;
        public DateTime SubmittedAt { get; set; }
    }
}
