using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ClassroomReservationSystem.Helpers;

namespace ClassroomReservationSystem.Pages.Instructor
{
    public class ContactModel : PageModel
    {
        private readonly IConfiguration _config;

        public ContactModel(IConfiguration config)
        {
            _config = config;
        }

        [BindProperty]
        public ContactFormModel ContactForm { get; set; } = new();

        public class ContactFormModel
        {
            public string Subject { get; set; } = string.Empty;
            public string Message { get; set; } = string.Empty;
        }

        public IActionResult OnPost()
        {
            var sender = HttpContext.Session.GetString("username") ?? "Unknown User";

            var content = $"New message from: {sender}\n\nSubject: {ContactForm.Subject}\n\nMessage:\n{ContactForm.Message}";

            EmailHelper.SendEmail(_config, "admin@example.com", $"Contact Request: {ContactForm.Subject}", content);

            TempData["Success"] = "Your message has been sent to the admin.";
            return RedirectToPage("/Instructor/InstructorDashboard");
        }
    }
}
