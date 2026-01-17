using Microsoft.AspNetCore.Mvc.RazorPages;
using ClassroomReservationSystem.Data;
using ClassroomReservationSystem.Models;

namespace ClassroomReservationSystem.Pages.Admin
{
    public class ClassListModel : PageModel
    {
        private readonly SchoolDbContext _context;

        public ClassListModel(SchoolDbContext context)
        {
            _context = context;
        }

        public List<Class> Classes { get; set; } = new();
        public List<Feedback> Feedbacks { get; set; } = new();

        public void OnGet()
        {
            Classes = _context.Classes.ToList();
            Feedbacks = _context.Feedbacks.ToList();
        }
    }
}
