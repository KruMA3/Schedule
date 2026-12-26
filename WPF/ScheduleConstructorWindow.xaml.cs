using Share.Enum;
using Share.Models;
using System.Collections.ObjectModel;
using System.Net.Http;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using WPF.Models.Generation;
using WPF.Services;

namespace WPF
{
    public partial class ScheduleConstructorWindow : Window
    {
        private readonly ApiClient _api;

        private List<Sectors> _allSectors = new();
        private List<Group> _groups = new();
        private List<Schedule> _existingSchedule = new();
        private List<Substitution> _existingSubstitutions = new();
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

        private bool _isSubstitutionMode = false;

        private readonly Dictionary<int, bool> _courseExpanded = new();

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

            public GroupScope GroupScope { get; set; } = GroupScope.WholeGroup;
            public TypeWeek TypeWeek { get; set; } = TypeWeek.EveryWeek;
            public PairType PairType { get; set; } = PairType.PracticeTime;
            public bool IsSubstitution { get; set; } = false;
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
            public int SectorsId { get; set; }
            public string Text { get; set; } = "";
            public string Number { get; set; } = "";
            public int CountPlace { get; set; }
        }

        public ScheduleConstructorWindow(ApiClient api)
        {
            InitializeComponent();
            _api = api;
            WeekStartPicker.SelectedDate = _weekStart;

            SemesterStartPicker.SelectedDate = new DateTime(2026, 9, 1);
            SemesterEndPicker.SelectedDate = new DateTime(2027, 1, 31);

            Loaded += async (_, _) =>
            {
                _isSubstitutionMode = false;
                Title = "Составление расписания";
                _courseExpanded.Clear();
                await LoadAsync();
            };
        }

        private void WeekStartPicker_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (WeekStartPicker.SelectedDate is DateTime d)
            {
                int diff = ((int)d.DayOfWeek == 0) ? -6 : (1 - (int)d.DayOfWeek);
                _weekStart = d.AddDays(diff);
            }
        }

        private void Mode_Changed(object sender, RoutedEventArgs e)
        {
            if (ModeSubstitutionRadio == null || !IsLoaded)
                return;

            _isSubstitutionMode = ModeSubstitutionRadio.IsChecked == true;
            Title = _isSubstitutionMode
                ? "Составление расписания — ЗАМЕНЫ"
                : "Составление расписания";

            Logger.Info($"Режим конструктора: {(_isSubstitutionMode ? "Замена" : "Расписание")}");

            _rows.Clear();
            if (_isSubstitutionMode)
                BuildRowsFromDb(_existingSubstitutions);
            else
                BuildRowsFromDb(_existingSchedule);
            Build();
        }

        private async Task LoadAsync()
        {
            try
            {
                _allSectors = (await _api.GetSectorsAsync() ?? new()).OrderBy(s => s.StartTime).ToList();
                _groups = (await _api.GetGroupsAsync() ?? new())
                    .OrderBy(g => g.Year).ThenBy(g => g.Name).ThenBy(g => g.GroupNumber).ToList();
                _existingSchedule = await _api.GetScheduleAsync() ?? new();
                _existingSubstitutions = await _api.GetSubstitutionsAsync() ?? new();
                _teacherSubjects = await _api.GetTeacherSubjectsAsync() ?? new();
                _rooms = await _api.GetRoomsAsync() ?? new();
                _teachers = await _api.GetTeachersAsync() ?? new();
                _disciplines = await _api.GetDisciplinesAsync() ?? new();

                _rows.Clear();
                int skipped = _isSubstitutionMode
                    ? BuildRowsFromDb(_existingSubstitutions)
                    : BuildRowsFromDb(_existingSchedule);
                Build();

                Logger.Info($"Конструктор загружен: групп={_groups.Count}, секторов={_allSectors.Count}, " +
                            $"связок={_teacherSubjects.Count}, аудиторий={_rooms.Count}, " +
                            $"занятий={_existingSchedule.Count}, замен={_existingSubstitutions.Count}, " +
                            $"строк={_rows.Count}, пропущено={skipped}");

                if (_rows.Count == 0)
                {
                    MessageBox.Show(
                        $"Данные для отображения не загружены (пропущено: {skipped}).\n" +
                        "Проверьте, что REST API запущен, БД доступна, а у занятий заполнены связи " +
                        "(преподаватель/дисциплина/аудитория).",
                        "Загрузка", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (HttpRequestException ex)
            {
                Logger.Error("Ошибка API при загрузке конструктора", ex);
                MessageBox.Show($"Ошибка API:\n{ex.Message}", "Загрузка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                Logger.Error("Ошибка загрузки конструктора расписания", ex);
                MessageBox.Show($"Ошибка загрузки:\n{ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private int BuildRowsFromDb(IEnumerable<Schedule> schedules)
        {
            int skipped = 0;
            foreach (var s in schedules)
            {
                var tsId = s.ScheduleTeachers?.FirstOrDefault()?.TeacherSubjectsId ?? 0;
                var ts = _teacherSubjects.FirstOrDefault(x => x.Id == tsId);
                if (ts == null) { skipped++; Logger.Warn($"Пропуск Schedule #{s.Id}: нет TeacherSubjects #{tsId}"); continue; }

                var g = _groups.FirstOrDefault(x => x.Id == ts.GroupId);
                if (g == null) { skipped++; Logger.Warn($"Пропуск Schedule #{s.Id}: нет Group #{ts.GroupId}"); continue; }

                var teacher = _teachers.FirstOrDefault(t => t.Id == ts.TeacherId);
                var discipline = _disciplines.FirstOrDefault(d => d.Id == ts.DisciplinesId);
                var roomId = s.ScheduleRooms?.FirstOrDefault()?.RoomId ?? 0;
                var room = _rooms.FirstOrDefault(r => r.Id == roomId);
                var sector = room != null ? _allSectors.FirstOrDefault(x => x.Id == room.SectorsId) : null;

                _rows.Add(new ScheduleRow
                {
                    DayOfWeek = s.DayOfWeek,
                    DayName = (s.DayOfWeek >= 1 && s.DayOfWeek <= Days.Length) ? Days[s.DayOfWeek - 1] : "",
                    PairNumber = s.NumberPair,
                    SectorName = sector?.SectorName ?? "",
                    GroupId = g.Id,
                    GroupName = g.Name,
                    TeacherSubjectId = ts.Id,
                    TeacherId = ts.TeacherId,
                    TeacherName = BuildTeacherName(teacher),
                    DisciplineName = discipline?.Name ?? $"дисц. #{ts.DisciplinesId}",
                    RoomId = roomId,
                    RoomNumber = room?.Number ?? "",
                    RoomCountPlace = room?.CountPlace ?? 0,
                    GroupCount = g.Count,
                    GroupScope = s.GroupScope,
                    TypeWeek = s.TypeWeek,
                    PairType = s.PairType,
                    IsSubstitution = false
                });
            }
            return skipped;
        }

        private int BuildRowsFromDb(IEnumerable<Substitution> substitutions)
        {
            int skipped = 0;
            foreach (var s in substitutions)
            {
                var tsId = s.SubstitutionTeachers?.FirstOrDefault()?.TeacherSubjectsId ?? 0;
                var ts = _teacherSubjects.FirstOrDefault(x => x.Id == tsId);
                if (ts == null) { skipped++; Logger.Warn($"Пропуск Substitution #{s.Id}: нет TeacherSubjects #{tsId}"); continue; }

                var g = _groups.FirstOrDefault(x => x.Id == ts.GroupId);
                if (g == null) { skipped++; Logger.Warn($"Пропуск Substitution #{s.Id}: нет Group #{ts.GroupId}"); continue; }

                var teacher = _teachers.FirstOrDefault(t => t.Id == ts.TeacherId);
                var discipline = _disciplines.FirstOrDefault(d => d.Id == ts.DisciplinesId);
                var roomId = s.SubstitutionRooms?.FirstOrDefault()?.RoomId ?? 0;
                var room = _rooms.FirstOrDefault(r => r.Id == roomId);
                var sector = room != null ? _allSectors.FirstOrDefault(x => x.Id == room.SectorsId) : null;

                _rows.Add(new ScheduleRow
                {
                    DayOfWeek = s.DayOfWeek,
                    DayName = (s.DayOfWeek >= 1 && s.DayOfWeek <= Days.Length) ? Days[s.DayOfWeek - 1] : "",
                    PairNumber = s.NumberPair,
                    SectorName = sector?.SectorName ?? "",
                    GroupId = g.Id,
                    GroupName = g.Name,
                    TeacherSubjectId = ts.Id,
                    TeacherId = ts.TeacherId,
                    TeacherName = BuildTeacherName(teacher),
                    DisciplineName = discipline?.Name ?? $"дисц. #{ts.DisciplinesId}",
                    RoomId = roomId,
                    RoomNumber = room?.Number ?? "",
                    RoomCountPlace = room?.CountPlace ?? 0,
                    GroupCount = g.Count,
                    GroupScope = s.GroupScope,
                    TypeWeek = s.TypeWeek,
                    PairType = s.PairType,
                    IsSubstitution = true
                });
            }
            return skipped;
        }

        private static string BuildTeacherName(Teacher? teacher)
        {
            if (teacher == null) return "преп. ?";
            var first = string.IsNullOrEmpty(teacher.FirstName) ? "" : teacher.FirstName[0] + ".";
            var middle = string.IsNullOrEmpty(teacher.MiddleName) ? "" : teacher.MiddleName[0] + ".";
            return $"{teacher.LastName} {first}{middle}".Trim();
        }

        private void Build()
        {
            RootPanel.Children.Clear();

            var courses = _groups
                .GroupBy(g => g.Year)
                .OrderBy(grp => grp.Key)
                .ToList();

            if (courses.Count == 0) return;

            foreach (var course in courses)
            {
                var isExpanded = _courseExpanded.TryGetValue(course.Key, out var exp)
                    ? exp
                    : course.Key == courses.First().Key;

                var expander = new Expander
                {
                    Header = $"{course.Key} курс  ({course.Count()} групп)",
                    IsExpanded = isExpanded,
                    Margin = new Thickness(0, 0, 0, 8),
                    Background = Brushes.White,
                    Padding = new Thickness(4)
                };

                expander.Expanded += (_, _) => _courseExpanded[course.Key] = true;
                expander.Collapsed += (_, _) => _courseExpanded[course.Key] = false;

                var grid = new Grid();
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(140) });
                foreach (var _ in Days)
                    grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

                grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(34) });
                AddHeader(grid, "Группа", 0, 0);
                for (int d = 0; d < Days.Length; d++)
                    AddHeader(grid, Days[d], 0, d + 1);

                int row = 1;
                foreach (var g in course.OrderBy(x => x.Name).ThenBy(x => x.GroupNumber))
                {
                    grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

                    var groupBorder = new Border
                    {
                        BorderBrush = Brushes.LightGray,
                        BorderThickness = new Thickness(1),
                        Padding = new Thickness(6),
                        Background = Brushes.White
                    };
                    groupBorder.Child = new TextBlock
                    {
                        Text = g.Name,
                        FontWeight = FontWeights.SemiBold,
                        FontSize = 12,
                        VerticalAlignment = VerticalAlignment.Center
                    };
                    Grid.SetRow(groupBorder, row);
                    Grid.SetColumn(groupBorder, 0);
                    grid.Children.Add(groupBorder);

                    for (int d = 0; d < Days.Length; d++)
                    {
                        int dayOfWeek = d + 1;
                        var cell = BuildDayCell(g, dayOfWeek, Days[d]);
                        Grid.SetRow(cell, row);
                        Grid.SetColumn(cell, d + 1);
                        grid.Children.Add(cell);
                    }

                    row++;
                }

                expander.Content = grid;
                RootPanel.Children.Add(expander);
            }
        }

        private Border BuildDayCell(Group g, int dayOfWeek, string dayName)
        {
            var cell = new Border
            {
                BorderBrush = Brushes.LightGray,
                BorderThickness = new Thickness(1),
                Padding = new Thickness(4),
                Background = Brushes.White
            };
            var sp = new StackPanel();

            foreach (var r in _rows.Where(r => r.GroupId == g.Id && r.DayOfWeek == dayOfWeek).ToList())
            {
                var rowBorder = new Border
                {
                    BorderBrush = Brushes.LightGray,
                    BorderThickness = new Thickness(1),
                    Background = Brushes.White,
                    Padding = new Thickness(2),
                    Margin = new Thickness(0, 1, 0, 1)
                };
                var rowPanel = new DockPanel();

                var removeBtn = new Button
                {
                    Content = "×",
                    Width = 20,
                    Height = 20,
                    FontSize = 10,
                    Padding = new Thickness(0),
                    Margin = new Thickness(2, 0, 0, 0),
                    HorizontalAlignment = HorizontalAlignment.Right
                };
                removeBtn.Click += async (_, _) =>
                {
                    if (!ConfirmDialog.Delete($"пару «{r.PairNumber} пара ({r.SectorName}) | {r.TeacherName} | ауд. {r.RoomNumber}»?\nЗапись также будет удалена из БД."))
                        return;

                    await DeleteRowFromDbAsync(r);
                    _rows.Remove(r);
                    Logger.Info($"Удалена пара: {r.GroupName}, {r.DayName}, {r.PairNumber}");
                    Build();
                };
                DockPanel.SetDock(removeBtn, Dock.Right);
                rowPanel.Children.Add(removeBtn);

                rowPanel.Children.Add(new TextBlock
                {
                    Text = $"{r.PairNumber} пара ({r.SectorName}) | {r.TeacherName} | ауд. {r.RoomNumber}" +
                           (r.IsSubstitution ? "  (ЗАМЕНА)" : ""),
                    FontSize = 10,
                    TextWrapping = TextWrapping.Wrap
                });

                rowBorder.Child = rowPanel;
                sp.Children.Add(rowBorder);
            }

            var addBtn = new Button
            {
                Content = "+",
                Width = 24,
                Height = 22,
                FontSize = 14,
                HorizontalAlignment = HorizontalAlignment.Left,
                Margin = new Thickness(0, 2, 0, 0),
                ToolTip = "Добавить пару"
            };
            addBtn.Click += (_, _) => OpenAddDialog(g, dayOfWeek, dayName);
            sp.Children.Add(addBtn);

            cell.Child = sp;
            return cell;
        }

        private void OpenAddDialog(Group g, int dayOfWeek, string dayName)
        {
            var win = new Window
            {
                Title = $"Добавить пару — {g.Name}, {dayName}",
                Width = 440,
                Height = 560,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Owner = this,
                Background = Brushes.White
            };

            var sp = new StackPanel { Margin = new Thickness(12) };

            sp.Children.Add(new TextBlock { Text = "Сектор:", FontWeight = FontWeights.SemiBold });
            var sectorNameCombo = new ComboBox { Margin = new Thickness(0, 2, 0, 6) };
            sectorNameCombo.ItemsSource = _allSectors.Select(s => s.SectorName).Distinct().ToList();
            sectorNameCombo.SelectedIndex = 0;
            sp.Children.Add(sectorNameCombo);

            sp.Children.Add(new TextBlock { Text = "Пара:", FontWeight = FontWeights.SemiBold });
            var pairCombo = new ComboBox { Margin = new Thickness(0, 2, 0, 6) };
            sp.Children.Add(pairCombo);

            sp.Children.Add(new TextBlock { Text = "Преподаватель и дисциплина:", FontWeight = FontWeights.SemiBold });
            var tsCombo = new ComboBox { Margin = new Thickness(0, 2, 0, 6) };
            var tsList = _teacherSubjects
                .Where(ts => ts.GroupId == g.Id)
                .Select(ts =>
                {
                    var teacher = _teachers.FirstOrDefault(t => t.Id == ts.TeacherId);
                    var discipline = _disciplines.FirstOrDefault(d => d.Id == ts.DisciplinesId);
                    var teacherName = BuildTeacherName(teacher);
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
            tsCombo.ItemsSource = tsList;
            tsCombo.DisplayMemberPath = "Text";
            tsCombo.SelectedValuePath = "Id";
            if (tsList.Count > 0) tsCombo.SelectedIndex = 0;
            sp.Children.Add(tsCombo);

            sp.Children.Add(new TextBlock { Text = "Аудитория:", FontWeight = FontWeights.SemiBold });
            var roomCombo = new ComboBox { Margin = new Thickness(0, 2, 0, 6) };
            roomCombo.DisplayMemberPath = "Text";
            roomCombo.SelectedValuePath = "Id";
            sp.Children.Add(roomCombo);

            Action fillPairs = () =>
            {
                var sn = sectorNameCombo.SelectedItem?.ToString() ?? "А";
                var list = _allSectors.Where(s => s.SectorName == sn).OrderBy(s => s.StartTime).ToList();
                pairCombo.ItemsSource = list;
                pairCombo.DisplayMemberPath = "Name";
                pairCombo.SelectedValuePath = "Id";
                if (list.Count > 0) pairCombo.SelectedIndex = 0;
            };

            Action fillRooms = () =>
            {
                if (pairCombo.SelectedItem is not Sectors sec)
                {
                    roomCombo.ItemsSource = null;
                    return;
                }
                var roomList = _rooms
                    .Where(r => r.SectorsId == sec.Id)
                    .Select(r => new RoomDisplay
                    {
                        Id = r.Id,
                        SectorsId = r.SectorsId,
                        Number = r.Number,
                        CountPlace = r.CountPlace,
                        Text = $"ауд. {r.Number} ({r.CountPlace} мест)"
                    })
                    .ToList();
                roomCombo.ItemsSource = roomList;
                if (roomList.Count > 0) roomCombo.SelectedIndex = 0;
            };

            sectorNameCombo.SelectionChanged += (_, _) => { fillPairs(); fillRooms(); };
            pairCombo.SelectionChanged += (_, _) => fillRooms();
            fillPairs();
            fillRooms();

            sp.Children.Add(new TextBlock { Text = "Тип недели:", FontWeight = FontWeights.SemiBold });
            var typeWeekCombo = new ComboBox { Margin = new Thickness(0, 2, 0, 6) };
            typeWeekCombo.ItemsSource = Enum.GetValues(typeof(TypeWeek));
            typeWeekCombo.SelectedItem = TypeWeek.EveryWeek;
            sp.Children.Add(typeWeekCombo);

            sp.Children.Add(new TextBlock { Text = "Тип группы:", FontWeight = FontWeights.SemiBold });
            var groupScopeCombo = new ComboBox { Margin = new Thickness(0, 2, 0, 6) };
            groupScopeCombo.ItemsSource = Enum.GetValues(typeof(GroupScope));
            groupScopeCombo.SelectedItem = GroupScope.WholeGroup;
            sp.Children.Add(groupScopeCombo);

            sp.Children.Add(new TextBlock { Text = "Тип пары:", FontWeight = FontWeights.SemiBold });
            var pairTypeCombo = new ComboBox { Margin = new Thickness(0, 2, 0, 6) };
            pairTypeCombo.ItemsSource = Enum.GetValues(typeof(PairType));
            pairTypeCombo.SelectedItem = PairType.PracticeTime;
            sp.Children.Add(pairTypeCombo);

            var okBtn = new Button
            {
                Content = "Добавить",
                Margin = new Thickness(0, 8, 0, 0),
                Padding = new Thickness(10, 4, 10, 4),
                Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#49CC90")),
                Foreground = Brushes.White,
                BorderThickness = new Thickness(0)
            };
            okBtn.Click += (_, _) =>
            {
                if (pairCombo.SelectedItem is not Sectors sec) return;
                if (tsCombo.SelectedItem is not TsDisplay ts) return;
                if (roomCombo.SelectedItem is not RoomDisplay room) return;
                if (ts.IsEmpty)
                {
                    MessageBox.Show($"У связки «{g.Name}» не задана дисциплина.", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                int pairNumber = NumberOfPair(sec);
                var sectorName = sectorNameCombo.SelectedItem?.ToString() ?? "А";
                var typeWeek = typeWeekCombo.SelectedItem is TypeWeek tw ? tw : TypeWeek.EveryWeek;
                var groupScope = groupScopeCombo.SelectedItem is GroupScope gs ? gs : GroupScope.WholeGroup;
                var pairType = pairTypeCombo.SelectedItem is PairType pt ? pt : PairType.PracticeTime;

                if (!CanAdd(g, dayOfWeek, dayName, pairNumber, sectorName, ts, room, typeWeek, groupScope)) return;

                if (!ConfirmDialog.Add($"пару «{pairNumber} пара ({sectorName}) | {ts.TeacherName} | ауд. {room.Number}» для группы «{g.Name}» в {dayName}?"))
                    return;

                _rows.Add(new ScheduleRow
                {
                    DayOfWeek = dayOfWeek,
                    DayName = dayName,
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
                    GroupCount = g.Count,
                    GroupScope = groupScope,
                    TypeWeek = typeWeek,
                    PairType = pairType,
                    IsSubstitution = _isSubstitutionMode
                });

                Logger.Info($"Добавлена пара: {g.Name}, {dayName}, {pairNumber} пара, " +
                            $"сектор {sectorName}, {ts.TeacherName}, ауд. {room.Number}, " +
                            $"{(_isSubstitutionMode ? "ЗАМЕНА" : "расписание")}");

                win.Close();
                Build();
            };
            sp.Children.Add(okBtn);

            win.Content = sp;
            win.ShowDialog();
        }

        private bool CanAdd(Group g, int dayOfWeek, string dayName, int pairNumber,
            string sectorName, TsDisplay ts, RoomDisplay room, TypeWeek typeWeek, GroupScope groupScope)
        {
            if (_rows.Any(r => r.GroupId == g.Id && r.DayOfWeek == dayOfWeek
                && r.PairNumber == pairNumber && r.TypeWeek == typeWeek
                && r.GroupScope == groupScope))
            {
                Logger.Warn($"Конфликт: у группы {g.Name} уже есть пара {dayOfWeek}/{pairNumber}");
                MessageBox.Show($"У группы «{g.Name}» в {dayName}, {pairNumber} пара уже есть занятие.",
                    "Конфликт", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            int groupPairs = _rows.Count(r => r.GroupId == g.Id) + 1;
            if (groupPairs * HoursPerPair > MaxHoursPerWeek)
            {
                Logger.Warn($"Лимит 40 ч/нед: группа {g.Name}, {groupPairs} пар");
                MessageBox.Show($"Группа «{g.Name}»: превышен лимит {MaxHoursPerWeek} часов в неделю " +
                                $"({MaxPairsPerWeek} пар).", "Ограничение нагрузки",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            var teacherConflict = _rows.FirstOrDefault(r =>
                r.DayOfWeek == dayOfWeek && r.PairNumber == pairNumber
                && r.TeacherId == ts.TeacherId && r.TypeWeek == typeWeek);
            if (teacherConflict != null)
            {
                if (teacherConflict.RoomId != room.Id)
                {
                    Logger.Warn($"Конфликт преподавателя {ts.TeacherName}: две аудитории");
                    MessageBox.Show($"Преподаватель {ts.TeacherName} в {dayName}, {pairNumber} пара " +
                                    $"уже ведёт у группы «{teacherConflict.GroupName}» в ауд. {teacherConflict.RoomNumber}.",
                        "Конфликт преподавателя", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }

                int totalStudents = _rows
                    .Where(r => r.DayOfWeek == dayOfWeek && r.PairNumber == pairNumber &&
                                r.TeacherId == ts.TeacherId && r.RoomId == room.Id &&
                                r.TypeWeek == typeWeek)
                    .Sum(r => r.GroupCount) + g.Count;

                if (totalStudents > room.CountPlace)
                {
                    Logger.Warn($"Нехватка мест: ауд. {room.Number} ({room.CountPlace}), студентов {totalStudents}");
                    MessageBox.Show($"В аудитории {room.Number} мест {room.CountPlace}, " +
                                    $"а студентов — {totalStudents}.", "Не хватает мест",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }
            }

            var roomConflict = _rows.FirstOrDefault(r =>
                r.DayOfWeek == dayOfWeek && r.PairNumber == pairNumber &&
                r.RoomId == room.Id && r.TeacherId != ts.TeacherId &&
                r.TypeWeek == typeWeek);
            if (roomConflict != null)
            {
                Logger.Warn($"Конфликт аудитории {room.Number}");
                MessageBox.Show($"Аудитория {room.Number} в {dayName}, {pairNumber} пара уже занята " +
                                $"преподавателем {roomConflict.TeacherName}.",
                    "Конфликт аудитории", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            return true;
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

        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            if (_rows.Count == 0)
            {
                MessageBox.Show("Строки конструктора уже пусты.", "Очистка",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (!ConfirmDialog.Yes($"Вы уверены, что хотите очистить все строки конструктора ({_rows.Count})?"))
                return;

            _rows.Clear();
            Build();
            Logger.Info("Строки конструктора очищены");
        }

        private async void Save_Click(object sender, RoutedEventArgs e)
        {
            if (_rows.Count == 0)
            {
                MessageBox.Show("Нет добавленных пар.", "Сохранение",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (!ConfirmDialog.Save($"расписание ({_rows.Count} пар) в БД?"))
                return;

            int createdSchedule = 0;
            int createdSubstitution = 0;
            var errors = new List<string>();

            try
            {
                foreach (var r in _rows)
                {
                    var date = _weekStart.AddDays(r.DayOfWeek - 1);
                    if (date.Year < 1000)
                    {
                        errors.Add($"{r.GroupName} / {r.DayName} / {r.PairNumber} пара: некорректная дата {date:yyyy-MM-dd}");
                        continue;
                    }

                    // Проверка дублей (для расписания)
                    if (!r.IsSubstitution)
                    {
                        var existing = _existingSchedule.FirstOrDefault(s =>
                            s.Date.Date == date.Date &&
                            s.NumberPair == r.PairNumber &&
                            s.DayOfWeek == r.DayOfWeek &&
                            s.ScheduleTeachers != null &&
                            s.ScheduleTeachers.Any(st =>
                            {
                                var ts = _teacherSubjects.FirstOrDefault(x => x.Id == st.TeacherSubjectsId);
                                return ts != null && ts.GroupId == r.GroupId;
                            }));

                        if (existing != null)
                        {
                            errors.Add($"{r.GroupName} / {r.DayName} / {r.PairNumber} пара: запись уже существует (Id={existing.Id}).");
                            continue;
                        }
                    }
                    else
                    {
                        // Проверка дублей (для замены)
                        var existingSub = _existingSubstitutions.FirstOrDefault(s =>
                            s.Date.Date == date.Date &&
                            s.NumberPair == r.PairNumber &&
                            s.DayOfWeek == r.DayOfWeek &&
                            s.SubstitutionTeachers != null &&
                            s.SubstitutionTeachers.Any(st =>
                            {
                                var ts = _teacherSubjects.FirstOrDefault(x => x.Id == st.TeacherSubjectsId);
                                return ts != null && ts.GroupId == r.GroupId;
                            }));

                        if (existingSub != null)
                        {
                            errors.Add($"{r.GroupName} / {r.DayName} / {r.PairNumber} пара (замена): запись уже существует (Id={existingSub.Id}).");
                            continue;
                        }
                    }

                    try
                    {
                        if (r.IsSubstitution)
                        {
                            var model = new Substitution
                            {
                                NumberPair = r.PairNumber,
                                AcademicTerm = 1,
                                GroupScope = r.GroupScope,
                                DayOfWeek = r.DayOfWeek,
                                TypeWeek = r.TypeWeek,
                                Date = date,
                                PairType = r.PairType,
                                SubstitutionRooms = new List<SubstitutionRooms>
                                {
                                    new SubstitutionRooms { RoomId = r.RoomId }
                                },
                                SubstitutionTeachers = new List<SubstitutionTeachers>
                                {
                                    new SubstitutionTeachers { TeacherSubjectsId = r.TeacherSubjectId }
                                }
                            };
                            var created = await _api.CreateSubstitutionAsync(model);
                            if (created != null) createdSubstitution++;
                        }
                        else
                        {
                            var model = new Schedule
                            {
                                NumberPair = r.PairNumber,
                                AcademicTerm = 1,
                                GroupScope = r.GroupScope,
                                DayOfWeek = r.DayOfWeek,
                                TypeWeek = r.TypeWeek,
                                Date = date,
                                PairType = r.PairType,
                                ScheduleRooms = new List<ScheduleRooms>
                                {
                                    new ScheduleRooms { RoomId = r.RoomId }
                                },
                                ScheduleTeachers = new List<ScheduleTeachers>
                                {
                                    new ScheduleTeachers { TeacherSubjectsId = r.TeacherSubjectId }
                                }
                            };
                            var created = await _api.CreateScheduleAsync(model);
                            if (created != null) createdSchedule++;
                        }
                    }
                    catch (HttpRequestException ex)
                    {
                        errors.Add($"{r.GroupName} / {r.DayName} / {r.PairNumber} пара: {ex.Message}");
                    }
                    catch (Exception ex)
                    {
                        errors.Add($"{r.GroupName} / {r.DayName} / {r.PairNumber} пара: {ex.Message}");
                    }
                }

                Logger.Info($"Сохранено: расписание={createdSchedule}, замены={createdSubstitution}, ошибок={errors.Count}");

                if (errors.Count == 0)
                {
                    MessageBox.Show(
                        $"Создано: расписание — {createdSchedule}, замены — {createdSubstitution}",
                        "Сохранение", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show(
                        $"Создано: расписание — {createdSchedule}, замены — {createdSubstitution}\n" +
                        $"Ошибок: {errors.Count}\n\n" + string.Join("\n", errors),
                        "Сохранение (с ошибками)", MessageBoxButton.OK, MessageBoxImage.Warning);
                }

                await LoadAsync();
            }
            catch (Exception ex)
            {
                Logger.Error("Ошибка сохранения расписания/замен", ex);
                MessageBox.Show($"Ошибка сохранения:\n{ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async Task DeleteRowFromDbAsync(ScheduleRow row)
        {
            try
            {
                if (row.IsSubstitution)
                {
                    var subs = await _api.GetSubstitutionsAsync() ?? new();
                    var target = subs.FirstOrDefault(s =>
                        s.DayOfWeek == row.DayOfWeek &&
                        s.NumberPair == row.PairNumber &&
                        s.Date.Date == _weekStart.AddDays(row.DayOfWeek - 1).Date);

                    if (target == null)
                    {
                        MessageBox.Show("Замена не найдена в БД.", "Удаление",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                        return;
                    }

                    await _api.DeleteSubstitutionAsync(target.Id);
                    Logger.Info($"Замена удалена из БД: Id={target.Id}");
                }
                else
                {
                    var schedules = await _api.GetScheduleAsync() ?? new();
                    var target = schedules.FirstOrDefault(s =>
                        s.DayOfWeek == row.DayOfWeek &&
                        s.NumberPair == row.PairNumber &&
                        s.Date.Date == _weekStart.AddDays(row.DayOfWeek - 1).Date);

                    if (target == null)
                    {
                        MessageBox.Show("Занятие не найдено в БД.", "Удаление",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                        return;
                    }

                    await _api.DeleteScheduleAsync(target.Id);
                    Logger.Info($"Занятие удалено из БД: Id={target.Id}");
                }
            }
            catch (HttpRequestException ex)
            {
                Logger.Warn("Ошибка API при удалении из БД", ex);
                MessageBox.Show(
                    $"Не удалось удалить запись из БД:\n{ex.Message}\n\n" +
                    "Возможно, на запись ссылаются связанные таблицы (RESTRICT).",
                    "Удаление", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch (Exception ex)
            {
                Logger.Error("Ошибка удаления из БД", ex);
                MessageBox.Show($"Ошибка удаления:\n{ex.Message}", "Удаление",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ExportPdf_Click(object sender, RoutedEventArgs e)
        {
            if (_rows.Count == 0)
            {
                MessageBox.Show("Нет данных для экспорта.", "Экспорт",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (!ConfirmDialog.Yes($"Вы уверены, что хотите экспортировать расписание в PDF ({_rows.Count} пар)?"))
                return;

            var cells = new List<ScheduleCell>();

            foreach (var r in _rows)
            {
                var group = _groups.FirstOrDefault(g => g.Id == r.GroupId);
                var courseName = group != null ? group.Year.ToString() : "";

                cells.Add(new ScheduleCell
                {
                    DayOfWeek = r.DayOfWeek,
                    CourseName = courseName,
                    GroupName = r.GroupName,
                    PairNumber = r.PairNumber,
                    DisciplineName = r.DisciplineName,
                    TeacherName = r.TeacherName,
                    RoomNumber = r.RoomNumber,
                    IsSubstitution = r.IsSubstitution
                });
            }

            Logger.Info($"Экспорт расписания в PDF (ячеек: {cells.Count}, режим: {(_isSubstitutionMode ? "Замена" : "Расписание")})");

            PdfExporter.ExportSchedule(
                title: _isSubstitutionMode ? "Замены занятий" : "Расписание занятий",
                cells: cells,
                days: Days,
                generatedAt: DateTime.Now);
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            if (!ConfirmDialog.Yes("Вы уверены, что хотите закрыть окно составления расписания?"))
                return;

            Logger.Info("Окно составления расписания закрыто");
            Close();
        }

        // ==================== Автогенерация ====================

        private async void AutoGenerate_Click(object sender, RoutedEventArgs e)
        {
            if (SemesterStartPicker.SelectedDate is not DateTime startDate ||
                SemesterEndPicker.SelectedDate is not DateTime endDate)
            {
                MessageBox.Show("Выберите даты начала и окончания семестра.", "Автогенерация",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var start = DateOnly.FromDateTime(startDate);
            var end = DateOnly.FromDateTime(endDate);
            if (start > end)
            {
                MessageBox.Show("Дата начала семестра должна быть не позже даты окончания.", "Автогенерация",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!ConfirmDialog.Generate($"{start:dd.MM.yyyy} — {end:dd.MM.yyyy}"))
                return;

            try
            {
                var request = new GenerateScheduleRequestDto
                {
                    AcademicTermNumber = 1,
                    SemesterStart = start,
                    SemesterEnd = end,
                    TimeSlots = _allSectors.Select(sl => new TimeSlotDto
                    {
                        Id = sl.Id,
                        Name = sl.Name,
                        SectorName = sl.SectorName,
                        NumberPair = NumberOfPair(sl),
                        StartTime = TimeOnly.FromTimeSpan(sl.StartTime),
                        EndTime = TimeOnly.FromTimeSpan(sl.EndTime)
                    }).ToList()
                };

                var result = await _api.GenerateScheduleAsync(request);
                if (result == null)
                {
                    MessageBox.Show("Сервер не вернул результат генерации.", "Автогенерация",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                _rows.Clear();
                int skipped = 0;
                foreach (var lesson in result.Lessons)
                {
                    var group = _groups.FirstOrDefault(g => g.Id == lesson.GroupId);
                    var teacher = _teachers.FirstOrDefault(t => t.Id == lesson.TeacherId);
                    var discipline = _disciplines.FirstOrDefault(d => d.Id == lesson.DisciplineId);
                    var room = _rooms.FirstOrDefault(r => r.Id == lesson.RoomId);
                    var sector = _allSectors.FirstOrDefault(x => x.Id == lesson.TimeSlotId);
                    var ts = _teacherSubjects.FirstOrDefault(x =>
                        x.TeacherId == lesson.TeacherId &&
                        x.GroupId == lesson.GroupId &&
                        x.DisciplinesId == lesson.DisciplineId);

                    if (group == null || teacher == null || discipline == null ||
                        room == null || sector == null || ts == null)
                    {
                        skipped++;
                        continue;
                    }

                    int dayOfWeek = (int)lesson.Date.DayOfWeek;
                    if (dayOfWeek == 0) dayOfWeek = 7;
                    if (dayOfWeek > Days.Length) { skipped++; continue; }

                    _rows.Add(new ScheduleRow
                    {
                        DayOfWeek = dayOfWeek,
                        DayName = Days[dayOfWeek - 1],
                        PairNumber = NumberOfPair(sector),
                        SectorName = sector.SectorName,
                        GroupId = group.Id,
                        GroupName = group.Name,
                        TeacherSubjectId = ts.Id,
                        TeacherId = teacher.Id,
                        TeacherName = BuildTeacherName(teacher),
                        DisciplineName = discipline.Name,
                        RoomId = room.Id,
                        RoomNumber = room.Number,
                        RoomCountPlace = room.CountPlace,
                        GroupCount = group.Count,
                        GroupScope = ConvertGroupPart(lesson.GroupPart),
                        TypeWeek = TypeWeek.EveryWeek,
                        PairType = ConvertLessonType(lesson.Type),
                        IsSubstitution = _isSubstitutionMode
                    });
                }

                Build();

                var msg = $"Статус: {result.Status}\n" +
                          $"Занятий: {result.Lessons.Count}\n" +
                          $"Пропущено при сопоставлении: {skipped}\n" +
                          $"Неразмещённых задач: {result.UnplacedTasks.Count}\n" +
                          $"Конфликтов: {result.Conflicts.Count}";
                if (result.Conflicts.Count > 0)
                    msg += "\n\n" + string.Join("\n", result.Conflicts
                        .Take(10)
                        .Select(c => $"{c.Code}: {c.Message}"));

                MessageBox.Show(msg, "Автогенерация",
                    MessageBoxButton.OK,
                    result.Status == "Failed" ? MessageBoxImage.Warning : MessageBoxImage.Information);

                Logger.Info($"Автогенерация: статус={result.Status}, занятий={result.Lessons.Count}, " +
                            $"неразмещённых={result.UnplacedTasks.Count}, конфликтов={result.Conflicts.Count}, " +
                            $"пропущено={skipped}");
            }
            catch (HttpRequestException ex)
            {
                Logger.Warn("Ошибка API при автогенерации", ex);
                MessageBox.Show($"Ошибка API:\n{ex.Message}", "Автогенерация",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                Logger.Error("Ошибка автогенерации", ex);
                MessageBox.Show($"Ошибка автогенерации:\n{ex.Message}", "Автогенерация",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private static GroupScope ConvertGroupPart(string? part) => part switch
        {
            "FirstSubgroup" => GroupScope.FirstSubgroup,
            "SecondSubgroup" => GroupScope.SecondSubgroup,
            _ => GroupScope.WholeGroup
        };

        private static PairType ConvertLessonType(string? type) => type switch
        {
            "Lecture" => PairType.LectureTime,
            "Course" => PairType.CourseTime,
            _ => PairType.PracticeTime
        };
    }
}