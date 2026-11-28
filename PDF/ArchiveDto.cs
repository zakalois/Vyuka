using System;
using System.Collections.Generic;
using System.Text;
using Vyuka.Models;

namespace Vyuka.PDF
{
    public class ArchiveDto
    {
        // Student
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string Email { get; set; } = "";
        public string Phone { get; set; } = "";

        public string SubjectName { get; set; } = "";

        // Rodič
        public string ParentFirstName { get; set; } = "";
        public string ParentLastName { get; set; } = "";
        public string ParentEmail { get; set; } = "";
        public string ParentPhone { get; set; } = "";

        // Archivace
        public DateTime CreatedAt { get; set; }
        public DateTime? ArchivedAt { get; set; }
        public string ArchiveReason { get; set; } = "";

        // Poznámka studenta
        public string Note { get; set; } = "";

        // Souhrn hodin
        public int TotalHours { get; set; }
        public int TaughtHours { get; set; }
        public int PlannedHours { get; set; }
        public int RemainingHours { get; set; }

        // Souhrn plateb
        public int PaymentCount { get; set; }
        public decimal TotalPaid { get; set; }

        // Detaily
        public List<LessonDto> Lessons { get; set; } = new();
        public List<PaymentDto> Payments { get; set; } = new();

        // Historie poznámek
        public List<StudentNoteDto> Notes { get; set; } = new();
    }

    public class StudentNoteDto
    {
        public DateTime Created { get; set; }

        public string CreatedBy { get; set; } = "";

        public string Text { get; set; } = "";
    }

}