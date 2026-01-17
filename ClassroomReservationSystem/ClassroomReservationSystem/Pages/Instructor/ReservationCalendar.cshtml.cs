using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ClassroomReservationSystem.Data;
using ClassroomReservationSystem.Models;

namespace ClassroomReservationSystem.Pages.Instructor
{
    public class ReservationCalendarModel : PageModel
    {
        private readonly SchoolDbContext _context;

        public ReservationCalendarModel(SchoolDbContext context)
        {
            _context = context;
        }

        public List<Reservation> MyReservations { get; set; } = new();

        public async Task<IActionResult> OnGetAsync()
        {
            var username = HttpContext.Session.GetString("username");
            var role = HttpContext.Session.GetString("role");

            if (string.IsNullOrEmpty(username) || role != "Instructor")
                return RedirectToPage("/Account/Login");

            MyReservations = await _context.Reservations
                .Where(r => r.RequestedBy == username)
                .ToListAsync();

            return Page();
        }
    }
}
