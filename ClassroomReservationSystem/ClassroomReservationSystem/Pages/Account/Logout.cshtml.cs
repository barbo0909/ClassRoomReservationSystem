using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ClassroomReservationSystem.Helpers;
using ClassroomReservationSystem.Data;

namespace ClassroomReservationSystem.Pages.Account
{
    public class LogoutModel : PageModel
    {
        private readonly SchoolDbContext _context;

        public LogoutModel(SchoolDbContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            var username = HttpContext.Session.GetString("username") ?? "Unknown";
            LoggerHelper.Log(_context, username, "Logout", "Success");

            HttpContext.Session.Clear();
            Response.Cookies.Delete("username");
            Response.Cookies.Delete("token");
            Response.Cookies.Delete("session_id");

            return RedirectToPage("/Account/Login");
        }
    }
}
