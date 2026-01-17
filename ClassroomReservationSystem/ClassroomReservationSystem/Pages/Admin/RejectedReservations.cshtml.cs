using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ClassroomReservationSystem.Data;
using ClassroomReservationSystem.Models;
using ClassroomReservationSystem.Helpers;

namespace ClassroomReservationSystem.Pages.Admin
{
    public class RejectedReservationsModel : PageModel
    {
        private readonly SchoolDbContext _context;

        public RejectedReservationsModel(SchoolDbContext context)
        {
            _context = context;
        }

        public List<Reservation> RejectedReservations { get; set; } = new();

        public async Task OnGetAsync()
        {
            RejectedReservations = await _context.Reservations
                .Include(r => r.AcademicTerm)
                .Where(r => r.IsRejected)
                .OrderByDescending(r => r.Date)
                .ToListAsync();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            var reservation = await _context.Reservations.FindAsync(id);
            if (reservation != null && reservation.IsRejected)
            {
                _context.Reservations.Remove(reservation);

                _context.Logs.Add(new LogEntry
                {
                    UserName = "admin",
                    Action = $"Deleted rejected reservation of {reservation.RequestedBy} for {reservation.Classroom} on {reservation.Date:dd.MM.yyyy} ({reservation.TimeSlot})",
                    Result = "Deleted",
                    Timestamp = DateTime.Now
                });

                await _context.SaveChangesAsync();
            }

            return RedirectToPage();
        }
    }
}
