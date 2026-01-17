using System.ComponentModel.DataAnnotations;

namespace ClassroomReservationSystem.Models
{
    public class Class
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string ClassName { get; set; }

    [Required]
    public int PersonCount { get; set; }

    public string Description { get; set; }
}

}
