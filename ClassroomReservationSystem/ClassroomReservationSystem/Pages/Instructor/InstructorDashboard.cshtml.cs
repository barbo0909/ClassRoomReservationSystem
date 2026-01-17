using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ClassroomReservationSystem.Pages.Instructor
{
    public class InstructorDashboardModel : PageModel
    {
        public IActionResult OnGet()
        {
            var role = HttpContext.Session.GetString("role");
            if (string.IsNullOrEmpty(role) || role != "Instructor")
                return RedirectToPage("/Account/Login");

            return Page();
        }
    }
}
