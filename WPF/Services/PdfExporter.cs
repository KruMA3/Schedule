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

        public static void ExportSchedule(
            string title,
            List<Sectors> sectors,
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
                        page.DefaultTextStyle(t => t.FontSize(9).FontFamily(FontFamily));

                        page.Header().Column(col =>
                        {
                            col.Item().Text(title).FontSize(16).Bold().AlignCenter();
                            col.Item().Text("ПАТ им. А.Д. Швецова").FontSize(10).AlignCenter();
                            col.Item().Text($"Сформировано: {generatedAt:dd.MM.yyyy HH:mm}")
                                .FontSize(8).AlignRight();
                            col.Item().PaddingTop(6).LineHorizontal(1);
                        });

                        page.Content().PaddingTop(8).Column(root =>
                        {
                            root.Item().Text("Расписание звонков").FontSize(12).Bold().AlignCenter();

                            var sectorNames = sectors
                                .Select(s => s.SectorName)
                                .Where(n => !string.IsNullOrWhiteSpace(n))
                                .Distinct()
                                .ToList();

                            var pairNumbers = sectors
                                .Select(NumberOfPair)
                                .Distinct()
                                .OrderBy(n => n)
                                .ToList();

                            root.Item().PaddingTop(4).Table(t =>
                            {
                                t.ColumnsDefinition(c =>
                                {
                                    c.RelativeColumn(1);
                                    foreach (var _ in sectorNames) c.RelativeColumn(1);
                                });

                                t.Header(h =>
                                {
                                    h.Cell().Background(Colors.Grey.Lighten2)
                                        .Border(0.5f).BorderColor(Colors.Grey.Medium)
                                        .Padding(3).Text("Пара").Bold().FontSize(9);
                                    foreach (var sn in sectorNames)
                                        h.Cell().Background(Colors.Grey.Lighten2)
                                            .Border(0.5f).BorderColor(Colors.Grey.Medium)
                                            .Padding(3).Text(sn).Bold().FontSize(9);
                                });

                                foreach (var pn in pairNumbers)
                                {
                                    t.Cell().Border(0.5f).BorderColor(Colors.Grey.Lighten2)
                                        .Padding(3).Text($"{pn} пара").FontSize(9);

                                    foreach (var sn in sectorNames)
                                    {
                                        var sec = sectors.FirstOrDefault(s =>
                                            s.SectorName == sn && NumberOfPair(s) == pn);
                                        var text = sec != null
                                            ? $"{sec.StartTime:hh\\:mm}–{sec.EndTime:hh\\:mm}"
                                            : "";
                                        t.Cell().Border(0.5f).BorderColor(Colors.Grey.Lighten2)
                                            .Padding(3).Text(text).FontSize(9);
                                    }
                                }
                            });

                            root.Item().PaddingTop(10).LineHorizontal(1);

                            // --- 2. Расписание занятий (Пара × День) ---
                            root.Item().PaddingTop(6).Text("Расписание занятий").FontSize(12).Bold().AlignCenter();

                            root.Item().PaddingTop(4).Table(t =>
                            {
                                t.ColumnsDefinition(c =>
                                {
                                    c.RelativeColumn(1.2f);
                                    foreach (var _ in days) c.RelativeColumn(1.4f);
                                });

                                t.Header(h =>
                                {
                                    h.Cell().Background(Colors.Grey.Lighten2)
                                        .Border(0.5f).BorderColor(Colors.Grey.Medium)
                                        .Padding(3).Text("Пара").Bold().FontSize(9);
                                    foreach (var d in days)
                                        h.Cell().Background(Colors.Grey.Lighten2)
                                            .Border(0.5f).BorderColor(Colors.Grey.Medium)
                                            .Padding(3).Text(d).Bold().FontSize(9);
                                });

                                foreach (var pn in pairNumbers)
                                {
                                    var anySector = sectors.FirstOrDefault(s => NumberOfPair(s) == pn);
                                    t.Cell().Border(0.5f).BorderColor(Colors.Grey.Lighten2)
                                        .Padding(3).Column(col =>
                                        {
                                            col.Item().Text($"{pn} пара").Bold().FontSize(8);
                                            if (anySector != null)
                                                col.Item().Text(
                                                    $"{anySector.StartTime:hh\\:mm}–{anySector.EndTime:hh\\:mm}")
                                                    .FontSize(7);
                                        });

                                    foreach (var d in days)
                                    {
                                        var cell = cells.FirstOrDefault(c =>
                                            c.PairNumber == pn && c.DayName == d);
                                        t.Cell().Border(0.5f).BorderColor(Colors.Grey.Lighten2)
                                            .Padding(3).Text(cell != null ? cell.GroupsText : "").FontSize(7);
                                    }
                                }
                            });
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

        private static int NumberOfPair(Sectors sec)
        {
            var digits = new string(sec.Name.Where(char.IsDigit).ToArray());
            return int.TryParse(digits, out var n) ? n : 1;
        }
    }

    public class ScheduleCell
    {
        public int PairNumber { get; set; }
        public string DayName { get; set; } = "";
        public string GroupsText { get; set; } = "";
    }
}