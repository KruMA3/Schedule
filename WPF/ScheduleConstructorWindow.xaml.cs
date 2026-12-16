using System.Windows;
using System.Windows.Controls;
using Share.Models;
using WPF.Services;

namespace WPF
{
    public partial class ScheduleConstructorWindow : Window
    {
        private readonly ApiClient _api;

        private List<Sectors> _sectors = new();
        private List<Group> _groups = new();
        private List<Schedule> _existing = new();
        private List<TeacherSubjects> _teacherSubjects = new();
        private List<Rooms> _rooms = new();
        private List<Teacher> _teachers = new();

        private readonly Dictionary<(string group, int day, int sector), CheckBox> _checkBoxes = new();
        private readonly Dictionary<(string group, int day, int sector), ComboBox> _teacherSubjectCombos = new();
        private readonly Dictionary<(string group, int day, int sector), ComboBox> _roomCombos = new();

        private const int HoursPerPair = 2;
        private const int MaxHoursPerWeek = 40;
        private const int MaxPairsPerWeek = MaxHoursPerWeek / HoursPerPair;

        private static readonly string[] Days =
            { "Понедельник", "Вторник", "Среда", "Четверг", "Пятница", "Суббота" };

        public ScheduleConstructorWindow(ApiClient api)
        {
            InitializeComponent();
            _api = api;
            Loaded += async (_, _) => await LoadAsync();
        }

        private async Task LoadAsync()
        {
            _sectors = (await _api.GetSectorsAsync() ?? new()).OrderBy(s => s.StartTime).ToList();
            _groups = (await _api.GetGroupsAsync() ?? new()).OrderBy(g => g.Name).ToList();
            _existing = await _api.GetScheduleAsync() ?? new();
            _teacherSubjects = await _api.GetTeacherSubjectsAsync() ?? new();
            _rooms = await _api.GetRoomsAsync() ?? new();
            _teachers = await _api.GetTeachersAsync() ?? new();

            BuildGrid();
        }

        private void BuildGrid()
        {
            GridRoot.Children.Clear();
            GridRoot.RowDefinitions.Clear();
            GridRoot.ColumnDefinitions.Clear();
            _checkBoxes.Clear();
            _teacherSubjectCombos.Clear();
            _roomCombos.Clear();

            GridRoot.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(110) });
            foreach (var _ in Days)
                GridRoot.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(230) });

            GridRoot.RowDefinitions.Add(new RowDefinition { Height = new GridLength(40) });

            AddText(GridRoot, "Пара", 0, 0, true);
            for (int d = 0; d < Days.Length; d++)
                AddText(GridRoot, Days[d], 0, d + 1, true);

            int row = 1;
            foreach (var sec in _sectors)
            {
                GridRoot.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

                var header = new Border
                {
                    BorderBrush = System.Windows.Media.Brushes.LightGray,
                    BorderThickness = new Thickness(1),
                    Padding = new Thickness(4),
                    Background = System.Windows.Media.Brushes.White
                };
                header.Child = new StackPanel
                {
                    Children =
                    {
                        new TextBlock { Text = sec.Name, FontWeight = FontWeights.Bold, FontSize = 11 },
                        new TextBlock { Text = $"{sec.StartTime:hh\\:mm}–{sec.EndTime:hh\\:mm}", FontSize = 10 }
                    }
                };
                Grid.SetRow(header, row);
                Grid.SetColumn(header, 0);
                GridRoot.Children.Add(header);

                for (int d = 0; d < Days.Length; d++)
                {
                    int dayOfWeek = d + 1;
                    int pairNumber = NumberOfPair(sec);

                    var cell = new Border
                    {
                        BorderBrush = System.Windows.Media.Brushes.LightGray,
                        BorderThickness = new Thickness(1),
                        Padding = new Thickness(4),
                        Background = System.Windows.Media.Brushes.White
                    };
                    var sp = new StackPanel();

                    foreach (var g in _groups)
                    {
                        var line = new StackPanel
                        {
                            Orientation = Orientation.Horizontal,
                            Margin = new Thickness(0, 1, 0, 1)
                        };

                        var cb = new CheckBox
                        {
                            Content = g.Name,
                            FontSize = 10,
                            Width = 80,
                            Tag = g.Name,
                            IsChecked = _existing.Any(s =>
                                s.DayOfWeek == dayOfWeek &&
                                s.NumberPair == pairNumber)
                        };
                        cb.Checked += GroupCheckBox_Checked;
                        line.Children.Add(cb);

                        var tsList = _teacherSubjects.Where(ts => ts.GroupId == g.Id).ToList();
                        var tsCombo = new ComboBox
                        {
                            Width = 80,
                            FontSize = 9,
                            ItemsSource = tsList,
                            DisplayMemberPath = "Id",
                            SelectedValuePath = "Id",
                            SelectedIndex = tsList.Count > 0 ? 0 : -1
                        };
                        var roomCombo = new ComboBox
                        {
                            Width = 50,
                            FontSize = 9,
                            ItemsSource = _rooms,
                            DisplayMemberPath = "Number",
                            SelectedValuePath = "Id",
                            SelectedIndex = _rooms.Count > 0 ? 0 : -1
                        };

                        line.Children.Add(tsCombo);
                        line.Children.Add(roomCombo);
                        sp.Children.Add(line);

                        _checkBoxes[(g.Name, dayOfWeek, sec.Id)] = cb;
                        _teacherSubjectCombos[(g.Name, dayOfWeek, sec.Id)] = tsCombo;
                        _roomCombos[(g.Name, dayOfWeek, sec.Id)] = roomCombo;
                    }

                    cell.Child = sp;
                    Grid.SetRow(cell, row);
                    Grid.SetColumn(cell, d + 1);
                    GridRoot.Children.Add(cell);
                }

                row++;
            }
        }

        private static int NumberOfPair(Sectors sec)
        {
            var digits = new string(sec.Name.Where(char.IsDigit).ToArray());
            return int.TryParse(digits, out var n) ? n : 1;
        }

        private void AddText(Grid grid, string text, int row, int col, bool bold)
        {
            var tb = new TextBlock
            {
                Text = text,
                FontWeight = bold ? FontWeights.Bold : FontWeights.Normal,
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Center,
                FontSize = 12
            };
            var border = new Border
            {
                BorderBrush = System.Windows.Media.Brushes.Gray,
                BorderThickness = new Thickness(1),
                Background = System.Windows.Media.Brushes.LightGray,
                Padding = new Thickness(4),
                Child = tb
            };
            Grid.SetRow(border, row);
            Grid.SetColumn(border, col);
            grid.Children.Add(border);
        }

        private int TeacherOf(int teacherSubjectsId)
        {
            var ts = _teacherSubjects.FirstOrDefault(x => x.Id == teacherSubjectsId);
            return ts?.TeacherId ?? 0;
        }

        private int CountPairsForGroup(string groupName)
        {
            int count = 0;
            foreach (var sec in _sectors)
                for (int d = 0; d < Days.Length; d++)
                {
                    int dayOfWeek = d + 1;
                    if (_checkBoxes.TryGetValue((groupName, dayOfWeek, sec.Id), out var cb)
                        && cb.IsChecked == true)
                        count++;
                }
            return count;
        }

        private void GroupCheckBox_Checked(object sender, RoutedEventArgs e)
        {
            if (sender is not CheckBox cb || cb.Tag is not string groupName) return;

            int pairs = CountPairsForGroup(groupName);
            int hours = pairs * HoursPerPair;

            if (hours > MaxHoursPerWeek)
            {
                cb.IsChecked = false;
                MessageBox.Show(
                    $"Группа «{groupName}»: превышен лимит {MaxHoursPerWeek} часов в неделю " +
                    $"({MaxPairsPerWeek} пар). Сейчас отмечено {pairs - 1} пар = {(pairs - 1) * HoursPerPair} ч.",
                    "Ограничение нагрузки",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private List<string> ValidateGroupConflicts()
        {
            var violations = new List<string>();

            foreach (var g in _groups)
            {
                var marked = new List<(int day, int pair)>();
                foreach (var sec in _sectors)
                {
                    int pairNumber = NumberOfPair(sec);
                    for (int d = 0; d < Days.Length; d++)
                    {
                        int dayOfWeek = d + 1;
                        if (_checkBoxes.TryGetValue((g.Name, dayOfWeek, sec.Id), out var cb)
                            && cb.IsChecked == true)
                            marked.Add((dayOfWeek, pairNumber));
                    }
                }

                var conflicts = marked.GroupBy(m => (m.day, m.pair)).Where(grp => grp.Count() > 1);
                foreach (var c in conflicts)
                    violations.Add(
                        $"Группа «{g.Name}»: {Days[c.Key.day - 1]}, {c.Key.pair} пара — " +
                        $"отмечено {c.Count()} пар (должна быть одна).");
            }

            return violations;
        }

        private List<string> ValidateTeacherLoad()
        {
            var violations = new List<string>();

            var entries = new List<(int day, int pair, int tsId, int roomId, int groupId)>();
            foreach (var g in _groups)
                foreach (var sec in _sectors)
                {
                    int pairNumber = NumberOfPair(sec);
                    for (int d = 0; d < Days.Length; d++)
                    {
                        int dayOfWeek = d + 1;
                        if (!_checkBoxes.TryGetValue((g.Name, dayOfWeek, sec.Id), out var cb)
                            || cb.IsChecked != true) continue;

                        var tsCombo = _teacherSubjectCombos[(g.Name, dayOfWeek, sec.Id)];
                        var roomCombo = _roomCombos[(g.Name, dayOfWeek, sec.Id)];

                        if (tsCombo.SelectedValue is not int tsId)
                        {
                            violations.Add($"Группа «{g.Name}»: не выбран преподаватель/дисциплина " +
                                           $"на {Days[d]}, {pairNumber} пара.");
                            continue;
                        }
                        if (roomCombo.SelectedValue is not int roomId)
                        {
                            violations.Add($"Группа «{g.Name}»: не выбрана аудитория " +
                                           $"на {Days[d]}, {pairNumber} пара.");
                            continue;
                        }

                        entries.Add((dayOfWeek, pairNumber, tsId, roomId, g.Id));
                    }
                }

            foreach (var grp in entries.GroupBy(e => (e.day, e.pair, TeacherOf(e.tsId))))
            {
                int teacherId = grp.Key.Item3;
                if (teacherId <= 0) continue;

                foreach (var e in grp)
                {
                    var ts = _teacherSubjects.FirstOrDefault(x => x.Id == e.tsId);
                    if (ts == null || ts.TeacherId != teacherId)
                    {
                        violations.Add($"Группа (Id={e.groupId}): преподаватель {teacherId} " +
                                       $"не ведёт эту группу в {Days[e.day - 1]}, {e.pair} пара.");
                    }
                }

                var roomsInGroup = grp.Select(e => e.roomId).Distinct().ToList();
                if (roomsInGroup.Count == 1)
                {
                    int roomId = roomsInGroup[0];
                    var room = _rooms.FirstOrDefault(r => r.Id == roomId);
                    if (room != null)
                    {
                        int totalStudents = grp
                            .Select(e => _groups.FirstOrDefault(g => g.Id == e.groupId)?.Count ?? 0)
                            .Sum();
                        if (totalStudents > room.CountPlace)
                        {
                            violations.Add(
                                $"Преподаватель {teacherId}, {Days[grp.Key.day - 1]}, {grp.Key.pair} пара: " +
                                $"в аудитории {room.Number} мест {room.CountPlace}, " +
                                $"а студентов {totalStudents}.");
                        }
                    }
                }
                else
                {
                    violations.Add(
                        $"Преподаватель {teacherId}, {Days[grp.Key.day - 1]}, {grp.Key.pair} пара: " +
                        $"назначен в несколько разных аудиторий ({string.Join(", ", roomsInGroup)}).");
                }
            }

            return violations;
        }

        private List<string> ValidateRoomConflicts()
        {
            var violations = new List<string>();

            var entries = new List<(int day, int pair, int roomId, int teacherId)>();
            foreach (var g in _groups)
                foreach (var sec in _sectors)
                {
                    int pairNumber = NumberOfPair(sec);
                    for (int d = 0; d < Days.Length; d++)
                    {
                        int dayOfWeek = d + 1;
                        if (!_checkBoxes.TryGetValue((g.Name, dayOfWeek, sec.Id), out var cb)
                            || cb.IsChecked != true) continue;

                        var tsCombo = _teacherSubjectCombos[(g.Name, dayOfWeek, sec.Id)];
                        var roomCombo = _roomCombos[(g.Name, dayOfWeek, sec.Id)];
                        if (tsCombo.SelectedValue is not int tsId) continue;
                        if (roomCombo.SelectedValue is not int roomId) continue;

                        entries.Add((dayOfWeek, pairNumber, roomId, TeacherOf(tsId)));
                    }
                }

            foreach (var grp in entries.GroupBy(e => (e.day, e.pair, e.roomId)))
            {
                var teachers = grp.Select(e => e.teacherId).Distinct().ToList();
                if (teachers.Count > 1)
                {
                    violations.Add(
                        $"Аудитория {grp.Key.roomId}, {Days[grp.Key.day - 1]}, {grp.Key.pair} пара: " +
                        $"назначены разные преподаватели ({string.Join(", ", teachers)}) — " +
                        $"в одной аудитории может быть только один преподаватель.");
                }
            }

            return violations;
        }

        private List<string> ValidateAll()
        {
            var all = new List<string>();
            all.AddRange(ValidateGroupConflicts());
            all.AddRange(ValidateTeacherLoad());
            all.AddRange(ValidateRoomConflicts());
            return all;
        }
        private async void Load_Click(object sender, RoutedEventArgs e)
            => await LoadAsync();

        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            foreach (var cb in _checkBoxes.Values) cb.IsChecked = false;
        }

        private async void Save_Click(object sender, RoutedEventArgs e)
        {
            var conflicts = ValidateAll();
            if (conflicts.Count > 0)
            {
                MessageBox.Show(
                    "Сохранение отменено — конфликты расписания:\n\n" +
                    string.Join("\n", conflicts),
                    "Конфликт расписания",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int created = 0;
            foreach (var sec in _sectors)
            {
                int pairNumber = NumberOfPair(sec);
                for (int d = 0; d < Days.Length; d++)
                {
                    int dayOfWeek = d + 1;
                    foreach (var g in _groups)
                    {
                        if (!_checkBoxes.TryGetValue((g.Name, dayOfWeek, sec.Id), out var cb)
                            || cb.IsChecked != true) continue;

                        var tsCombo = _teacherSubjectCombos[(g.Name, dayOfWeek, sec.Id)];
                        var roomCombo = _roomCombos[(g.Name, dayOfWeek, sec.Id)];
                        if (tsCombo.SelectedValue is not int tsId) continue;
                        if (roomCombo.SelectedValue is not int roomId) continue;
                        var model = new Schedule
                        {
                            NumberPair = pairNumber,
                            AcademicTerm = 1,
                            PairType = Share.Enum.PairType.WholeGroup,
                            DayOfWeek = dayOfWeek,
                            TypeWeek = Share.Enum.TypeWeek.EveryWeek,
                            Date = DateTime.Today
                        };
                        var createdItem = await _api.CreateScheduleAsync(model);
                        if (createdItem != null) created++;
                    }
                }
            }

            MessageBox.Show($"Создано записей: {created}", "Сохранение",
                MessageBoxButton.OK, MessageBoxImage.Information);
            await LoadAsync();
        }

        private void ExportPdf_Click(object sender, RoutedEventArgs e)
        {
            var conflicts = ValidateAll();
            if (conflicts.Count > 0)
            {
                MessageBox.Show(
                    "Экспорт отменён — конфликты расписания:\n\n" +
                    string.Join("\n", conflicts),
                    "Конфликт расписания",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var cells = new List<ScheduleCell>();
            foreach (var sec in _sectors)
            {
                for (int d = 0; d < Days.Length; d++)
                {
                    int dayOfWeek = d + 1;
                    var names = _groups
                        .Where(g => _checkBoxes.TryGetValue((g.Name, dayOfWeek, sec.Id), out var cb)
                                    && cb.IsChecked == true)
                        .Select(g => g.Name)
                        .ToList();

                    if (names.Count == 0) continue;

                    cells.Add(new ScheduleCell
                    {
                        SectorId = sec.Id,
                        DayName = Days[d],
                        GroupsText = string.Join(", ", names)
                    });
                }
            }

            PdfExporter.ExportSchedule(
                title: "Расписание занятий",
                sectors: _sectors,
                cells: cells,
                days: Days,
                generatedAt: DateTime.Now);
        }

        private void Close_Click(object sender, RoutedEventArgs e) => Close();
    }
}