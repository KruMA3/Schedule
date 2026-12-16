using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Data;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Share.Enum;
using Share.Models;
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
        [ObservableProperty] private PairType pairType = PairType.WholeGroup;
        [ObservableProperty] private int dayOfWeek = 1;
        [ObservableProperty] private TypeWeek typeWeek = TypeWeek.EveryWeek;
        [ObservableProperty] private DateTime date = DateTime.Today;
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
                || s.PairType.ToString().ToLower().Contains(q)
                || s.TypeWeek.ToString().ToLower().Contains(q)
                || s.Date.ToString("dd.MM.yyyy").Contains(q);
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
            catch (Exception ex)
            {
                Logger.Error("Ошибка загрузки расписания", ex);
            }
        }

        [RelayCommand]
        private async Task SaveAsync()
        {
            try
            {
                if (IsEditMode && Selected != null)
                {
                    Selected.NumberPair = NumberPair;
                    Selected.AcademicTerm = AcademicTerm;
                    Selected.PairType = PairType;
                    Selected.DayOfWeek = DayOfWeek;
                    Selected.TypeWeek = TypeWeek;
                    Selected.Date = Date;
                    await _api.UpdateScheduleAsync(Selected.Id, Selected);
                    Logger.Info($"Занятие обновлено: Id={Selected.Id}");
                }
                else
                {
                    var created = await _api.CreateScheduleAsync(new Schedule
                    {
                        NumberPair = NumberPair,
                        AcademicTerm = AcademicTerm,
                        PairType = PairType,
                        DayOfWeek = DayOfWeek,
                        TypeWeek = TypeWeek,
                        Date = Date
                    });
                    if (created != null) Items.Add(created);
                    Logger.Info($"Занятие создано: Id={created?.Id}");
                }
                ResetForm();
                View.Refresh();
            }
            catch (Exception ex)
            {
                Logger.Error("Ошибка сохранения занятия", ex);
            }
        }

        [RelayCommand] private void Reset() { Selected = null; ResetForm(); }

        private void ResetForm()
        {
            NumberPair = 1; AcademicTerm = 1;
            PairType = PairType.WholeGroup; DayOfWeek = 1; TypeWeek = TypeWeek.EveryWeek;
            Date = DateTime.Today;
            IsEditMode = false; FormTitle = "Новое занятие";
        }

        [RelayCommand]
        private async Task DeleteAsync()
        {
            if (Selected == null) return;
            try
            {
                await _api.DeleteScheduleAsync(Selected.Id);
                Logger.Info($"Занятие удалено: Id={Selected.Id}");
                Items.Remove(Selected);
                Selected = null; ResetForm();
            }
            catch (Exception ex)
            {
                Logger.Error("Ошибка удаления занятия", ex);
            }
        }
    }
}