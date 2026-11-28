using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Vyuka.PDF
{
    public class ArchiveReportDocument : IDocument
    {
        public ArchiveDto Data { get; set; } = new();

        public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

        public DocumentSettings GetSettings() => DocumentSettings.Default;

        public void Compose(IDocumentContainer container)
        {
            container.Page(page =>
            {
                page.Margin(40);

                page.Header().Element(ComposeHeader);

                page.Content().Element(ComposeContent);

                page.Footer()
                    .AlignCenter()
                    .Text($"Archiv studenta vytvořen {DateTime.Now:dd.MM.yyyy}")
                    .FontSize(10)
                    .FontColor("#7F8C8D");
            });
        }

        private void ComposeHeader(IContainer container)
        {
            container.Row(row =>
            {
                row.ConstantColumn(80)
                    .Image("wwwroot/images/logo.jpg");

                row.RelativeColumn()
                    .AlignCenter()
                    .Column(col =>
                    {
                        col.Item().Text("Ing. Alois Žák")
                            .FontSize(20)
                            .FontColor("#2980B9")
                            .Bold();

                        //col.Item().Text("");//

                        col.Item()
                        .PaddingTop(10)
                        .Text($"ARCHIV STUDENTA – {Data.LastName} {Data.FirstName}")
                           .FontSize(18)
                           .FontColor("#2980B9")
                           .Bold();
                        /*col.Item()
                        .PaddingTop(10)
                        .Text("PŘEHLED KONTAKTŮ, HODIN A PLATEB")
                        .FontSize(14)
                        .FontColor("#2980B9")
                        .Bold();
                        */
                    });
            });
        }

        private void ComposeContent(IContainer container)
        {
            container.Column(col =>
            {
                ComposeSummarySection(col);

                col.Item().PaddingTop(20);

                ComposeStudentSection(col);

                if (Data.Lessons.Any())
                {
                    col.Item().PageBreak();
                    ComposeLessonsTable(col);
                }

                if (Data.Payments.Any())
                {
                    col.Item().PageBreak();
                    ComposePaymentsTable(col);
                }

                if (Data.Notes.Any())
                {
                    col.Item().PageBreak();
                    ComposeNotesSection(col);
                }
            });
        }

        private void ComposeStudentSection(ColumnDescriptor col)
        {
            col.Item()
                .PaddingTop(25)
                .Text("PŘEHLED KONTAKTŮ")
                .FontSize(16)
                .FontColor("#2980B9")
                .Bold();

            col.Item().PaddingTop(10);

            col.Item().Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.RelativeColumn();
                    columns.RelativeColumn();
                    columns.RelativeColumn();
                });

                table.Header(header =>
                {
                    header.Cell()
                        .Background("#2980B9")
                        .Padding(5)
                        .Text("Údaj")
                        .FontColor("#FFFFFF")
                        .Bold();

                    header.Cell()
                        .Background("#2980B9")
                        .Padding(5)
                        .Text("Student")
                        .FontColor("#FFFFFF")
                        .Bold();

                    header.Cell()
                        .Background("#2980B9")
                        .Padding(5)
                        .Text("Rodič")
                        .FontColor("#FFFFFF")
                        .Bold();
                });

                table.Cell().Padding(5).Text("Jméno");
                table.Cell().Padding(5)
                    .Text($"{Data.FirstName} {Data.LastName}");
                table.Cell().Padding(5)
                    .Text($"{Data.ParentFirstName} {Data.ParentLastName}");

                table.Cell().Padding(5).Text("Email");
                table.Cell().Padding(5)
                    .Text(Data.Email ?? "");
                table.Cell().Padding(5)
                    .Text(Data.ParentEmail ?? "");

                table.Cell().Padding(5).Text("Telefon");
                table.Cell().Padding(5)
                    .Text(Data.Phone ?? "");
                table.Cell().Padding(5)
                    .Text(Data.ParentPhone ?? "");
                table.Cell().Padding(5).Text("Předmět");
                table.Cell().Padding(5).Text(Data.SubjectName);
                table.Cell().Padding(5).Text("");
            });

            col.Item().PaddingTop(20);

            col.Item()
                .Text("PŘEHLED ARCHIVACE")
                .FontSize(16)
                .FontColor("#2980B9")
                .Bold();

            col.Item().PaddingTop(10);

            col.Item().Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.RelativeColumn();
                    columns.RelativeColumn(2);
                });

                table.Header(header =>
                {
                    header.Cell()
                        .Background("#2980B9")
                        .Padding(5)
                        .Text("Položka")
                        .FontColor("#FFFFFF")
                        .Bold();

                    header.Cell()
                        .Background("#2980B9")
                        .Padding(5)
                        .Text("Hodnota")
                        .FontColor("#FFFFFF")
                        .Bold();
                });

                table.Cell().Padding(5).Text("Vytvořen");
                table.Cell().Padding(5)
                    .Text($"{Data.CreatedAt:dd.MM.yyyy}");

                table.Cell().Padding(5).Text("Archivován");
                table.Cell().Padding(5)
                    .Text(Data.ArchivedAt.HasValue
                        ? Data.ArchivedAt.Value.ToString("dd.MM.yyyy")
                        : "-");

                table.Cell().Padding(5).Text("Důvod");
                table.Cell().Padding(5)
                    .Text(string.IsNullOrWhiteSpace(Data.ArchiveReason)
                        ? "-"
                        : Data.ArchiveReason);
            });

            if (!string.IsNullOrWhiteSpace(Data.Note))
            {
                col.Item().PaddingTop(20);

                col.Item()
                    .PaddingTop(25)
                    .Text("PŘEHLED POZNÁMEK")
                    .FontSize(16)
                    .FontColor("#2980B9")
                    .Bold();

                col.Item()
                    .PaddingTop(5)
                    .Border(1)
                    .BorderColor("#DDDDDD")
                    .Padding(10)
                    .Text(Data.Note);
            }
        }

        private void ComposePaymentsTable(ColumnDescriptor col)
        {
            if (!Data.Payments.Any())
                return;

            col.Item()
                 //.AlignCenter()//
                .PaddingTop(25)
                .Text("PŘEHLED PLATEB")
                .FontSize(16)
                .FontColor("#2980B9")
                .Bold();

            col.Item().PaddingTop(10);

            col.Item().Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.RelativeColumn();
                    columns.RelativeColumn();
                    columns.RelativeColumn();
                    columns.RelativeColumn();
                    columns.RelativeColumn();
                });

                table.Header(header =>
                {
                    header.Cell().Background("#2980B9").AlignCenter().Padding(5)
                        .Text("Číslo").FontColor("#FFFFFF").Bold();

                    header.Cell().Background("#2980B9").AlignCenter().Padding(5)
                        .Text("Datum").FontColor("#FFFFFF").Bold();

                    header.Cell().Background("#2980B9").AlignCenter().Padding(5)
                        .Text("Částka").FontColor("#FFFFFF").Bold();

                    header.Cell().Background("#2980B9").AlignCenter().Padding(5)
                        .Text("Hodiny").FontColor("#FFFFFF").Bold();

                    header.Cell().Background("#2980B9").AlignCenter().Padding(5)
                        .Text("Poznámka").FontColor("#FFFFFF").Bold();
                });

                int index = 0;

                foreach (var p in Data.Payments)
                {
                    var bg = (index % 2 == 1)
                        ? "#DDDDDD"
                        : "#FFFFFF";

                    table.Cell().Background(bg).AlignCenter().Padding(5)
                        .Text((index + 1).ToString());

                    table.Cell().Background(bg).AlignCenter().Padding(5)
                        .Text(p.Date.ToString("dd.MM.yyyy"));

                    table.Cell().Background(bg).AlignCenter().Padding(5)
                        .Text($"{p.Amount:N0} Kč");

                    table.Cell().Background(bg).AlignCenter().Padding(5)
                        .Text($"{(int)p.HoursPurchased} h");

                    table.Cell().Background(bg).AlignCenter().Padding(5)
                        .Text(p.Note ?? "");

                    index++;
                }
            });
        }
        private void ComposeLessonsTable(ColumnDescriptor col)
        {
            col.Item()
                //.AlignCenter()//
                .PaddingTop(25)
                .Text("PŘEHLED HODIN")
                .FontSize(16)
                .FontColor("#2980B9")
                .Bold();

            col.Item().PaddingTop(10);

            if (!Data.Lessons.Any())
                return;
                       
            col.Item().Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.RelativeColumn(); // Číslo
                    columns.RelativeColumn(); // Datum
                    columns.RelativeColumn(); // Od
                    columns.RelativeColumn(); // Do
                    columns.RelativeColumn(); // Hodiny
                    columns.RelativeColumn(); // Stav
                });

                table.Header(header =>
                {
                    header.Cell().Background("#2980B9").AlignCenter().Padding(5)
                        .Text("Číslo").FontColor("#FFFFFF").Bold();

                    header.Cell().Background("#2980B9").AlignCenter().Padding(5)
                        .Text("Datum").FontColor("#FFFFFF").Bold();

                    header.Cell().Background("#2980B9").AlignCenter().Padding(5)
                        .Text("Od").FontColor("#FFFFFF").Bold();

                    header.Cell().Background("#2980B9").AlignCenter().Padding(5)
                        .Text("Do").FontColor("#FFFFFF").Bold();

                    header.Cell().Background("#2980B9").AlignCenter().Padding(5)
                        .Text("Hodiny").FontColor("#FFFFFF").Bold();

                    header.Cell().Background("#2980B9").AlignCenter().Padding(5)
                        .Text("Stav").FontColor("#FFFFFF").Bold();
                });

                var lastPlanned = Data.Lessons
                    .Where(l => l.Type == "Plánováno")
                    .OrderByDescending(l => l.Date)
                    .ThenByDescending(l => l.Start)
                    .FirstOrDefault();

                int index = 0;

                foreach (var l in Data.Lessons)
                {
                    var bg = (index % 2 == 1)
                        ? "#DDDDDD"
                        : "#FFFFFF";

                    if (lastPlanned != null &&
                        l.Order == lastPlanned.Order)
                    {
                        bg = "#FFF3CD";
                    }

                    table.Cell().Background(bg).AlignCenter().Padding(5)
                        .Text(l.Order.ToString());

                    table.Cell().Background(bg).AlignCenter().Padding(5)
                        .Text(l.Date.ToString("dd.MM.yyyy"));

                    table.Cell().Background(bg).AlignCenter().Padding(5)
                        .Text(l.Start.ToString(@"hh\:mm"));

                    table.Cell().Background(bg).AlignCenter().Padding(5)
                        .Text(l.End.ToString(@"hh\:mm"));

                    table.Cell().Background(bg).AlignCenter().Padding(5)
                        .Text($"{l.Hours}");

                    table.Cell().Background(bg).AlignCenter().Padding(5)
                        .Text(l.Type);

                    index++;
                }
            });
        }
        private void ComposeSummarySection(ColumnDescriptor col)
        {
            col.Item()
                .PaddingTop(15)
                .Background("#ECF0F1")
                .Padding(15)
                .Row(row =>
                {
                    row.RelativeColumn()
                        .AlignCenter()
                        .Column(c =>
                        {
                            c.Item()
                                .Text("PŘEDPLACENO")
                                .FontColor("#2980B9")
                                .Bold();

                            c.Item()
                                 .AlignCenter()
                                 .Text($"{Data.TotalHours}")
                                 .FontSize(18)
                                 .Bold();
                        });

                    row.RelativeColumn()
                        .AlignCenter()
                        .Column(c =>
                        {
                            c.Item()
                                .Text("ODUČENO")
                                .FontColor("#27AE60")
                                .Bold();

                            c.Item()
                                .AlignCenter()
                                .Text($"{Data.TaughtHours}")
                                .FontSize(18)
                                .Bold();
                        });

                    row.RelativeColumn()
                        .AlignCenter()
                        .Column(c =>
                        {
                            c.Item()
                                .Text("PLÁNOVÁNO")
                                .FontColor("#F39C12")
                                .Bold();

                            c.Item()
                                .AlignCenter()
                                .Text($"{Data.PlannedHours}")
                                .FontSize(18)
                                .Bold();
                        });

                    row.RelativeColumn()
                        .AlignCenter()
                        .Column(c =>
                        {
                            c.Item()
                                .Text("ZBÝVÁ")
                                .FontColor("#C0392B")
                                .Bold();

                            c.Item()
                                .AlignCenter()
                                .Text($"{Data.RemainingHours}")
                                .FontSize(18)
                                .Bold();
                        });
                    col.Item()
                            .PaddingTop(8)
                             .AlignCenter()
                             .Text("UVEDENÉ HODNOTY JSOU V HODINÁCH")
                             .FontSize(10)
                             .Italic()
                             .FontColor("#7F8C8D");
                });

            col.Item()
                .PaddingTop(10)
                .Background("#F8F9FA")
                .Padding(10)
                .Row(row =>
                {
                    row.RelativeColumn()
                        .AlignCenter()
                        .Column(c =>
                        {
                            c.Item()
                                .Text("CELKOVÝ POČET PLATEB")
                                .FontColor("#34495E")
                                .Bold();

                            c.Item()
                                .AlignCenter()
                                .Text($"{Data.PaymentCount}")
                                .FontSize(18)
                                .Bold();
                        });

                    row.RelativeColumn()
                        .AlignCenter()
                        .Column(c =>
                        {
                            c.Item()
                                .Text("ZAPLACENO CELKEM Kč")
                                .FontColor("#34495E")
                                .Bold();

                            c.Item()
                                .AlignCenter()
                                .Text($"{Data.TotalPaid:N0} ")
                                .FontSize(16)
                                .Bold();
                        });
                });
        }

        private void ComposeNotesSection(ColumnDescriptor col)
        {
            if (!Data.Notes.Any())
                return;

            col.Item()
                .Text("PŘEHLED POZNÁMEK")
                .AlignCenter()
                .FontSize(18)
                .Bold();

            col.Item().PaddingTop(10);

            foreach (var note in Data.Notes.OrderByDescending(x => x.Created))
            {
                col.Item()
                    .PaddingBottom(10)
                    .Border(1)
                    .BorderColor("#D6DBDF")
                    .Background("#F8F9FA")
                    .Padding(10)
                    .Column(noteCol =>
                    {
                        noteCol.Item()
                            .Text($"{note.Created:dd.MM.yyyy} | {note.CreatedBy}")
                            .FontColor("#2980B9")
                            .Bold();

                        noteCol.Item()
                            .PaddingTop(5)
                            .Text(note.Text);
                    });
            }
        }
    }
}
