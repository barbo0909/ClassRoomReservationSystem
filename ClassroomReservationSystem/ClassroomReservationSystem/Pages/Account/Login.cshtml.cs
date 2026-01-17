using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;
using ClassroomReservationSystem.Models;
using ClassroomReservationSystem.Data;
using ClassroomReservationSystem.Helpers;

namespace ClassroomReservationSystem.Pages.Account
{
    public class LoginModel : PageModel
    {
        private readonly SchoolDbContext _context;

        public LoginModel(SchoolDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public string Username { get; set; }

        [BindProperty]
        public string Password { get; set; }

        public string ErrorMessage { get; set; }

        public IActionResult OnGet()
        {
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var usersJson = await System.IO.File.ReadAllTextAsync("wwwroot/data/users.json");
            var users = JsonSerializer.Deserialize<List<User>>(usersJson);

            var user = users.FirstOrDefault(u =>
                u.Username.Equals(Username, StringComparison.OrdinalIgnoreCase) &&
                u.Password == Password &&
                u.IsActive);

            if (user != null)
            {
                var token = Guid.NewGuid().ToString();

                HttpContext.Session.SetString("username", user.Username);
                HttpContext.Session.SetString("token", token);
                HttpContext.Session.SetString("session_id", HttpContext.Session.Id);
                HttpContext.Session.SetString("role", user.Role); 

                Response.Cookies.Append("username", user.Username, new CookieOptions { Expires = DateTimeOffset.Now.AddMinutes(30), HttpOnly = true, Secure = true, SameSite = SameSiteMode.Strict });
                Response.Cookies.Append("token", token, new CookieOptions { Expires = DateTimeOffset.Now.AddMinutes(30), HttpOnly = true, Secure = true, SameSite = SameSiteMode.Strict });
                Response.Cookies.Append("session_id", HttpContext.Session.Id, new CookieOptions { Expires = DateTimeOffset.Now.AddMinutes(30), HttpOnly = true, Secure = true, SameSite = SameSiteMode.Strict });

                LoggerHelper.Log(_context, user.Username, "Login", "Success");

                if (user.Role == "Admin")
                    return RedirectToPage("/Admin/AdminDashboard");
                else
                    return RedirectToPage("/Instructor/InstructorDashboard");
            }

            LoggerHelper.Log(_context, Username, "Login", "Failed");

            ErrorMessage = "Invalid credentials or inactive account.";
            return Page();
        }
    }
}
