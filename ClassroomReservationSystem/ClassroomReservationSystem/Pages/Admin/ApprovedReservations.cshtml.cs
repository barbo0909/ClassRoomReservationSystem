using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ClassroomReservationSystem.Data;
using ClassroomReservationSystem.Models;

namespace ClassroomReservationSystem.Pages.Admin
{
    public class ApprovedReservationsModel : PageModel
    {
        private readonly SchoolDbContext _context;

        public ApprovedReservationsModel(SchoolDbContext context)
        {
            _context = context;
        }

        public List<Reservation> ApprovedReservations { get; set; } = new();

        public async Task OnGetAsync()
        {
            ApprovedReservations = await _context.Reservations
                .Where(r => r.IsApproved && !r.IsRejected)
                .Include(r => r.AcademicTerm) 
                .OrderByDescending(r => r.Date)
                .ToListAsync();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            var reservation = await _context.Reservations
                .Include(r => r.AcademicTerm) 
                .FirstOrDefaultAsync(r => r.Id == id && r.IsApproved);

            if (reservation != null)
            {
                _context.Reservations.Remove(reservation);

                _context.Logs.Add(new LogEntry
                {
                    UserName = "admin",
                    Action = $"Deleted approved reservation of {reservation.RequestedBy} for {reservation.Classroom} on {reservation.Date:dd.MM.yyyy} ({reservation.TimeSlot}) - Term: {reservation.AcademicTerm?.TermName}",
                    Result = "Deleted",
                    Timestamp = DateTime.Now
                });

                await _context.SaveChangesAsync();
            }

            return RedirectToPage();
        }
    }
}
