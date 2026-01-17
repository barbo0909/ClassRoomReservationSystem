using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ClassroomReservationSystem.Data;
using ClassroomReservationSystem.Models;

namespace ClassroomReservationSystem.Pages.Admin
{
    public class ClassDetailFeedbackModel : PageModel
    {
        private readonly SchoolDbContext _context;

        public ClassDetailFeedbackModel(SchoolDbContext context)
        {
            _context = context;
        }

        [BindProperty(SupportsGet = true)]
        public string ClassName { get; set; } = string.Empty;

        public List<Feedback> Feedbacks { get; set; } = new();

        public IActionResult OnGet()
        {
            var username = HttpContext.Session.GetString("username");
            var role = HttpContext.Session.GetString("role");

            if (string.IsNullOrEmpty(username) || role != "Admin")
                return RedirectToPage("/Account/Login");

            if (!string.IsNullOrWhiteSpace(ClassName))
            {
                Feedbacks = _context.Feedbacks
                    .Where(f => f.ClassName == ClassName)
                    .OrderByDescending(f => f.SubmittedAt)
                    .ToList();
            }

            return Page();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            var feedback = await _context.Feedbacks.FindAsync(id);

            if (feedback != null)
            {
                ClassName = feedback.ClassName;
                _context.Feedbacks.Remove(feedback);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage(new { ClassName });
        }
    }
}
