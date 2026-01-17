using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ClassroomReservationSystem.Data;
using ClassroomReservationSystem.Models;
using ClassroomReservationSystem.Helpers;
using System.Text.Json;

namespace ClassroomReservationSystem.Pages.Instructor
{
    public class ReservationModel : PageModel
    {
        private readonly SchoolDbContext _context;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _config;

        public ReservationModel(SchoolDbContext context, IWebHostEnvironment env, IConfiguration config)
        {
            _context = context;
            _env = env;
            _config = config;
        }

        public List<Reservation> MyReservations { get; set; } = new();
        public List<AcademicTerm> AllTerms { get; set; } = new();
        public List<Class> AllClasses { get; set; } = new();

        [BindProperty]
        public Reservation NewReservation { get; set; } = new();

        [BindProperty]
        public bool IsRecurring { get; set; }

        [BindProperty]
        public int RepeatCount { get; set; } = 1;

        public IActionResult OnGet()
        {
            var username = HttpContext.Session.GetString("username");
            var role = HttpContext.Session.GetString("role");

            if (string.IsNullOrEmpty(username) || role != "Instructor")
                return RedirectToPage("/Account/Login");

            AllTerms = _context.AcademicTerms.Where(t => t.IsActive).OrderByDescending(t => t.CreatedAt).ToList();
            AllClasses = _context.Classes.OrderBy(c => c.ClassName).ToList();

            MyReservations = _context.Reservations
                .Where(r => r.RequestedBy == username)
                .Include(r => r.AcademicTerm)
                .OrderByDescending(r => r.Date)
                .ToList();

            return Page();
        }

        public async Task<IActionResult> OnPostAddAsync([FromServices] IHttpClientFactory httpClientFactory)
        {
            var username = HttpContext.Session.GetString("username");
            var role = HttpContext.Session.GetString("role");

            if (string.IsNullOrEmpty(username) || role != "Instructor")
                return RedirectToPage("/Account/Login");

            AllTerms = await _context.AcademicTerms.Where(t => t.IsActive).OrderByDescending(t => t.CreatedAt).ToListAsync();
            AllClasses = await _context.Classes.OrderBy(c => c.ClassName).ToListAsync();

            var selectedTerm = await _context.AcademicTerms.FirstOrDefaultAsync(t => t.Id == NewReservation.AcademicTermId);
            if (selectedTerm == null || !selectedTerm.IsActive)
            {
                ModelState.AddModelError(string.Empty, "You can only submit reservations for the active academic term.");
                return Page();
            }

            var client = httpClientFactory.CreateClient();
            var year = NewReservation.Date.Year;
            var apiUrl = $"https://date.nager.at/api/v3/PublicHolidays/{year}/TR";
            List<string> warningDates = new();

            try
            {
                var response = await client.GetAsync(apiUrl);
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var holidays = JsonSerializer.Deserialize<List<PublicHoliday>>(json);
                    for (int i = 0; i < (IsRecurring ? RepeatCount : 1); i++)
                    {
                        var date = NewReservation.Date.AddDays(i * 7);
                        if (holidays.Any(h => h.Date.Date == date.Date))
                            warningDates.Add(date.ToString("dd.MM.yyyy"));
                    }
                }
            }
            catch
            {
                ModelState.AddModelError(string.Empty, "Warning: Could not check public holiday API. Proceeding anyway.");
            }

            if (warningDates.Any())
            {
                ModelState.AddModelError(string.Empty, $"Warning: Public holiday(s) on {string.Join(", ", warningDates)}.");
                var usersJsonPath = Path.Combine(_env.WebRootPath, "data", "users.json");
                if (System.IO.File.Exists(usersJsonPath))
                {
                    var usersJson = await System.IO.File.ReadAllTextAsync(usersJsonPath);
                    var users = JsonSerializer.Deserialize<List<Dictionary<string, object>>>(usersJson);
                    var user = users?.FirstOrDefault(u => u["Username"].ToString() == username);
                    if (user != null && user.TryGetValue("Email", out var emailObj))
                    {
                        var email = emailObj?.ToString();
                        if (!string.IsNullOrWhiteSpace(email))
                        {
                            EmailHelper.SendEmail(
                                _config,
                                email,
                                "Reservation Warning: Holiday Detected",
                                $"Some of your requested reservations fall on an official holiday:\n{string.Join(", ", warningDates)}.\n\nPlease review your submission."
                            );
                        }
                    }
                }
            }

            List<Reservation> reservations = new();

            for (int i = 0; i < (IsRecurring ? RepeatCount : 1); i++)
            {
                var date = NewReservation.Date.AddDays(i * 7);

                bool hasConflict = await _context.Reservations.AnyAsync(r =>
                    r.Classroom == NewReservation.Classroom &&
                    r.Date == date &&
                    r.TimeSlot == NewReservation.TimeSlot &&
                    r.IsApproved &&
                    r.AcademicTermId == NewReservation.AcademicTermId);

                if (hasConflict)
                {
                    ModelState.AddModelError(string.Empty, $"Conflict detected on {date:dd.MM.yyyy}. Reservation not added.");
                    continue;
                }

                reservations.Add(new Reservation
                {
                    Classroom = NewReservation.Classroom,
                    Date = date,
                    TimeSlot = NewReservation.TimeSlot,
                    RequestedBy = username,
                    IsApproved = false,
                    AcademicTermId = NewReservation.AcademicTermId
                });
            }

            _context.Reservations.AddRange(reservations);
            await _context.SaveChangesAsync();

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            var username = HttpContext.Session.GetString("username");
            var role = HttpContext.Session.GetString("role");

            if (string.IsNullOrEmpty(username) || role != "Instructor")
                return RedirectToPage("/Account/Login");

            var reservation = await _context.Reservations
                .Where(r => r.RequestedBy == username && r.Id == id && !r.IsApproved)
                .FirstOrDefaultAsync();

            if (reservation != null)
            {
                _context.Reservations.Remove(reservation);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage();
        }

        public class PublicHoliday
        {
            public DateTime Date { get; set; }
            public string LocalName { get; set; }
            public string Name { get; set; }
        }
    }
}
