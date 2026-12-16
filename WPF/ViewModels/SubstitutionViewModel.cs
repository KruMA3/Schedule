using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Data;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Share.Models;
using WPF.Services;

namespace WPF.ViewModels
{
    public partial class SubstitutionViewModel : ObservableObject
    {
        private readonly ApiClient _api;

        public ObservableCollection<Substitution> Items { get; } = new();
        public ICollectionView View { get; }

        [ObservableProperty] private Substitution? selected;
        [ObservableProperty] private int numberPair = 1;
        [ObservableProperty] private int academicTerm = 1;
        [ObservableProperty] private string pairType = "WholeGroup";
        [ObservableProperty] private int dayOfWeek = 1;
        [ObservableProperty] private string typeWeek = "EveryWeek";
        [ObservableProperty] private DateTime date = DateTime.Today;
        [ObservableProperty] private string searchText = "";
        [ObservableProperty] private bool isEditMode;
        [ObservableProperty] private string formTitle = "Новая замена";

        public SubstitutionViewModel(ApiClient api)
        {
            _api = api;
            View = CollectionViewSource.GetDefaultView(Items);
            View.Filter = FilterItem;
        }

        partial void OnSearchTextChanged(string value) => View.Refresh();

        partial void OnSelectedChanged(Substitution? value)
        {
            if (value == null) return;
            NumberPair = value.NumberPair;
            AcademicTerm = value.AcademicTerm;
            PairType = PairType;
            DayOfWeek = value.DayOfWeek;
            TypeWeek = TypeWeek;
            Date = value.Date;
            IsEditMode = true;
            FormTitle = $"Редактирование замены #{value.Id}";
        }

        private bool FilterItem(object obj)
        {
            if (string.IsNullOrWhiteSpace(SearchText)) return true;
            if (obj is not Substitution s) return false;
            var q = SearchText.Trim().ToLower();
            return s.Id.ToString().Contains(q)
                || s.NumberPair.ToString().Contains(q)
                || s.PairType.ToString().Contains(q)
                || s.TypeWeek.ToString().Contains(q)
                || s.Date.ToString("dd.MM.yyyy").Contains(q);
        }

        public async Task LoadAsync()
        {
            Items.Clear();
            var list = await _api.GetSubstitutionsAsync();
            if (list != null) foreach (var s in list) Items.Add(s);
            View.Refresh();
        }

        [RelayCommand]
        private async Task SaveAsync()
        {
            if (IsEditMode && Selected != null)
            {
                Selected.NumberPair = NumberPair;
                Selected.AcademicTerm = AcademicTerm;
                PairType = PairType;
                Selected.DayOfWeek = DayOfWeek;
                TypeWeek = TypeWeek;
                Selected.Date = Date;
                await _api.UpdateSubstitutionAsync(Selected.Id, Selected);
            }
            else
            {
                var created = await _api.CreateSubstitutionAsync(new Substitution
                {
                    NumberPair = NumberPair,
                    AcademicTerm = AcademicTerm,
                    PairType = Selected.PairType,
                    DayOfWeek = DayOfWeek,
                    TypeWeek = Selected.TypeWeek,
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
            NumberPair = 1; AcademicTerm = 1;
            PairType = "WholeGroup"; DayOfWeek = 1; TypeWeek = "EveryWeek";
            Date = DateTime.Today;
            IsEditMode = false; FormTitle = "Новая замена";
        }

        [RelayCommand]
        private async Task DeleteAsync()
        {
            if (Selected == null) return;
            await _api.DeleteSubstitutionAsync(Selected.Id);
            Items.Remove(Selected);
            Selected = null; ResetForm();
        }

        [RelayCommand]
        private void ExportPdf()
        {
            var headers = new[] { "Id", "Пара", "Семестр", "Тип пары", "День", "Неделя", "Дата" };
            var rows = View.Cast<Substitution>().Select(s => new[]
            {
                s.Id.ToString(), s.NumberPair.ToString(), s.AcademicTerm.ToString(),
                s.PairType.ToString(),
                s.DayOfWeek.ToString(), 
                s.TypeWeek.ToString(),
                s.Date.ToString("dd.MM.yyyy")
            }).ToList();
            PdfExporter.Export("Замены", headers, rows);
        }
    }
}