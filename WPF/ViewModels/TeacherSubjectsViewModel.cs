using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Share.Models;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Net.Http;
using System.Windows;
using System.Windows.Data;
using WPF.Services;

namespace WPF.ViewModels
{
    public partial class TeacherSubjectsViewModel : ObservableObject
    {
        private readonly ApiClient _api;

        public ObservableCollection<TeacherSubjects> Items { get; } = new();
        public ObservableCollection<Group> Groups { get; } = new();
        public ObservableCollection<Disciplines> DisciplinesList { get; } = new();
        public ObservableCollection<Teacher> TeachersList { get; } = new();
        public ICollectionView View { get; }

        [ObservableProperty] private TeacherSubjects? selected;
        [ObservableProperty] private Group? selectedGroupFilter;
        [ObservableProperty] private Group? selectedGroup;
        [ObservableProperty] private Disciplines? selectedDiscipline;
        [ObservableProperty] private Teacher? selectedTeacher;
        [ObservableProperty] private int practiceTime = 1;
        [ObservableProperty] private int lectureTime = 1;
        [ObservableProperty] private int courseTime = 1;
        [ObservableProperty] private string searchText = "";
        [ObservableProperty] private bool isEditMode;
        [ObservableProperty] private string formTitle = "Новое назначение";

        public TeacherSubjectsViewModel(ApiClient api)
        {
            _api = api;
            View = CollectionViewSource.GetDefaultView(Items);
            View.Filter = FilterItem;
        }

        partial void OnSearchTextChanged(string value) => View.Refresh();
        partial void OnSelectedGroupFilterChanged(Group? value) => View.Refresh();

        partial void OnSelectedChanged(TeacherSubjects? value)
        {
            if (value == null) return;
            SelectedDiscipline = DisciplinesList.FirstOrDefault(d => d.Id == value.DisciplinesId);
            SelectedTeacher = TeachersList.FirstOrDefault(t => t.Id == value.TeacherId);
            SelectedGroup = Groups.FirstOrDefault(g => g.Id == value.GroupId);
            PracticeTime = value.PracticeTime;
            LectureTime = value.LectureTime;
            CourseTime = value.CourseTime;
            IsEditMode = true;
            FormTitle = $"Редактирование назначения #{value.Id}";
        }

        private bool FilterItem(object obj)
        {
            if (obj is not TeacherSubjects ts) return false;

            if (SelectedGroupFilter != null && ts.GroupId != SelectedGroupFilter.Id)
                return false;

            if (string.IsNullOrWhiteSpace(SearchText)) return true;
            var q = SearchText.Trim().ToLower();
            var discipline = DisciplinesList.FirstOrDefault(d => d.Id == ts.DisciplinesId);
            var teacher = TeachersList.FirstOrDefault(t => t.Id == ts.TeacherId);
            return (discipline?.Name ?? "").ToLower().Contains(q)
                || (teacher?.LastName ?? "").ToLower().Contains(q)
                || ts.GroupId.ToString().Contains(q);
        }

        public async Task LoadAsync()
        {
            try
            {
                Items.Clear();
                var list = await _api.GetTeacherSubjectsAsync();
                if (list != null) foreach (var s in list) Items.Add(s);

                Groups.Clear();
                var groups = await _api.GetGroupsAsync();
                if (groups != null) foreach (var g in groups) Groups.Add(g);

                DisciplinesList.Clear();
                var disciplines = await _api.GetDisciplinesAsync();
                if (disciplines != null) foreach (var d in disciplines) DisciplinesList.Add(d);

                TeachersList.Clear();
                var teachers = await _api.GetTeachersAsync();
                if (teachers != null) foreach (var t in teachers) TeachersList.Add(t);

                View.Refresh();
                Logger.Info($"Назначения загружены: {Items.Count}");
            }
            catch (HttpRequestException ex)
            {
                Logger.Error("Ошибка API при загрузке назначений", ex);
                MessageBox.Show($"Ошибка API:\n{ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                Logger.Error("Ошибка загрузки назначений", ex);
                MessageBox.Show($"Ошибка загрузки:\n{ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        [RelayCommand]
        private async Task SaveAsync()
        {
            if (SelectedDiscipline == null || SelectedTeacher == null || SelectedGroup == null)
            {
                MessageBox.Show("Выберите дисциплину, преподавателя и группу.", "Проверка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (IsEditMode && Selected != null)
            {
                if (!ConfirmDialog.Yes($"Вы уверены, что хотите сохранить изменения назначения #{Selected.Id}?"))
                    return;
            }
            else
            {
                if (!ConfirmDialog.Yes($"Вы уверены, что хотите добавить назначение «{SelectedTeacher.LastName} — {SelectedDiscipline.Name} — {SelectedGroup.Name}»?"))
                    return;
            }

            try
            {
                if (IsEditMode && Selected != null)
                {
                    Selected.DisciplinesId = SelectedDiscipline.Id;
                    Selected.TeacherId = SelectedTeacher.Id;
                    Selected.GroupId = SelectedGroup.Id;
                    Selected.PracticeTime = PracticeTime;
                    Selected.LectureTime = LectureTime;
                    Selected.CourseTime = CourseTime;
                    await _api.UpdateTeacherSubjectAsync(Selected.Id, Selected);
                    Logger.Info($"Назначение обновлено: Id={Selected.Id}");
                }
                else
                {
                    var created = await _api.CreateTeacherSubjectAsync(new TeacherSubjects
                    {
                        DisciplinesId = SelectedDiscipline.Id,
                        TeacherId = SelectedTeacher.Id,
                        GroupId = SelectedGroup.Id,
                        PracticeTime = PracticeTime,
                        LectureTime = LectureTime,
                        CourseTime = CourseTime
                    });
                    if (created != null) Items.Add(created);
                    Logger.Info($"Назначение создано: Id={created?.Id}");
                }
                ResetForm();
                View.Refresh();
                MessageBox.Show("Назначение сохранено.", "Сохранение",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (HttpRequestException ex)
            {
                Logger.Warn("Ошибка API при сохранении назначения", ex);
                MessageBox.Show($"Ошибка API:\n{ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                Logger.Error("Ошибка сохранения назначения", ex);
                MessageBox.Show($"Ошибка сохранения:\n{ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        [RelayCommand] private void Reset() { Selected = null; ResetForm(); }

        private void ResetForm()
        {
            SelectedDiscipline = null;
            SelectedTeacher = null;
            SelectedGroup = null;
            PracticeTime = 1; LectureTime = 1; CourseTime = 1;
            IsEditMode = false; FormTitle = "Новое назначение";
        }

        [RelayCommand]
        private async Task DeleteAsync()
        {
            if (Selected == null)
            {
                MessageBox.Show("Выберите назначение для удаления.", "Удаление",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (!ConfirmDialog.Delete($"назначение #{Selected.Id}?"))
                return;

            try
            {
                await _api.DeleteTeacherSubjectAsync(Selected.Id);
                Logger.Info($"Назначение удалено: Id={Selected.Id}");
                Items.Remove(Selected);
                Selected = null;
                ResetForm();
                MessageBox.Show("Назначение удалено.", "Удаление",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (HttpRequestException ex)
            {
                Logger.Warn("Ошибка API при удалении назначения", ex);
                MessageBox.Show(
                    $"Не удалось удалить назначение:\n{ex.Message}\n\n" +
                    "Возможно, на запись ссылаются связанные таблицы (ScheduleTeachers/SubstitutionTeachers).",
                    "Удаление", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch (Exception ex)
            {
                Logger.Error("Ошибка удаления назначения", ex);
                MessageBox.Show($"Ошибка удаления:\n{ex.Message}", "Удаление",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}