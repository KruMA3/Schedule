using Microsoft.Win32;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.Windows;

namespace WPF.Services
{
    public static class PdfExporter
    {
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
                        page.DefaultTextStyle(t => t.FontSize(9).FontFamily("Arial"));

                        page.Header().Column(col =>
                        {
                            col.Item().Text(title).FontSize(16).Bold().AlignCenter();
                            col.Item().Text($"Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm}")
                                .FontSize(9).AlignRight();
                            col.Item().PaddingTop(5).LineHorizontal(1);
                        });

                        page.Content().PaddingTop(10).Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                foreach (var _ in headers) columns.RelativeColumn();
                            });

                            table.Header(header =>
                            {
                                foreach (var h in headers)
                                {
                                    header.Cell()
                                        .Background(Colors.Grey.Lighten2)
                                        .Border(0.5f).BorderColor(Colors.Grey.Medium)
                                        .Padding(4).Text(h).Bold().FontSize(9);
                                }
                            });

                            foreach (var row in rows)
                            {
                                foreach (var cell in row)
                                {
                                    table.Cell()
                                        .Border(0.5f).BorderColor(Colors.Grey.Lighten2)
                                        .Padding(4).Text(cell ?? "").FontSize(8);
                                }
                            }
                        });

                        page.Footer().AlignCenter().Text(t =>
                        {
                            t.Span("Стр. ");
                            t.CurrentPageNumber();
                            t.Span(" из ");
                            t.TotalPages();
                        });
                    });
                }).GeneratePdf(save.FileName);

                MessageBox.Show($"PDF сохранён:\n{save.FileName}", "Экспорт",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка экспорта PDF: {ex.Message}", "Экспорт",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}