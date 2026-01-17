using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ClassroomReservationSystem.Data;
using ClassroomReservationSystem.Models;
using ClassroomReservationSystem.Helpers;
using Microsoft.Extensions.Configuration;

namespace ClassroomReservationSystem.Pages.Instructor
{
    public class FeedbackModel : PageModel
    {
        private readonly SchoolDbContext _context;
        private readonly IConfiguration _config;

        public FeedbackModel(SchoolDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        [BindProperty]
        public Feedback NewFeedback { get; set; } = new();

        public List<string> ClassesUsed { get; set; } = new();

        public IActionResult OnGet()
        {
            var username = HttpContext.Session.GetString("username");
            var role = HttpContext.Session.GetString("role");

            if (string.IsNullOrEmpty(username) || role != "Instructor")
                return RedirectToPage("/Account/Login");

            ClassesUsed = _context.Reservations
                .Where(r => r.RequestedBy == username && r.IsApproved)
                .Select(r => r.Classroom)
                .Distinct()
                .ToList();

            return Page();
        }

       public async Task<IActionResult> OnPostAsync()
{
    var username = HttpContext.Session.GetString("username");
    var role = HttpContext.Session.GetString("role");

    if (string.IsNullOrWhiteSpace(username) || role != "Instructor")
        return RedirectToPage("/Account/Login");

    ClassesUsed = _context.Reservations
        .Where(r => r.RequestedBy == username && r.IsApproved)
        .Select(r => r.Classroom)
        .Distinct()
        .ToList();

    if (!ClassesUsed.Contains(NewFeedback.ClassName))
    {
        ModelState.AddModelError(string.Empty, "You can only submit feedback for classes you've attended.");
        return Page();
    }

    if (!ModelState.IsValid)
        return Page();

    NewFeedback.SubmittedBy = username;
    NewFeedback.SubmittedAt = DateTime.Now;

    _context.Feedbacks.Add(NewFeedback);

    _context.Logs.Add(new LogEntry
    {
        UserName = username,
        Action = $"Submitted feedback for class '{NewFeedback.ClassName}' with {NewFeedback.StarRating} stars",
        Result = "Success",
        Timestamp = DateTime.Now
    });

    await _context.SaveChangesAsync();

    EmailHelper.SendEmail(
        _config,
        "barbarosmurat07@icloud.com", 
        $"New Feedback from {username}",
        $"Class: {NewFeedback.ClassName}\nRating: {NewFeedback.StarRating}\nComment: {NewFeedback.Comment}\n\nSubmitted by: {username} on {DateTime.Now:dd.MM.yyyy HH:mm}"
    );

    _context.Logs.Add(new LogEntry
    {
        UserName = "System",
        Action = $"Feedback email sent to admin for class '{NewFeedback.ClassName}'",
        Result = "EmailSent",
        Timestamp = DateTime.Now
    });

    await _context.SaveChangesAsync();

    return RedirectToPage("/Instructor/Feedback");
}

    }
}
