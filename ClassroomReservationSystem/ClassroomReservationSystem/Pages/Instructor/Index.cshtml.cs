using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ClassroomReservationSystem.Pages.Instructor
{
    public class IndexModel : PageModel
    {
        public IActionResult OnGet()
        {
            var usernameCookie = Request.Cookies["username"];
            var tokenCookie = Request.Cookies["token"];
            var sessionCookie = Request.Cookies["session_id"];

            var usernameSession = HttpContext.Session.GetString("username");
            var tokenSession = HttpContext.Session.GetString("token");
            var sessionIdSession = HttpContext.Session.GetString("session_id");

            if (usernameCookie == null || tokenCookie == null || sessionCookie == null)
                return RedirectToPage("/Account/Login");

            if (usernameCookie != usernameSession || tokenCookie != tokenSession || sessionCookie != sessionIdSession)
                return RedirectToPage("/Account/Login");

            if (usernameSession != "instructor1")
                return RedirectToPage("/Account/Login");

            return Page();
        }
    }
}
