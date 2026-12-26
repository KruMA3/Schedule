using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Share.Enum;
using Share.Models;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Net.Http;
using System.Windows;
using System.Windows.Data;
using WPF.Services;

namespace WPF.ViewModels
{
    public partial class ScheduleViewModel : ObservableObject
    {
        private readonly ApiClient _api;

        public ObservableCollection<Schedule> Items { get; } = new();
        public ICollectionView View { get; }

        [ObservableProperty] private Schedule? selected;
        [ObservableProperty] private int numberPair = 1;
        [ObservableProperty] private int academicTerm = 1;
        [ObservableProperty] private GroupScope groupScope = GroupScope.WholeGroup;
        [ObservableProperty] private int dayOfWeek = 1;
        [ObservableProperty] private TypeWeek typeWeek = TypeWeek.EveryWeek;
        [ObservableProperty] private DateTime date = DateTime.Today;
        [ObservableProperty] private PairType pairType = PairType.PracticeTime;
        [ObservableProperty] private string searchText = "";
        [ObservableProperty] private bool isEditMode;
        [ObservableProperty] private string formTitle = "Новое занятие";

        public ScheduleViewModel(ApiClient api)
        {
            _api = api;
            View = CollectionViewSource.GetDefaultView(Items);
            View.Filter = FilterItem;
        }

        partial void OnSearchTextChanged(string value) => View.Refresh();

        partial void OnSelectedChanged(Schedule? value)
        {
            if (value == null) return;
            NumberPair = value.NumberPair;
            AcademicTerm = value.AcademicTerm;
            PairType = value.PairType;
            GroupScope = value.GroupScope;
            DayOfWeek = value.DayOfWeek;
            TypeWeek = value.TypeWeek;
            Date = value.Date;
            IsEditMode = true;
            FormTitle = $"Редактирование занятия #{value.Id}";
        }

        private bool FilterItem(object obj)
        {
            if (string.IsNullOrWhiteSpace(SearchText)) return true;
            if (obj is not Schedule s) return false;
            var q = SearchText.Trim().ToLower();
            return s.Id.ToString().Contains(q)
                || s.NumberPair.ToString().Contains(q)
                || s.GroupScope.ToString().ToLower().Contains(q)
                || s.TypeWeek.ToString().ToLower().Contains(q)
                || s.Date.ToString("dd.MM.yyyy").Contains(q)
                || s.PairType.ToString().ToLower().Contains(q);
        }

        public async Task LoadAsync()
        {
            try
            {
                Items.Clear();
                var list = await _api.GetScheduleAsync();
                if (list != null) foreach (var s in list) Items.Add(s);
                View.Refresh();
                Logger.Info($"Расписание загружено: {Items.Count}");
            }
            catch (HttpRequestException ex)
            {
                Logger.Error("Ошибка API при загрузке расписания", ex);
                MessageBox.Show($"Ошибка API:\n{ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                Logger.Error("Ошибка загрузки расписания", ex);
                MessageBox.Show($"Ошибка загрузки:\n{ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        [RelayCommand]
        private async Task SaveAsync()
        {
            if (NumberPair <= 0)
            {
                MessageBox.Show("Номер пары должен быть больше нуля.", "Проверка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (AcademicTerm <= 0)
            {
                MessageBox.Show("Номер семестра должен быть больше нуля.", "Проверка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (DayOfWeek < 1 || DayOfWeek > 7)
            {
                MessageBox.Show("День недели должен быть от 1 до 7.", "Проверка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (IsEditMode && Selected != null)
            {
                if (!ConfirmDialog.Yes($"Вы уверены, что хотите сохранить изменения занятия #{Selected.Id}?"))
                    return;
            }
            else
            {
                if (!ConfirmDialog.Yes("Вы уверены, что хотите добавить занятие?"))
                    return;
            }

            try
            {
                if (IsEditMode && Selected != null)
                {
                    Selected.NumberPair = NumberPair;
                    Selected.AcademicTerm = AcademicTerm;
                    Selected.GroupScope = GroupScope;
                    Selected.DayOfWeek = DayOfWeek;
                    Selected.TypeWeek = TypeWeek;
                    Selected.Date = Date;
                    Selected.PairType = PairType;
                    await _api.UpdateScheduleAsync(Selected.Id, Selected);
                    Logger.Info($"Занятие обновлено: Id={Selected.Id}");
                }
                else
                {
                    var created = await _api.CreateScheduleAsync(new Schedule
                    {
                        NumberPair = NumberPair,
                        AcademicTerm = AcademicTerm,
                        GroupScope = GroupScope,
                        DayOfWeek = DayOfWeek,
                        TypeWeek = TypeWeek,
                        Date = Date,
                        PairType = PairType
                    });
                    if (created != null) Items.Add(created);
                    Logger.Info($"Занятие создано: Id={created?.Id}");
                }
                ResetForm();
                View.Refresh();
                MessageBox.Show("Занятие сохранено.", "Сохранение",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (HttpRequestException ex)
            {
                Logger.Warn("Ошибка API при сохранении занятия", ex);
                MessageBox.Show($"Ошибка API:\n{ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                Logger.Error("Ошибка сохранения занятия", ex);
                MessageBox.Show($"Ошибка сохранения:\n{ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        [RelayCommand] private void Reset() { Selected = null; ResetForm(); }

        private void ResetForm()
        {
            NumberPair = 1;
            AcademicTerm = 1;
            GroupScope = GroupScope.WholeGroup;
            DayOfWeek = 1;
            TypeWeek = TypeWeek.EveryWeek;
            Date = DateTime.Today;
            PairType = PairType.PracticeTime;
            IsEditMode = false;
            FormTitle = "Новое занятие";
        }

        [RelayCommand]
        private async Task DeleteAsync()
        {
            if (Selected == null)
            {
                MessageBox.Show("Выберите занятие для удаления.", "Удаление",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (!ConfirmDialog.Delete($"занятие #{Selected.Id}?"))
                return;

            try
            {
                await _api.DeleteScheduleAsync(Selected.Id);
                Logger.Info($"Занятие удалено: Id={Selected.Id}");
                Items.Remove(Selected);
                Selected = null;
                ResetForm();
                MessageBox.Show("Занятие удалено.", "Удаление",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (HttpRequestException ex)
            {
                Logger.Warn("Ошибка API при удалении занятия", ex);
                MessageBox.Show(
                    $"Не удалось удалить занятие:\n{ex.Message}\n\n" +
                    "Возможно, на запись ссылаются связанные таблицы (ScheduleRooms/ScheduleTeachers).",
                    "Удаление", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch (Exception ex)
            {
                Logger.Error("Ошибка удаления занятия", ex);
                MessageBox.Show($"Ошибка удаления:\n{ex.Message}", "Удаление",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}