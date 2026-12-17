using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Share.Models;
using WPF.Services;

namespace WPF
{
    public partial class ScheduleConstructorWindow : Window
    {
        private readonly ApiClient _api;

        private List<Sectors> _allSectors = new();
        private List<Sectors> _sectors = new();
        private List<Group> _groups = new();
        private List<Schedule> _existing = new();
        private List<TeacherSubjects> _teacherSubjects = new();
        private List<Rooms> _rooms = new();
        private List<Teacher> _teachers = new();
        private List<Disciplines> _disciplines = new();

        private readonly ObservableCollection<ScheduleRow> _rows = new();

        private const int HoursPerPair = 2;
        private const int MaxHoursPerWeek = 40;
        private const int MaxPairsPerWeek = MaxHoursPerWeek / HoursPerPair;

        private static readonly string[] Days =
            { "Понедельник", "Вторник", "Среда", "Четверг", "Пятница", "Суббота" };

        private DateTime _weekStart = DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek + 1);

        // --- Вспомогательные классы ---
        public class ScheduleRow
        {
            public int DayOfWeek { get; set; }
            public string DayName { get; set; } = "";
            public int PairNumber { get; set; }
            public string SectorName { get; set; } = "";
            public int GroupId { get; set; }
            public string GroupName { get; set; } = "";
            public int TeacherSubjectId { get; set; }
            public int TeacherId { get; set; }
            public string TeacherName { get; set; } = "";
            public string DisciplineName { get; set; } = "";
            public int RoomId { get; set; }
            public string RoomNumber { get; set; } = "";
            public int RoomCountPlace { get; set; }
            public int GroupCount { get; set; }
        }

        public class TsDisplay
        {
            public int Id { get; set; }
            public string Text { get; set; } = "";
            public int TeacherId { get; set; }
            public string TeacherName { get; set; } = "";
            public string DisciplineName { get; set; } = "";
            public bool IsEmpty { get; set; }
        }

        public class RoomDisplay
        {
            public int Id { get; set; }
            public string Text { get; set; } = "";
            public string Number { get; set; } = "";
            public int CountPlace { get; set; }
        }

        public ScheduleConstructorWindow(ApiClient api)
        {
            InitializeComponent();
            _api = api;
            WeekStartPicker.SelectedDate = _weekStart;
            RowsGrid.ItemsSource = _rows;
            Loaded += async (_, _) => await LoadAsync();
        }

        private void WeekStartPicker_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (WeekStartPicker.SelectedDate is DateTime d)
            {
                int diff = ((int)d.DayOfWeek == 0) ? -6 : (1 - (int)d.DayOfWeek);
                _weekStart = d.AddDays(diff);
            }
        }

        // ---------- Загрузка ----------
        private async Task LoadAsync()
        {
            try
            {
                _allSectors = (await _api.GetSectorsAsync() ?? new()).OrderBy(s => s.StartTime).ToList();
                _sectors = _allSectors;
                _groups = (await _api.GetGroupsAsync() ?? new())
                    .OrderBy(g => g.Year).ThenBy(g => g.Name).ThenBy(g => g.GroupNumber).ToList();
                _existing = await _api.GetScheduleAsync() ?? new();
                _teacherSubjects = await _api.GetTeacherSubjectsAsync() ?? new();
                _rooms = await _api.GetRoomsAsync() ?? new();
                _teachers = await _api.GetTeachersAsync() ?? new();
                _disciplines = await _api.GetDisciplinesAsync() ?? new();

                FillCombos();
                RebuildGrid();

                Logger.Info($"Конструктор загружен: групп={_groups.Count}, секторов={_allSectors.Count}, " +
                            $"связок={_teacherSubjects.Count}, аудиторий={_rooms.Count}");
            }
            catch (Exception ex)
            {
                Logger.Error("Ошибка загрузки конструктора расписания", ex);
                MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void FillCombos()
        {
            GroupCombo.ItemsSource = _groups;
            FillSectorsBySectorName();

            RoomCombo.ItemsSource = _rooms
                .Select(r => new RoomDisplay
                {
                    Id = r.Id,
                    Number = r.Number,
                    CountPlace = r.CountPlace,
                    Text = $"ауд. {r.Number} ({r.CountPlace} мест)"
                })
                .ToList();

            if (_groups.Count > 0) GroupCombo.SelectedIndex = 0;
            if (RoomCombo.Items.Count > 0) RoomCombo.SelectedIndex = 0;
            DayCombo.SelectedIndex = 0;
        }

        private void FillSectorsBySectorName()
        {
            var sectorName = (SectorNameCombo.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "А";
            _sectors = _allSectors
                .Where(s => s.SectorName == sectorName)
                .OrderBy(s => s.StartTime)
                .ToList();

            SectorCombo.ItemsSource = _sectors;
            if (_sectors.Count > 0) SectorCombo.SelectedIndex = 0;
        }

        private void SectorNameCombo_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded) FillSectorsBySectorName();
        }

        private void GroupCombo_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (GroupCombo.SelectedValue is not int groupId) return;

            var tsList = _teacherSubjects
                .Where(ts => ts.GroupId == groupId)
                .Select(ts =>
                {
                    var teacher = _teachers.FirstOrDefault(t => t.Id == ts.TeacherId);
                    var discipline = _disciplines.FirstOrDefault(d => d.Id == ts.DisciplinesId);

                    var teacherName = teacher != null
                        ? $"{teacher.LastName} {teacher.FirstName[0]}.{teacher.MiddleName[0]}."
                        : $"преп. #{ts.TeacherId}";
                    var disciplineName = discipline?.Name
                        ?? (ts.DisciplinesId == 0 ? "дисциплина не задана" : $"дисц. #{ts.DisciplinesId}");

                    return new TsDisplay
                    {
                        Id = ts.Id,
                        TeacherId = ts.TeacherId,
                        TeacherName = teacherName,
                        DisciplineName = disciplineName,
                        IsEmpty = ts.DisciplinesId == 0,
                        Text = $"{teacherName} — {disciplineName}"
                    };
                })
                .ToList();

            TeacherSubjectCombo.ItemsSource = tsList;
            if (tsList.Count > 0) TeacherSubjectCombo.SelectedIndex = 0;
        }

        // ---------- Добавление пары ----------
        private void AddRow_Click(object sender, RoutedEventArgs e)
        {
            if (GroupCombo.SelectedItem is not Group g) return;
            if (DayCombo.SelectedIndex < 0) return;
            if (SectorCombo.SelectedItem is not Sectors sec) return;
            if (TeacherSubjectCombo.SelectedItem is not TsDisplay ts) return;
            if (RoomCombo.SelectedItem is not RoomDisplay room) return;

            int dayOfWeek = DayCombo.SelectedIndex + 1;
            int pairNumber = NumberOfPair(sec);
            var sectorName = (SectorNameCombo.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "А";

            // 1) Дисциплина не задана
            if (ts.IsEmpty)
            {
                Logger.Warn($"Дисциплина не задана: группа {g.Name}, преподаватель {ts.TeacherName}");
                MessageBox.Show(
                    $"У связки «{g.Name}» преподаватель {ts.TeacherName} не задана дисциплина. " +
                    $"Выберите другую связку или заполните дисциплину на странице «Учителя и дисциплины».",
                    "Дисциплина не задана", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // 2) Группа уже занята в этот день/пару
            if (_rows.Any(r => r.GroupId == g.Id && r.DayOfWeek == dayOfWeek && r.PairNumber == pairNumber))
            {
                Logger.Warn($"Конфликт: у группы {g.Name} уже есть пара {dayOfWeek}/{pairNumber}");
                MessageBox.Show(
                    $"У группы «{g.Name}» в {Days[dayOfWeek - 1]}, {pairNumber} пара уже есть занятие.",
                    "Конфликт", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // 3) Лимит 40 ч/нед (20 пар)
            int groupPairs = _rows.Count(r => r.GroupId == g.Id) + 1;
            if (groupPairs * HoursPerPair > MaxHoursPerWeek)
            {
                Logger.Warn($"Лимит 40 ч/нед: группа {g.Name}, {groupPairs} пар");
                MessageBox.Show(
                    $"Группа «{g.Name}»: превышен лимит {MaxHoursPerWeek} часов в неделю " +
                    $"({MaxPairsPerWeek} пар). Сейчас {groupPairs - 1} пар.",
                    "Ограничение нагрузки", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // 4) Конфликт преподавателя
            var teacherConflict = _rows.FirstOrDefault(r =>
                r.DayOfWeek == dayOfWeek && r.PairNumber == pairNumber && r.TeacherId == ts.TeacherId);
            if (teacherConflict != null)
            {
                if (teacherConflict.RoomId != room.Id)
                {
                    Logger.Warn($"Конфликт преподавателя {ts.TeacherName}: две аудитории в один день/пару");
                    MessageBox.Show(
                        $"Преподаватель {ts.TeacherName} в {Days[dayOfWeek - 1]}, {pairNumber} пара " +
                        $"уже ведёт у группы «{teacherConflict.GroupName}» в аудитории {teacherConflict.RoomNumber}. " +
                        $"Нельзя назначить его в другую аудиторию ({room.Text}).",
                        "Конфликт преподавателя", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                int totalStudents = _rows
                    .Where(r => r.DayOfWeek == dayOfWeek && r.PairNumber == pairNumber &&
                                r.TeacherId == ts.TeacherId && r.RoomId == room.Id)
                    .Sum(r => r.GroupCount) + g.Count;

                if (totalStudents > room.CountPlace)
                {
                    Logger.Warn($"Нехватка мест: ауд. {room.Number} ({room.CountPlace}), студентов {totalStudents}");
                    MessageBox.Show(
                        $"В аудитории {room.Number} мест {room.CountPlace}, " +
                        $"а студентов (с учётом группы «{g.Name}») — {totalStudents}.",
                        "Не хватает мест", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
            }

            // 5) Конфликт аудитории
            var roomConflict = _rows.FirstOrDefault(r =>
                r.DayOfWeek == dayOfWeek && r.PairNumber == pairNumber &&
                r.RoomId == room.Id && r.TeacherId != ts.TeacherId);
            if (roomConflict != null)
            {
                Logger.Warn($"Конфликт аудитории {room.Number}: занята преподавателем {roomConflict.TeacherName}");
                MessageBox.Show(
                    $"Аудитория {room.Number} в {Days[dayOfWeek - 1]}, {pairNumber} пара " +
                    $"уже занята преподавателем {roomConflict.TeacherName} (группа «{roomConflict.GroupName}»).",
                    "Конфликт аудитории", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // 6) Добавляем строку
            var row = new ScheduleRow
            {
                DayOfWeek = dayOfWeek,
                DayName = Days[dayOfWeek - 1],
                PairNumber = pairNumber,
                SectorName = sectorName,
                GroupId = g.Id,
                GroupName = g.Name,
                TeacherSubjectId = ts.Id,
                TeacherId = ts.TeacherId,
                TeacherName = ts.TeacherName,
                DisciplineName = ts.DisciplineName,
                RoomId = room.Id,
                RoomNumber = room.Number,
                RoomCountPlace = room.CountPlace,
                GroupCount = g.Count
            };

            _rows.Add(row);
            RebuildGrid();
            Logger.Info($"Добавлена пара: {g.Name}, {Days[dayOfWeek - 1]}, {pairNumber} пара, " +
                        $"сектор {sectorName}, {ts.TeacherName}, ауд. {room.Number}");
        }

        private void RemoveRow_Click(object sender, RoutedEventArgs e)
        {
            if (RowsGrid.SelectedItem is not ScheduleRow row) return;
            _rows.Remove(row);
            RebuildGrid();
            Logger.Info($"Удалена пара: {row.GroupName}, {row.DayName}, {row.PairNumber} пара");
        }

        // ---------- Сетка «пара × день» ----------
        private void RebuildGrid()
        {
            GridRoot.Children.Clear();
            GridRoot.RowDefinitions.Clear();
            GridRoot.ColumnDefinitions.Clear();

            GridRoot.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(100) });
            foreach (var _ in Days)
                GridRoot.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            GridRoot.RowDefinitions.Add(new RowDefinition { Height = new GridLength(34) });
            AddHeader(GridRoot, "Пара", 0, 0);
            for (int d = 0; d < Days.Length; d++)
                AddHeader(GridRoot, Days[d], 0, d + 1);

            var pairNumbers = _sectors.Select(NumberOfPair).Distinct().OrderBy(n => n).ToList();

            int row = 1;
            foreach (var pn in pairNumbers)
            {
                GridRoot.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

                var sec = _sectors.FirstOrDefault(s => NumberOfPair(s) == pn);
                var pairBorder = new Border
                {
                    BorderBrush = Brushes.LightGray,
                    BorderThickness = new Thickness(1),
                    Padding = new Thickness(6),
                    Background = Brushes.White
                };
                pairBorder.Child = new StackPanel
                {
                    Children =
                    {
                        new TextBlock { Text = $"{pn} пара", FontWeight = FontWeights.SemiBold, FontSize = 12 },
                        new TextBlock
                        {
                            Text = sec != null ? $"{sec.StartTime:hh\\:mm}–{sec.EndTime:hh\\:mm}" : "",
                            FontSize = 10, Foreground = Brushes.DimGray
                        }
                    }
                };
                Grid.SetRow(pairBorder, row);
                Grid.SetColumn(pairBorder, 0);
                GridRoot.Children.Add(pairBorder);

                for (int d = 0; d < Days.Length; d++)
                {
                    int dayOfWeek = d + 1;
                    var rowsInCell = _rows
                        .Where(r => r.DayOfWeek == dayOfWeek && r.PairNumber == pn)
                        .OrderBy(r => r.GroupName).ToList();

                    var cell = new Border
                    {
                        BorderBrush = Brushes.LightGray,
                        BorderThickness = new Thickness(1),
                        Padding = new Thickness(4),
                        Background = Brushes.White
                    };
                    var sp = new StackPanel();
                    if (rowsInCell.Count == 0)
                    {
                        sp.Children.Add(new TextBlock
                        {
                            Text = "—",
                            Foreground = Brushes.LightGray,
                            HorizontalAlignment = HorizontalAlignment.Center
                        });
                    }
                    else
                    {
                        foreach (var r in rowsInCell)
                        {
                            sp.Children.Add(new TextBlock
                            {
                                Text = $"{r.GroupName} | {r.TeacherName} | ауд. {r.RoomNumber} | {r.SectorName}",
                                FontSize = 11,
                                TextWrapping = TextWrapping.Wrap,
                                Margin = new Thickness(0, 1, 0, 1)
                            });
                        }
                    }
                    cell.Child = sp;
                    Grid.SetRow(cell, row);
                    Grid.SetColumn(cell, d + 1);
                    GridRoot.Children.Add(cell);
                }

                row++;
            }
        }

        private void AddHeader(Grid grid, string text, int row, int col)
        {
            var border = new Border
            {
                BorderBrush = Brushes.Gray,
                BorderThickness = new Thickness(1),
                Background = Brushes.LightGray,
                Padding = new Thickness(6)
            };
            border.Child = new TextBlock
            {
                Text = text,
                FontWeight = FontWeights.Bold,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                FontSize = 12
            };
            Grid.SetRow(border, row);
            Grid.SetColumn(border, col);
            grid.Children.Add(border);
        }

        private static int NumberOfPair(Sectors sec)
        {
            var digits = new string(sec.Name.Where(char.IsDigit).ToArray());
            return int.TryParse(digits, out var n) ? n : 1;
        }

        // ---------- Кнопки ----------
        private async void Load_Click(object sender, RoutedEventArgs e)
            => await LoadAsync();

        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            _rows.Clear();
            RebuildGrid();
            Logger.Info("Строки конструктора очищены");
        }

        private async void Save_Click(object sender, RoutedEventArgs e)
        {
            if (_rows.Count == 0)
            {
                MessageBox.Show("Нет добавленных пар для сохранения.", "Сохранение",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            int created = 0;
            try
            {
                foreach (var r in _rows)
                {
                    var date = _weekStart.AddDays(r.DayOfWeek - 1);
                    if (date.Year < 1000)
                    {
                        Logger.Error($"Некорректная дата: {date:yyyy-MM-dd}");
                        MessageBox.Show(
                            $"Некорректная дата: {date:yyyy-MM-dd}. Выберите неделю в календаре.",
                            "Ошибка даты", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    var model = new Schedule
                    {
                        NumberPair = r.PairNumber,
                        AcademicTerm = 1,
                        PairType = Share.Enum.PairType.WholeGroup,
                        DayOfWeek = r.DayOfWeek,
                        TypeWeek = Share.Enum.TypeWeek.EveryWeek,
                        Date = date
                    };
                    var createdItem = await _api.CreateScheduleAsync(model);
                    if (createdItem != null) created++;
                }

                Logger.Info($"Сохранено записей расписания: {created}");
                MessageBox.Show($"Создано записей: {created}", "Сохранение",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                await LoadAsync();
            }
            catch (Exception ex)
            {
                Logger.Error("Ошибка сохранения расписания", ex);
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ExportPdf_Click(object sender, RoutedEventArgs e)
        {
            var cells = new List<ScheduleCell>();
            var pairNumbers = _sectors.Select(NumberOfPair).Distinct().OrderBy(n => n).ToList();

            foreach (var pn in pairNumbers)
            {
                for (int d = 0; d < Days.Length; d++)
                {
                    int dayOfWeek = d + 1;
                    var rows = _rows
                        .Where(r => r.DayOfWeek == dayOfWeek && r.PairNumber == pn)
                        .OrderBy(r => r.GroupName).ToList();
                    if (rows.Count == 0) continue;

                    cells.Add(new ScheduleCell
                    {
                        PairNumber = pn,
                        DayName = Days[d],
                        GroupsText = string.Join(", ", rows.Select(r =>
                            $"{r.GroupName} ({r.TeacherName}, ауд. {r.RoomNumber}, сектор {r.SectorName})"))
                    });
                }
            }

            Logger.Info($"Экспорт расписания в PDF (ячеек: {cells.Count})");
            PdfExporter.ExportSchedule(
                title: "Расписание занятий",
                sectors: _allSectors,
                cells: cells,
                days: Days,
                generatedAt: DateTime.Now);
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Logger.Info("Окно составления расписания закрыто");
            Close();
        }
    }
}