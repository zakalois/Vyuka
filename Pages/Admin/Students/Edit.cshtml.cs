using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using Vyuka.Models;
using Vyuka.PDF;

namespace Vyuka.Pages.Admin.Students
{
    public class EditModel : PageModel
    {
        private readonly AppDbContext _context;

        public EditModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Student Student { get; set; }

        public List<SelectListItem> Subjects { get; set; }

        private async Task LoadSubjectsAsync()
        {
            Subjects = await _context.Subjects
                .Select(s => new SelectListItem
                {
                    Value = s.Id.ToString(),
                    Text = s.Name
                })
                .ToListAsync();
        }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Student = await _context.Students.FindAsync(id);

            if (Student == null)
                return RedirectToPage("/Admin/Students/Overview");

            await LoadSubjectsAsync();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            await LoadSubjectsAsync();

            if (!ModelState.IsValid)
                return Page();

            _context.Attach(Student).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return RedirectToPage("/Admin/Students/Overview");
        }

        //HANDLER PRO ARCHIV
        public async Task<IActionResult> OnGetArchiveReportAsync(int id)
        {
            var student = await _context.Students
                .Include(s => s.Subject)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (student == null)
                return NotFound();
            var payments = await _context.Payments
                .Where(p => p.StudentId == id)
                .ToListAsync();

            var lessons = await _context.Lessons
                .Where(l => l.StudentId == id)
                .ToListAsync();

            var plannedLessons = await _context.LessonPlans
                .Where(l => l.StudentId == id)
                .ToListAsync();

            var notes = await _context.Notes
                .Where(n => n.StudentId == id)
                .OrderByDescending(n => n.Created)
                .ToListAsync();

            var archive = new ArchiveDto
            {
                FirstName = student.FirstName ?? "",
                LastName = student.LastName ?? "",
                Email = student.Email ?? "",
                Phone = student.Phone ?? "",

                ParentFirstName = student.ParentFirstName ?? "",
                ParentLastName = student.ParentLastName ?? "",
                ParentEmail = student.ParentEmail ?? "",
                ParentPhone = student.ParentPhone ?? "",

                SubjectName = student.Subject?.Name ?? "",

                CreatedAt = student.CreatedAt,
                ArchivedAt = student.ArchivedAt,
                ArchiveReason = student.ArchiveReason ?? "",
                Note = student.Note ?? "",

                TotalHours = payments.Sum(p => (int)p.HoursPurchased),

                TaughtHours = lessons.Sum(l => (int)l.Hours),

                PlannedHours = plannedLessons.Sum(l =>
                    (int)((l.End - l.Start).TotalHours)),

                RemainingHours =
         payments.Sum(p => (int)p.HoursPurchased)
         - lessons.Sum(l => (int)l.Hours),

                PaymentCount = payments.Count,

                TotalPaid = payments.Sum(p => p.Amount),

                Lessons = lessons
         .OrderBy(l => l.Date)
         .Select((l, index) => new LessonDto
         {
             Order = index + 1,
             Date = l.Date,
             Start = l.Start,
             End = l.End,
             Hours = (int)l.Hours,
             Type = "Odučeno"
         })
         .ToList(),

                Payments = payments
         .OrderBy(p => p.Date)
         .Select(p => new PaymentDto
         {
             Date = p.Date,
             Amount = p.Amount,
             HoursPurchased = p.HoursPurchased,
             Note = p.Note ?? ""
         })
         .ToList(),

                Notes = notes
         .Select(n => new StudentNoteDto
         {
             Created = n.Created,
             CreatedBy = n.CreatedBy ?? "",
             Text = n.Text ?? ""
         })
         .ToList()
            };

            var document = new ArchiveReportDocument
            {
                Data = archive
            };

            var pdf = document.GeneratePdf();

            return File(
                pdf,
                "application/pdf",
                $"Archiv_{student.LastName}_{student.FirstName}.pdf");
        }
    }
}