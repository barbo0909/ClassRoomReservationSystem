using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ClassroomReservationSystem.Data;
using ClassroomReservationSystem.Models;
using System.Collections.Generic;
using System.Linq;

namespace ClassroomReservationSystem.Pages.Admin
{
    public class AdminDashboardModel : PageModel
    {
        private readonly SchoolDbContext _context;

        public AdminDashboardModel(SchoolDbContext context)
        {
            _context = context;
        }

        public List<string> AllClassNames { get; set; } = new();

        public IActionResult OnGet()
        {
            var username = HttpContext.Session.GetString("username");
            var role = HttpContext.Session.GetString("role");

            if (string.IsNullOrEmpty(username) || role != "Admin")
                return RedirectToPage("/Account/Login");

          AllClassNames = _context.Classes
    .Select(c => c.ClassName) 
    .Distinct()
    .OrderBy(name => name)
    .ToList();

            return Page();
        }
    }
}
