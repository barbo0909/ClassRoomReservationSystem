using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ClassroomReservationSystem.Data;
using ClassroomReservationSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace ClassroomReservationSystem.Pages.Admin
{
    public class TermManagementModel : PageModel
    {
        private readonly SchoolDbContext _context;

        public TermManagementModel(SchoolDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public AcademicTerm NewTerm { get; set; } = new();

        public List<AcademicTerm> Terms { get; set; } = new();

        public void OnGet()
        {
            Terms = _context.AcademicTerms.OrderByDescending(t => t.CreatedAt).ToList();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            NewTerm.CreatedAt = DateTime.Now;
            _context.AcademicTerms.Add(NewTerm);
            await _context.SaveChangesAsync();

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostActivateAsync(int id)
        {
            var termToActivate = await _context.AcademicTerms.FindAsync(id);
            if (termToActivate == null)
                return NotFound();

            var allTerms = await _context.AcademicTerms.ToListAsync();
            foreach (var term in allTerms)
            {
                term.IsActive = false;
            }

            termToActivate.IsActive = true;
            await _context.SaveChangesAsync();

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            var term = await _context.AcademicTerms
                .Include(t => t.Reservations)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (term == null)
                return NotFound();

            _context.AcademicTerms.Remove(term);
            await _context.SaveChangesAsync();

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostEditAsync(int id, string newName)
        {
            var term = await _context.AcademicTerms.FindAsync(id);
            if (term == null)
                return NotFound();

            term.TermName = newName;
            await _context.SaveChangesAsync();

            return RedirectToPage();
        }
    }
}
