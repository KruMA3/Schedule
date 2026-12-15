using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Data;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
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
        [ObservableProperty] private int roomsId = 1;
        [ObservableProperty] private int teacherSubjectsId = 1;
        [ObservableProperty] private int numberPair = 1;
        [ObservableProperty] private int academicTerm = 1;
        [ObservableProperty] private string pairType = "WholeGroup";
        [ObservableProperty] private int dayOfWeek = 1;
        [ObservableProperty] private string typeWeek = "EveryWeek";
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
            RoomsId = value.RoomsId;
            TeacherSubjectsId = value.TeacherSubjectsId;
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
                || s.RoomsId.ToString().Contains(q)
                || s.TeacherSubjectsId.ToString().Contains(q)
                || s.NumberPair.ToString().Contains(q)
                || (s.PairType ?? "").ToLower().Contains(q)
                || (s.TypeWeek ?? "").ToLower().Contains(q)
                || s.Date.ToString("dd.MM.yyyy").Contains(q);
        }

        public async Task LoadAsync()
        {
            Items.Clear();
            var list = await _api.GetScheduleAsync();
            if (list != null) foreach (var s in list) Items.Add(s);
            View.Refresh();
        }

        [RelayCommand]
        private async Task SaveAsync()
        {
            if (IsEditMode && Selected != null)
            {
                Selected.RoomsId = RoomsId;
                Selected.TeacherSubjectsId = TeacherSubjectsId;
                Selected.NumberPair = NumberPair;
                Selected.AcademicTerm = AcademicTerm;
                Selected.PairType = PairType;
                Selected.DayOfWeek = DayOfWeek;
                Selected.TypeWeek = TypeWeek;
                Selected.Date = Date;
                await _api.UpdateScheduleAsync(Selected.Id, Selected);
            }
            else
            {
                var created = await _api.CreateScheduleAsync(new Schedule
                {
                    RoomsId = RoomsId,
                    TeacherSubjectsId = TeacherSubjectsId,
                    NumberPair = NumberPair,
                    AcademicTerm = AcademicTerm,
                    PairType = PairType,
                    DayOfWeek = DayOfWeek,
                    TypeWeek = TypeWeek,
                    Date = Date
                });
                if (created != null) Items.Add(created);
            }
            ResetForm();
            View.Refresh();
        }

        [RelayCommand] private void Reset() { Selected = null; ResetForm(); }

        private void ResetForm()
        {
            RoomsId = 1; TeacherSubjectsId = 1; NumberPair = 1; AcademicTerm = 1;
            PairType = "WholeGroup"; DayOfWeek = 1; TypeWeek = "EveryWeek";
            Date = DateTime.Today;
            IsEditMode = false; FormTitle = "Новое занятие";
        }

        [RelayCommand]
        private async Task DeleteAsync()
        {
            if (Selected == null) return;
            await _api.DeleteScheduleAsync(Selected.Id);
            Items.Remove(Selected);
            Selected = null; ResetForm();
        }

        [RelayCommand]
        private void ExportPdf()
        {
            var headers = new[] { "Id", "Аудитория", "Преподаватель", "Пара", "Семестр",
                                  "Тип пары", "День", "Неделя", "Дата" };
            var rows = View.Cast<Schedule>().Select(s => new[]
            {
                s.Id.ToString(), s.RoomsId.ToString(), s.TeacherSubjectsId.ToString(),
                s.NumberPair.ToString(), s.AcademicTerm.ToString(), s.PairType,
                s.DayOfWeek.ToString(), s.TypeWeek, s.Date.ToString("dd.MM.yyyy")
            }).ToList();
            PdfExporter.Export("Расписание", headers, rows);
        }
    }
}