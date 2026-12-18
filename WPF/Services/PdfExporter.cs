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

        /// <summary>
        /// Экспорт расписания/замен в виде таблицы «Пара × Группа»,
        /// группы сгруппированы по курсам (как лист ПАТ).
        /// </summary>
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
                FileName = $"Расписание_{generatedAt:yyyy-MM-dd_HH-mm}.pdf"
            };
            if (save.ShowDialog() != true) return;

            try
            {
                Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        page.Size(PageSizes.A4.Landscape());
                        page.Margin(15);
                        page.DefaultTextStyle(t => t.FontSize(8).FontFamily(FontFamily));

                        page.Header().Column(col =>
                        {
                            col.Item().Row(row =>
                            {
                                row.RelativeItem().Text("УТВЕРЖДАЮ:\nЗам. директора по учебной работе\n____________________ А.Б. Федоров")
                                    .FontSize(8).LineHeight(1.2f);
                                row.RelativeItem().AlignCenter().Column(c =>
                                {
                                    c.Item().Text("РАСПИСАНИЕ").FontSize(16).Bold().AlignCenter();
                                    c.Item().Text($"учебных занятий на {generatedAt:dd.MM.yyyy}")
                                        .FontSize(11).AlignCenter();
                                    c.Item().Text(title).FontSize(10).Italic().AlignCenter();
                                });
                                row.RelativeItem().AlignRight()
                                    .Text($"Дата составления: {generatedAt:dd.MM.yyyy}")
                                    .FontSize(8);
                            });
                            col.Item().PaddingTop(4).LineHorizontal(1);
                        });

                        page.Content().PaddingTop(6).Column(root =>
                        {
                            var courses = cells
                                .Where(c => !string.IsNullOrWhiteSpace(c.CourseName))
                                .Select(c => c.CourseName!)
                                .Distinct()
                                .OrderBy(c => c)
                                .ToList();

                            foreach (var course in courses)
                            {
                                var courseCells = cells
                                    .Where(c => c.CourseName == course)
                                    .ToList();

                                if (courseCells.Count == 0) continue;

                                root.Item().PaddingTop(6).Text($"Курс {course}")
                                    .FontSize(11).Bold();

                                var groupsInCourse = courseCells
                                    .Select(c => c.GroupName)
                                    .Distinct()
                                    .OrderBy(g => g)
                                    .ToList();

                                var pairNumbers = courseCells
                                    .Select(c => c.PairNumber)
                                    .Distinct()
                                    .OrderBy(n => n)
                                    .ToList();

                                root.Item().PaddingTop(2).Table(t =>
                                {
                                    t.ColumnsDefinition(c =>
                                    {
                                        c.RelativeColumn(0.6f);
                                        foreach (var _ in groupsInCourse)
                                            c.RelativeColumn(1.0f);
                                    });

                                    t.Header(h =>
                                    {
                                        h.Cell().Background(Colors.Grey.Lighten2)
                                            .Border(0.5f).BorderColor(Colors.Grey.Medium)
                                            .Padding(2).Text("№ пары").Bold().FontSize(7).AlignCenter();
                                        foreach (var g in groupsInCourse)
                                            h.Cell().Background(Colors.Grey.Lighten2)
                                                .Border(0.5f).BorderColor(Colors.Grey.Medium)
                                                .Padding(2).Text(g).Bold().FontSize(7).AlignCenter();
                                    });

                                    foreach (var pn in pairNumbers)
                                    {
                                        t.Cell().Border(0.5f).BorderColor(Colors.Grey.Medium)
                                            .Padding(2).Text(pn.ToString()).FontSize(8).AlignCenter();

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

                                                    col.Item().Text(cell.DisciplineName ?? "")
                                                        .FontSize(6).Bold();
                                                    col.Item().Text(cell.TeacherName ?? "")
                                                        .FontSize(6);
                                                    var roomLine = $"ауд. {cell.RoomNumber}" +
                                                        (cell.IsSubstitution ? " (ЗАМЕНА)" : "");
                                                    col.Item().Text(roomLine).FontSize(6);
                                                });
                                        }
                                    }
                                });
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

    /// <summary>
    /// Ячейка для PDF: одна пара у одной группы.
    /// </summary>
    public class ScheduleCell
    {
        public string? CourseName { get; set; }
        public string GroupName { get; set; } = "";
        public int PairNumber { get; set; }
        public string? DisciplineName { get; set; }
        public string? TeacherName { get; set; }
        public string? RoomNumber { get; set; }
        public bool IsSubstitution { get; set; }
    }
}