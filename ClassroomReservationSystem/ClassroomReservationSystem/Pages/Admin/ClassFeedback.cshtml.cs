using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ClassroomReservationSystem.Data;

namespace ClassroomReservationSystem.Pages.Admin
{
    public class ClassFeedbackModel : PageModel
    {
        private readonly SchoolDbContext _context;

        public ClassFeedbackModel(SchoolDbContext context)
        {
            _context = context;
        }

        public List<ClassFeedbackSummary> FeedbackSummaries { get; set; } = new();

        public IActionResult OnGet()
        {
            var username = HttpContext.Session.GetString("username");
            var role = HttpContext.Session.GetString("role");

            if (string.IsNullOrEmpty(username) || role != "Admin")
                return RedirectToPage("/Account/Login");

            FeedbackSummaries = _context.Feedbacks
                .GroupBy(f => f.ClassName)
                .Select(g => new ClassFeedbackSummary
                {
                    ClassName = g.Key,
                    AverageStars = g.Average(f => f.StarRating),
                    FeedbackCount = g.Count()
                })
                .OrderByDescending(f => f.AverageStars)
                .ToList();

            return Page();
        }

        public class ClassFeedbackSummary
        {
            public string ClassName { get; set; }
            public double AverageStars { get; set; }
            public int FeedbackCount { get; set; }
        }
    }
}
