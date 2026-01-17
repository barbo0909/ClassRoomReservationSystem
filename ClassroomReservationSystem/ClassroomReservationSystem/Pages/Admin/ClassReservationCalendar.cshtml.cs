using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ClassroomReservationSystem.Data;
using ClassroomReservationSystem.Models;

namespace ClassroomReservationSystem.Pages.Admin
{
    public class ClassReservationCalendarModel : PageModel
    {
        private readonly SchoolDbContext _context;

        public ClassReservationCalendarModel(SchoolDbContext context)
        {
            _context = context;
        }

        public List<Reservation> AllReservations { get; set; } = new();

        public async Task<IActionResult> OnGetAsync()
        {
            var role = HttpContext.Session.GetString("role");
            if (string.IsNullOrEmpty(role) || role != "Admin")
                return RedirectToPage("/Account/Login");

            AllReservations = await _context.Reservations
                .OrderBy(r => r.Date)
                .ToListAsync();

            return Page();
        }
    }
}
