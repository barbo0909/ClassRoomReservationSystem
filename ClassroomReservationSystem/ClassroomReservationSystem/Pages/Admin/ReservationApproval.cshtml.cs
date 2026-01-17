using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ClassroomReservationSystem.Data;
using ClassroomReservationSystem.Models;
using ClassroomReservationSystem.Helpers;
using System.Text.Json;

namespace ClassroomReservationSystem.Pages.Admin
{
    public class ReservationApprovalModel : PageModel
    {
        private readonly SchoolDbContext _context;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _config;

        public ReservationApprovalModel(SchoolDbContext context, IWebHostEnvironment env, IConfiguration config)
        {
            _context = context;
            _env = env;
            _config = config;
        }

        public List<Reservation> AllReservations { get; set; } = new();
        public List<AcademicTerm> AllTerms { get; set; } = new();
        public List<int> ConflictIds { get; set; } = new();
        public List<int> HolidayIds { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public int? SelectedTermId { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var username = HttpContext.Session.GetString("username");
            var role = HttpContext.Session.GetString("role");

            if (string.IsNullOrEmpty(username) || role != "Admin")
                return RedirectToPage("/Account/Login");

            AllTerms = await _context.AcademicTerms.OrderByDescending(t => t.CreatedAt).ToListAsync();

            var query = _context.Reservations
                .Include(r => r.AcademicTerm)
                .Where(r => !r.IsRejected);

            if (SelectedTermId.HasValue)
                query = query.Where(r => r.AcademicTermId == SelectedTermId.Value);
            else
                query = query.Where(r => r.AcademicTerm != null && r.AcademicTerm.IsActive);

            AllReservations = await query
                .OrderBy(r => r.IsApproved)
                .ThenBy(r => r.Date)
                .ToListAsync();

            ConflictIds = AllReservations
                .Where(r1 => AllReservations.Any(r2 =>
                    r1.Id != r2.Id &&
                    r1.Classroom == r2.Classroom &&
                    r1.Date == r2.Date &&
                    r1.TimeSlot == r2.TimeSlot))
                .Select(r => r.Id)
                .Distinct()
                .ToList();

            var jsonPath = Path.Combine(_env.WebRootPath, "data", "holidays.json");
            if (System.IO.File.Exists(jsonPath))
            {
                var json = await System.IO.File.ReadAllTextAsync(jsonPath);
                var holidays = JsonSerializer.Deserialize<List<Holiday>>(json);

                HolidayIds = AllReservations
                    .Where(r => holidays != null && holidays.Any(h => h.date == r.Date.ToString("MM-dd")))
                    .Select(r => r.Id)
                    .ToList();
            }

            return Page();
        }

        public async Task<IActionResult> OnPostApproveAsync(int id)
        {
            var reservation = await _context.Reservations.FindAsync(id);
            if (reservation != null)
            {
                reservation.IsApproved = true;

                _context.Logs.Add(new LogEntry
                {
                    UserName = "admin",
                    Action = $"Approved reservation for {reservation.RequestedBy} in {reservation.Classroom} on {reservation.Date:dd.MM.yyyy} ({reservation.TimeSlot})",
                    Result = "Success",
                    Timestamp = DateTime.Now
                });

                await _context.SaveChangesAsync();

                var usersJson = await System.IO.File.ReadAllTextAsync(Path.Combine(_env.WebRootPath, "data", "users.json"));
                var users = JsonSerializer.Deserialize<List<Dictionary<string, object>>>(usersJson);
                var user = users?.FirstOrDefault(u => u["Username"].ToString() == reservation.RequestedBy);

                if (user != null && user.ContainsKey("Email"))
                {
                    var email = user["Email"]?.ToString();
                    if (!string.IsNullOrWhiteSpace(email))
                    {
                        var holidaysJson = await System.IO.File.ReadAllTextAsync(Path.Combine(_env.WebRootPath, "data", "holidays.json"));
                        var holidays = JsonSerializer.Deserialize<List<Holiday>>(holidaysJson);

                        bool isHoliday = holidays != null && holidays.Any(h => h.date == reservation.Date.ToString("MM-dd"));

                        var subject = isHoliday ? "Reservation Approved (Holiday Warning)" : "Reservation Approved";
                        var body = isHoliday
                            ? $"Your reservation for {reservation.Classroom} on {reservation.Date:dd.MM.yyyy} ({reservation.TimeSlot}) has been approved.\n\n⚠ Note: This date is a public holiday. Please ensure room access is available."
                            : $"Your reservation for {reservation.Classroom} on {reservation.Date:dd.MM.yyyy} ({reservation.TimeSlot}) has been approved.";

                        EmailHelper.SendEmail(_config, email, subject, body);
                    }
                }
            }

            return RedirectToPage(new { SelectedTermId });
        }

        public async Task<IActionResult> OnPostRejectAsync(int id)
        {
            var reservation = await _context.Reservations.FindAsync(id);
            if (reservation != null)
            {
                reservation.IsRejected = true;

                _context.Logs.Add(new LogEntry
                {
                    UserName = "admin",
                    Action = $"Rejected reservation for {reservation.RequestedBy} in {reservation.Classroom} on {reservation.Date:dd.MM.yyyy} ({reservation.TimeSlot})",
                    Result = "Rejected",
                    Timestamp = DateTime.Now
                });

                var usersJson = await System.IO.File.ReadAllTextAsync(Path.Combine(_env.WebRootPath, "data", "users.json"));
                var users = JsonSerializer.Deserialize<List<Dictionary<string, object>>>(usersJson);
                var user = users?.FirstOrDefault(u => u["Username"].ToString() == reservation.RequestedBy);

                if (user != null && user.ContainsKey("Email"))
                {
                    var email = user["Email"]?.ToString();
                    if (!string.IsNullOrWhiteSpace(email))
                    {
                        var holidaysJson = await System.IO.File.ReadAllTextAsync(Path.Combine(_env.WebRootPath, "data", "holidays.json"));
                        var holidays = JsonSerializer.Deserialize<List<Holiday>>(holidaysJson);

                        bool isHoliday = holidays != null && holidays.Any(h => h.date == reservation.Date.ToString("MM-dd"));

                        var subject = isHoliday ? "Reservation Rejected (Holiday)" : "Reservation Rejected";
                        var body = isHoliday
                            ? $"Your reservation for {reservation.Classroom} on {reservation.Date:dd.MM.yyyy} ({reservation.TimeSlot}) has been rejected.\n\n❌ Reason: The date falls on a public holiday."
                            : $"Your reservation for {reservation.Classroom} on {reservation.Date:dd.MM.yyyy} ({reservation.TimeSlot}) has been rejected.";

                        EmailHelper.SendEmail(_config, email, subject, body);
                    }
                }

                await _context.SaveChangesAsync();
            }

            return RedirectToPage(new { SelectedTermId });
        }

        public class Holiday
        {
            public string date { get; set; }
            public string localName { get; set; }
            public string name { get; set; }
        }
    }
}
