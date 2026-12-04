using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Vyuka.Models;

namespace Vyuka.Pages.Admin.Students
{
    public class DeleteModel : PageModel
    {
        private readonly AppDbContext _context;
        private readonly UserManager<AppUser> _userManager;

        public DeleteModel(
            AppDbContext context,
            UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [BindProperty]
        public Student Student { get; set; }

        public int LessonsCount { get; set; }
        public int LessonPlansCount { get; set; }
        public int PaymentsCount { get; set; }
        public int NotesCount { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Student = await _context.Students
                .FirstOrDefaultAsync(s => s.Id == id);

            if (Student == null)
                return NotFound();

            LessonsCount =
                await _context.Lessons
                    .CountAsync(x => x.StudentId == id);

            LessonPlansCount =
                await _context.LessonPlans
                    .CountAsync(x => x.StudentId == id);

            PaymentsCount =
                await _context.Payments
                    .CountAsync(x => x.StudentId == id);

            NotesCount =
                await _context.Notes
                    .CountAsync(x => x.StudentId == id);

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var student = await _context.Students
                .FirstOrDefaultAsync(s => s.Id == Student.Id);

            if (student == null)
                return NotFound();

            _context.EmailLogs.RemoveRange(
                _context.EmailLogs.Where(x => x.StudentId == student.Id));

            _context.Notes.RemoveRange(
                _context.Notes.Where(x => x.StudentId == student.Id));

            _context.Payments.RemoveRange(
                _context.Payments.Where(x => x.StudentId == student.Id));

            _context.StudentSubjects.RemoveRange(
                _context.StudentSubjects.Where(x => x.StudentId == student.Id));

            _context.LessonPlans.RemoveRange(
                _context.LessonPlans.Where(x => x.StudentId == student.Id));

            _context.Lessons.RemoveRange(
                _context.Lessons.Where(x => x.StudentId == student.Id));

            if (!string.IsNullOrEmpty(student.UserId))
            {
                var user = await _userManager.FindByIdAsync(student.UserId);

                if (user != null)
                {
                    await _userManager.DeleteAsync(user);
                }
            }

            _context.Students.Remove(student);

            await _context.SaveChangesAsync();

            return RedirectToPage("ArchiveList");
        }
    }
}