using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ClassroomReservationSystem.Data;
using ClassroomReservationSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace ClassroomReservationSystem.Pages.Admin
{
    public class LogsModel : PageModel
    {
        private readonly SchoolDbContext _context;
        public LogsModel(SchoolDbContext context) => _context = context;

        public List<LogEntry> LogEntries { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public string? Search { get; set; }

        [BindProperty(SupportsGet = true)]
        public int PageNumber { get; set; } = 1;

        public int TotalPages { get; set; }

        private const int PageSize = 50;

        public async Task<IActionResult> OnGetAsync()
        {
            var username = HttpContext.Session.GetString("username");
            var role = HttpContext.Session.GetString("role");

            if (string.IsNullOrEmpty(username) || role != "Admin")
                return RedirectToPage("/Account/Login");

            var query = _context.Logs.AsQueryable();

            if (!string.IsNullOrWhiteSpace(Search))
            {
                query = query.Where(l => l.UserName.Contains(Search) || l.Action.Contains(Search));
            }

            var totalLogs = await query.CountAsync();
            TotalPages = (int)Math.Ceiling(totalLogs / (double)PageSize);

            LogEntries = await query
                .OrderByDescending(l => l.Timestamp)
                .Skip((PageNumber - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();

            return Page();
        }

        public async Task<IActionResult> OnPostClearAllAsync()
        {
            var username = HttpContext.Session.GetString("username");
            var role = HttpContext.Session.GetString("role");

            if (string.IsNullOrEmpty(username) || role != "Admin")
                return RedirectToPage("/Account/Login");

            _context.Logs.RemoveRange(_context.Logs);
            await _context.SaveChangesAsync();

            return RedirectToPage();
        }
    }
}
