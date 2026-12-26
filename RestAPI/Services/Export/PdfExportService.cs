
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using RestAPI.Models.Export;
using Share.Enum;
using Share.Models;

namespace RestAPI.Services.Export
{
    /// <summary>
    /// Сервис формирования PDF-файла с расписанием занятий.
    /// </summary>
    public class PdfExportService
    {
        /// <summary>
        /// Формирует PDF-файл с основным расписанием занятий.
        /// </summary>
        public byte[] ExportSchedule(
            string title,
            List<ScheduleCell> cells,
            List<Group> allGroups)
        {
            ArgumentNullException.ThrowIfNull(cells);
            ArgumentNullException.ThrowIfNull(allGroups);

            if (string.IsNullOrWhiteSpace(title))
                title = "Расписание занятий";

            // Получаем все учебные группы из базы данных.
            var groups = allGroups
                .GroupBy(group => group.Id)
                .Select(group => group.First())
                .Select(group => new
                {
                    GroupId = group.Id,
                    GroupName = group.Name
                })
                .OrderBy(
                    group => group.GroupName,
                    StringComparer.CurrentCultureIgnoreCase)
                .ToList();

            // Учебные дни: понедельник - суббота.
            var days = Enumerable.Range(1, 6).ToList();

            // Все номера пар, которые должны отображаться в PDF.
            var pairNumbers = Enumerable.Range(1, 6).ToList();

            var document = Document.Create(document =>
            {
                document.Page(page =>
                {
                    page.Size(PageSizes.A2.Landscape());
                    page.Margin(15);

                    page.DefaultTextStyle(style => style.FontSize(8));

                    // Заголовок документа.
                    page.Header().Column(header =>
                    {
                        header.Spacing(3);

                        header.Item()
                            .AlignCenter()
                            .Text(title)
                            .FontSize(16)
                            .Bold();

                        header.Item()
                            .AlignRight()
                            .Text($"Сформировано: {DateTime.Now:dd.MM.yyyy HH:mm:ss}")
                            .FontSize(7);
                    });

                    if (groups.Count == 0)
                    {
                        page.Content()
                            .AlignCenter()
                            .AlignMiddle()
                            .Text("В базе данных нет учебных групп.");
                    }
                    else
                    {
                        page.Content()
                            .PaddingTop(8)
                            .Table(table =>
                            {
                                // Определяем столбцы таблицы.
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.ConstantColumn(72);
                                    columns.ConstantColumn(35);

                                    foreach (var group in groups)
                                    {
                                        columns.RelativeColumn();
                                    }
                                });

                                // Заголовок таблицы.
                                table.Header(header =>
                                {
                                    header.Cell()
                                        .Element(HeaderCellStyle)
                                        .Text("День")
                                        .Bold();

                                    header.Cell()
                                        .Element(HeaderCellStyle)
                                        .Text("Пара")
                                        .Bold();

                                    foreach (var group in groups)
                                    {
                                        header.Cell()
                                            .Element(HeaderCellStyle)
                                            .Text(group.GroupName)
                                            .Bold();
                                    }
                                });

                                // Формируем строки по всем дням недели.
                                foreach (var day in days)
                                {
                                    // Ячейка дня объединяется по количеству всех пар.
                                    table.Cell()
                                        .RowSpan((uint)pairNumbers.Count)
                                        .Element(DayCellStyle)
                                        .Text(GetDayName(day))
                                        .Bold();

                                    // Последовательно выводим все номера пар.
                                    foreach (var pairNumber in pairNumbers)
                                    {
                                        table.Cell()
                                            .Element(PairCellStyle)
                                            .Text(pairNumber.ToString());

                                        // Получаем занятия текущей пары.
                                        var pairCells = cells
                                            .Where(cell =>
                                                cell.DayOfWeek == day &&
                                                cell.PairNumber == pairNumber)
                                            .ToList();

                                        // Формируем список занятий для каждой группы.
                                        var groupEntries = new List<List<ScheduleCell>>();

                                        foreach (var group in groups)
                                        {
                                            var entries = pairCells
                                                .Where(cell => cell.GroupId == group.GroupId)
                                                .OrderBy(cell => cell.ScheduleId)
                                                .ThenBy(cell => cell.TypeWeek)
                                                .ThenBy(cell => cell.PairType)
                                                .ToList();

                                            groupEntries.Add(entries);
                                        }

                                        // Заполняем ячейки групп.
                                        int groupIndex = 0;

                                        while (groupIndex < groups.Count)
                                        {
                                            var currentEntries = groupEntries[groupIndex];

                                            // Если занятий нет, выводим пустую ячейку.
                                            if (currentEntries.Count == 0)
                                            {
                                                table.Cell()
                                                    .Element(container =>
                                                        ComposeScheduleCell(
                                                            container,
                                                            currentEntries));

                                                groupIndex++;
                                                continue;
                                            }

                                            // Проверяем возможность объединения
                                            // соседних групп в одну ячейку.
                                            int span = 1;

                                            while (
                                                groupIndex + span < groups.Count &&
                                                CanMergeGroupCells(
                                                    currentEntries,
                                                    groupEntries[groupIndex + span]))
                                            {
                                                span++;
                                            }

                                            if (span > 1)
                                            {
                                                table.Cell()
                                                    .ColumnSpan((uint)span)
                                                    .Element(container =>
                                                        ComposeScheduleCell(
                                                            container,
                                                            currentEntries));
                                            }
                                            else
                                            {
                                                table.Cell()
                                                    .Element(container =>
                                                        ComposeScheduleCell(
                                                            container,
                                                            currentEntries));
                                            }

                                            groupIndex += span;
                                        }
                                    }
                                }
                            });
                    }

                    // Нумерация страниц.
                    page.Footer()
                        .AlignCenter()
                        .Text(text =>
                        {
                            text.Span("Страница ");
                            text.CurrentPageNumber();
                            text.Span(" из ");
                            text.TotalPages();
                        });
                });
            });

            // Генерируем PDF и возвращаем массив байтов.
            return document.GeneratePdf();
        }

        /// <summary>
        /// Формирует содержимое ячейки расписания.
        /// </summary>
        private static void ComposeScheduleCell(
            IContainer container,
            IReadOnlyList<ScheduleCell> entries)
        {
            var cell = container
                .Border(0.5f)
                .BorderColor(Colors.Grey.Darken1)
                .Padding(3)
                .MinHeight(48);

            if (entries.Count == 0)
            {
                cell.AlignCenter()
                    .AlignMiddle()
                    .Text("—")
                    .FontColor(Colors.Grey.Darken1);

                return;
            }

            var everyWeek = entries
                .Where(entry => entry.TypeWeek == TypeWeek.EveryWeek)
                .ToList();

            var evenWeek = entries
                .Where(entry => entry.TypeWeek == TypeWeek.Even)
                .ToList();

            var oddWeek = entries
                .Where(entry => entry.TypeWeek == TypeWeek.Odd)
                .ToList();

            cell.Column(column =>
            {
                column.Spacing(2);

                // Занятия, проходящие каждую неделю.
                foreach (var lesson in everyWeek)
                {
                    column.Item()
                        .Element(item => ComposeLesson(item, lesson));
                }

                // Занятия, чередующиеся по неделям.
                if (evenWeek.Count > 0 || oddWeek.Count > 0)
                {
                    column.Item().Row(row =>
                    {
                        row.RelativeItem()
                            .BorderRight(0.5f)
                            .BorderColor(Colors.Grey.Lighten1)
                            .Padding(2)
                            .Element(item =>
                                ComposeWeekSide(item, "ЧЁТНАЯ", evenWeek));

                        row.RelativeItem()
                            .Padding(2)
                            .Element(item =>
                                ComposeWeekSide(item, "НЕЧЁТНАЯ", oddWeek));
                    });
                }
            });
        }

        /// <summary>
        /// Отображает одну часть чередующейся недели.
        /// </summary>
        private static void ComposeWeekSide(
            IContainer container,
            string weekTitle,
            IReadOnlyList<ScheduleCell> lessons)
        {
            container.Column(column =>
            {
                column.Item()
                    .AlignCenter()
                    .Text(weekTitle)
                    .FontSize(6)
                    .Bold()
                    .FontColor(Colors.Grey.Darken2);

                if (lessons.Count == 0)
                {
                    column.Item()
                        .AlignCenter()
                        .Text("—")
                        .FontSize(6);

                    return;
                }

                foreach (var lesson in lessons)
                {
                    column.Item()
                        .Element(item => ComposeLesson(item, lesson));
                }
            });
        }

        /// <summary>
        /// Отображает информацию об отдельном занятии.
        /// </summary>
        private static void ComposeLesson(
            IContainer container,
            ScheduleCell lesson)
        {
            container.Column(column =>
            {
                var disciplines = string.Join(
                    ", ",
                    lesson.DisciplineNames.Where(
                        name => !string.IsNullOrWhiteSpace(name)));

                if (!string.IsNullOrWhiteSpace(disciplines))
                {
                    column.Item()
                        .Text(disciplines)
                        .FontSize(7)
                        .Bold();
                }

                var teachers = string.Join(
                    ", ",
                    lesson.TeacherNames.Where(
                        name => !string.IsNullOrWhiteSpace(name)));

                if (!string.IsNullOrWhiteSpace(teachers))
                {
                    column.Item()
                        .Text($"Преп.: {teachers}")
                        .FontSize(6);
                }

                var rooms = string.Join(
                    ", ",
                    lesson.RoomNumbers.Where(
                        number => !string.IsNullOrWhiteSpace(number)));

                if (!string.IsNullOrWhiteSpace(rooms))
                {
                    column.Item()
                        .Text($"Ауд.: {rooms}")
                        .FontSize(6);
                }

                // Тип занятия.
                column.Item()
                    .Text(GetPairTypeName(lesson.PairType))
                    .FontSize(6)
                    .Italic();

                // Охват группы.
                column.Item()
                    .Text(GetGroupScopeName(lesson.GroupScope))
                    .FontSize(6);
            });
        }

        /// <summary>
        /// Проверяет, можно ли объединить ячейки соседних групп.
        /// </summary>
        private static bool CanMergeGroupCells(
            IReadOnlyList<ScheduleCell> first,
            IReadOnlyList<ScheduleCell> second)
        {
            if (first.Count == 0 ||
                second.Count == 0 ||
                first.Count != second.Count)
            {
                return false;
            }

            var firstSorted = first
                .OrderBy(cell => cell.ScheduleId)
                .ThenBy(cell => cell.TypeWeek)
                .ThenBy(cell => cell.PairType)
                .ToList();

            var secondSorted = second
                .OrderBy(cell => cell.ScheduleId)
                .ThenBy(cell => cell.TypeWeek)
                .ThenBy(cell => cell.PairType)
                .ToList();

            for (int i = 0; i < firstSorted.Count; i++)
            {
                var a = firstSorted[i];
                var b = secondSorted[i];

                if (a.ScheduleId != b.ScheduleId ||
                    a.AcademicTerm != b.AcademicTerm ||
                    a.TypeWeek != b.TypeWeek ||
                    a.PairType != b.PairType ||
                    a.GroupScope != b.GroupScope ||
                    !SameValues(a.DisciplineNames, b.DisciplineNames) ||
                    !SameValues(a.TeacherNames, b.TeacherNames) ||
                    !SameValues(a.RoomNumbers, b.RoomNumbers))
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Сравнивает два списка строк независимо от порядка элементов.
        /// </summary>
        private static bool SameValues(
            IReadOnlyList<string> first,
            IReadOnlyList<string> second)
        {
            var firstValues = first
                .OrderBy(value => value, StringComparer.OrdinalIgnoreCase);

            var secondValues = second
                .OrderBy(value => value, StringComparer.OrdinalIgnoreCase);

            return firstValues.SequenceEqual(
                secondValues,
                StringComparer.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Возвращает название дня недели.
        /// </summary>
        private static string GetDayName(int dayOfWeek)
        {
            return dayOfWeek switch
            {
                1 => "Понедельник",
                2 => "Вторник",
                3 => "Среда",
                4 => "Четверг",
                5 => "Пятница",
                6 => "Суббота",
                7 => "Воскресенье",
                _ => $"День {dayOfWeek}"
            };
        }

        /// <summary>
        /// Возвращает название типа занятия.
        /// </summary>
        private static string GetPairTypeName(PairType pairType)
        {
            return pairType switch
            {
                PairType.PracticeTime => "Практическое занятие",
                PairType.LectureTime => "Лекция",
                PairType.CourseTime => "Курсовое занятие",
                _ => $"Тип занятия: {pairType}"
            };
        }

        /// <summary>
        /// Возвращает название охвата группы.
        /// </summary>
        private static string GetGroupScopeName(GroupScope groupScope)
        {
            return groupScope switch
            {
                GroupScope.WholeGroup => "Вся группа",
                GroupScope.FirstSubgroup => "1-я подгруппа",
                GroupScope.SecondSubgroup => "2-я подгруппа",
                _ => $"Охват группы: {groupScope}"
            };
        }

        /// <summary>
        /// Стиль заголовков таблицы.
        /// </summary>
        private static IContainer HeaderCellStyle(IContainer container)
        {
            return container
                .Background(Colors.Grey.Lighten2)
                .Border(0.5f)
                .BorderColor(Colors.Grey.Darken1)
                .Padding(4)
                .AlignCenter()
                .AlignMiddle();
        }

        /// <summary>
        /// Стиль ячеек с днями недели.
        /// </summary>
        private static IContainer DayCellStyle(IContainer container)
        {
            return container
                .Background(Colors.Grey.Lighten3)
                .Border(0.5f)
                .BorderColor(Colors.Grey.Darken1)
                .Padding(4)
                .AlignCenter()
                .AlignMiddle();
        }

        /// <summary>
        /// Стиль ячеек с номерами пар.
        /// </summary>
        private static IContainer PairCellStyle(IContainer container)
        {
            return container
                .Background(Colors.Grey.Lighten3)
                .Border(0.5f)
                .BorderColor(Colors.Grey.Darken1)
                .Padding(4)
                .AlignCenter()
                .AlignMiddle();
        }
    }
}
