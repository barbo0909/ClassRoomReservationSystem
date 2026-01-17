using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;
using System.IO;

namespace ClassroomReservationSystem.Pages.Admin
{
    public class UserManagementModel : PageModel
    {
        private readonly IWebHostEnvironment _env;

        public UserManagementModel(IWebHostEnvironment env)
        {
            _env = env;
        }

        [BindProperty]
        public InputModel NewInstructor { get; set; } = new();

        [BindProperty]
        public string? UpdateUsername { get; set; }

        [BindProperty]
        public string? NewPassword { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? SearchTerm { get; set; }

        public List<JsonUser> Instructors { get; set; } = new();

        public class InputModel
        {
            public string Username { get; set; } = string.Empty;
            public string Password { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
        }

        public class JsonUser
        {
            public string Username { get; set; }
            public string Password { get; set; }
            public string Role { get; set; }
            public bool IsActive { get; set; }
            public DateTime CreatedAt { get; set; }
            public string Email { get; set; }
        }

        public async Task OnGetAsync()
        {
            string filePath = Path.Combine(_env.WebRootPath, "data", "users.json");

            if (System.IO.File.Exists(filePath))
            {
                var json = await System.IO.File.ReadAllTextAsync(filePath);
                var allUsers = JsonSerializer.Deserialize<List<JsonUser>>(json) ?? new();
                var filtered = allUsers.Where(u => u.Role == "Instructor");

                if (!string.IsNullOrEmpty(SearchTerm))
                    filtered = filtered.Where(u => u.Username.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase));

                Instructors = filtered.ToList();
            }
            else
            {
                Instructors = new List<JsonUser>();
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            string filePath = Path.Combine(_env.WebRootPath, "data", "users.json");

            var json = System.IO.File.Exists(filePath)
                ? await System.IO.File.ReadAllTextAsync(filePath)
                : "[]";

            var userList = JsonSerializer.Deserialize<List<JsonUser>>(json) ?? new();

            var newUser = new JsonUser
            {
                Username = NewInstructor.Username,
                Password = NewInstructor.Password,
                Role = "Instructor",
                IsActive = true,
                CreatedAt = DateTime.Now,
                Email = NewInstructor.Email
            };

            userList.Add(newUser);

            var updatedJson = JsonSerializer.Serialize(userList, new JsonSerializerOptions { WriteIndented = true });
            await System.IO.File.WriteAllTextAsync(filePath, updatedJson);

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDeleteAsync(string username)
        {
            string filePath = Path.Combine(_env.WebRootPath, "data", "users.json");

            var json = await System.IO.File.ReadAllTextAsync(filePath);
            var users = JsonSerializer.Deserialize<List<JsonUser>>(json) ?? new();

            var target = users.FirstOrDefault(u => u.Username == username);
            if (target != null)
            {
                users.Remove(target);
                var updatedJson = JsonSerializer.Serialize(users, new JsonSerializerOptions { WriteIndented = true });
                await System.IO.File.WriteAllTextAsync(filePath, updatedJson);
            }

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostUpdatePasswordAsync()
        {
            string filePath = Path.Combine(_env.WebRootPath, "data", "users.json");

            var json = await System.IO.File.ReadAllTextAsync(filePath);
            var users = JsonSerializer.Deserialize<List<JsonUser>>(json) ?? new();

            var user = users.FirstOrDefault(u => u.Username == UpdateUsername);
            if (user != null)
            {
                user.Password = NewPassword;
                var updatedJson = JsonSerializer.Serialize(users, new JsonSerializerOptions { WriteIndented = true });
                await System.IO.File.WriteAllTextAsync(filePath, updatedJson);
            }

            return RedirectToPage();
        }
    }
}
