using Microsoft.Win32;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using Share.Models;
using System.Windows;

namespace WPF.Services
{
    public static class PdfExporter
    {
        private const string FontFamily = "Lato";

        static PdfExporter()
        {
            QuestPDF.Settings.License = LicenseType.Community;
            QuestPDF.Settings.ThrowOnMissingFontFamilies = false;
        }

        public static void Export(string title, string[] headers, List<string[]> rows)
        {
            var save = new SaveFileDialog
            {
                Title = "Сохранить PDF",
                Filter = "PDF-файл (*.pdf)|*.pdf",
                FileName = $"{title}_{DateTime.Now:yyyy-MM-dd_HH-mm}.pdf"
            };
            if (save.ShowDialog() != true) return;

            try
            {
                Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        page.Size(PageSizes.A4.Landscape());
                        page.Margin(20);
                        page.DefaultTextStyle(t => t.FontSize(9).FontFamily(FontFamily));

                        page.Header().Column(col =>
                        {
                            col.Item().Text(title).FontSize(16).Bold().AlignCenter();
                            col.Item().Text($"Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm}")
                                .FontSize(9).AlignRight();
                            col.Item().PaddingTop(5).LineHorizontal(1);
                        });

                        page.Content().PaddingTop(10).Table(table =>
                        {
                            table.ColumnsDefinition(c =>
                            {
                                foreach (var _ in headers) c.RelativeColumn();
                            });

                            table.Header(h =>
                            {
                                foreach (var x in headers)
                                    h.Cell().Background(Colors.Grey.Lighten2)
                                        .Border(0.5f).BorderColor(Colors.Grey.Medium)
                                        .Padding(4).Text(x).Bold().FontSize(9);
                            });

                            foreach (var row in rows)
                                foreach (var cell in row)
                                    table.Cell().Border(0.5f).BorderColor(Colors.Grey.Lighten2)
                                        .Padding(4).Text(cell ?? "").FontSize(8);
                        });

                        page.Footer().AlignCenter().Text(t =>
                        {
                            t.Span("Стр. "); t.CurrentPageNumber(); t.Span(" из "); t.TotalPages();
                        });
                    });
                }).GeneratePdf(save.FileName);

                Logger.Info($"PDF сохранён: {save.FileName} (строк: {rows.Count})");
                MessageBox.Show($"PDF сохранён:\n{save.FileName}", "Экспорт",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                Logger.Error("Ошибка экспорта PDF", ex);
                MessageBox.Show($"Ошибка экспорта PDF: {ex.Message}", "Экспорт",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public static void ExportSchedule(
            string title,
            List<ScheduleCell> cells,
            string[] days,
            DateTime generatedAt)
        {
            var save = new SaveFileDialog
            {
                Title = "Сохранить расписание в PDF",
                Filter = "PDF-файл (*.pdf)|*.pdf",
                FileName = $"{(string.IsNullOrWhiteSpace(title) ? "Расписание" : title)}_{generatedAt:yyyy-MM-dd_HH-mm}.pdf"
            };
            if (save.ShowDialog() != true) return;

            try
            {
                var daysNorm = days.Length >= 6
                    ? days.Take(6).ToArray()
                    : new[] { "Понедельник", "Вторник", "Среда", "Четверг", "Пятница", "Суббота" };

                Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        page.Size(PageSizes.A4.Landscape());
                        page.Margin(12);
                        page.DefaultTextStyle(t => t.FontSize(7).FontFamily(FontFamily));

                        page.Header().Column(col =>
                        {
                            col.Item().Row(row =>
                            {
                                row.RelativeItem().Text(
                                    "УТВЕРЖДАЮ:\nЗам. директора по учебной работе\n____________________ А.Б. Федоров")
                                    .FontSize(7).LineHeight(1.15f);

                                row.RelativeItem().AlignCenter().Column(c =>
                                {
                                    c.Item().Text("РАСПИСАНИЕ").FontSize(15).Bold().AlignCenter();
                                    c.Item().Text($"учебных занятий на {generatedAt:dd.MM.yyyy}")
                                        .FontSize(10).AlignCenter();
                                    if (!string.IsNullOrWhiteSpace(title))
                                        c.Item().Text(title).FontSize(9).Italic().AlignCenter();
                                });

                                row.RelativeItem().AlignRight()
                                    .Text($"Дата составления: {generatedAt:dd.MM.yyyy}")
                                    .FontSize(7);
                            });
                            col.Item().PaddingTop(3).LineHorizontal(1);
                        });

                        page.Content().PaddingTop(4).Column(root =>
                        {
                            for (int d = 0; d < daysNorm.Length; d++)
                            {
                                int dayOfWeek = d + 1;
                                var dayCells = cells.Where(c => c.DayOfWeek == dayOfWeek).ToList();

                                root.Item().PaddingTop(4).Text($"{daysNorm[d]}").FontSize(10).Bold();

                                if (dayCells.Count == 0)
                                {
                                    root.Item().PaddingTop(2).Text("— занятий нет —")
                                        .FontSize(7).Italic();
                                    continue;
                                }

                                var courses = dayCells
                                    .Select(c => c.CourseName ?? "")
                                    .Where(x => !string.IsNullOrWhiteSpace(x))
                                    .Distinct().OrderBy(x => x).ToList();
                                if (courses.Count == 0) courses.Add("");

                                foreach (var course in courses)
                                {
                                    var courseCells = dayCells
                                        .Where(c => (c.CourseName ?? "") == course).ToList();
                                    if (courseCells.Count == 0) continue;

                                    if (!string.IsNullOrWhiteSpace(course))
                                        root.Item().PaddingTop(3).Text($"Курс {course}").FontSize(9).Bold();

                                    var groupsInCourse = courseCells.Select(c => c.GroupName)
                                        .Distinct().OrderBy(g => g).ToList();

                                    int maxPair = courseCells.Max(c => c.PairNumber);
                                    int pairsCount = Math.Max(7, maxPair);

                                    root.Item().PaddingTop(2).Table(t =>
                                    {
                                        t.ColumnsDefinition(c =>
                                        {
                                            c.RelativeColumn(0.55f);
                                            foreach (var _ in groupsInCourse) c.RelativeColumn(1.0f);
                                        });

                                        t.Header(h =>
                                        {
                                            h.Cell().Background(Colors.Grey.Lighten2)
                                                .Border(0.5f).BorderColor(Colors.Grey.Medium)
                                                .Padding(2).Text("№ пары").Bold().FontSize(6).AlignCenter();
                                            foreach (var g in groupsInCourse)
                                                h.Cell().Background(Colors.Grey.Lighten2)
                                                    .Border(0.5f).BorderColor(Colors.Grey.Medium)
                                                    .Padding(2).Text(g).Bold().FontSize(6).AlignCenter();
                                        });

                                        for (int pn = 1; pn <= pairsCount; pn++)
                                        {
                                            t.Cell().Border(0.5f).BorderColor(Colors.Grey.Medium)
                                                .Padding(2).Text(pn.ToString()).FontSize(7).AlignCenter();

                                            foreach (var g in groupsInCourse)
                                            {
                                                var cell = courseCells.FirstOrDefault(c =>
                                                    c.GroupName == g && c.PairNumber == pn);

                                                t.Cell().Border(0.5f).BorderColor(Colors.Grey.Lighten2)
                                                    .Padding(2).Column(col =>
                                                    {
                                                        if (cell == null)
                                                        {
                                                            col.Item().Text("").FontSize(6);
                                                            return;
                                                        }
                                                        col.Item().Text(cell.DisciplineName ?? "").FontSize(6).Bold();
                                                        col.Item().Text(cell.TeacherName ?? "").FontSize(6);
                                                        var roomLine = $"ауд. {cell.RoomNumber}" +
                                                            (cell.IsSubstitution ? " (ЗАМЕНА)" : "");
                                                        col.Item().Text(roomLine).FontSize(6);
                                                    });
                                            }
                                        }
                                    });
                                }
                            }
                        });

                        page.Footer().AlignCenter().Text(t =>
                        {
                            t.Span("Стр. "); t.CurrentPageNumber(); t.Span(" из "); t.TotalPages();
                        });
                    });
                }).GeneratePdf(save.FileName);

                Logger.Info($"PDF расписания сохранён: {save.FileName} (ячеек: {cells.Count})");
                MessageBox.Show($"PDF сохранён:\n{save.FileName}", "Экспорт",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                Logger.Error("Ошибка экспорта расписания в PDF", ex);
                MessageBox.Show($"Ошибка экспорта PDF: {ex.Message}", "Экспорт",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    public class ScheduleCell
    {
        public int DayOfWeek { get; set; }
        public string? CourseName { get; set; }
        public string GroupName { get; set; } = "";
        public int PairNumber { get; set; }
        public string? DisciplineName { get; set; }
        public string? TeacherName { get; set; }
        public string? RoomNumber { get; set; }
        public bool IsSubstitution { get; set; }
    }
}