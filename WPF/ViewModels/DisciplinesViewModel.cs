using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Data;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Share.Models;
using WPF.Services;

namespace WPF.ViewModels
{
    public partial class DisciplinesViewModel : ObservableObject
    {
        private readonly ApiClient _api;

        public ObservableCollection<Disciplines> Items { get; } = new();
        public ICollectionView View { get; }

        [ObservableProperty] private Disciplines? selected;
        [ObservableProperty] private string name = "";
        [ObservableProperty] private string code = "";
        [ObservableProperty] private string description = "";
        [ObservableProperty] private string assessmentCriteria = "";
        [ObservableProperty] private string searchText = "";
        [ObservableProperty] private bool isEditMode;
        [ObservableProperty] private string formTitle = "Новая дисциплина";

        public DisciplinesViewModel(ApiClient api)
        {
            _api = api;
            View = CollectionViewSource.GetDefaultView(Items);
            View.Filter = FilterItem;
        }

        partial void OnSearchTextChanged(string value) => View.Refresh();

        partial void OnSelectedChanged(Disciplines? value)
        {
            if (value == null) return;
            Name = value.Name;
            Code = value.Code;
            Description = value.Description ?? "";
            AssessmentCriteria = value.AssessmentCriteria ?? "";
            IsEditMode = true;
            FormTitle = $"Редактирование дисциплины #{value.Id}";
        }

        private bool FilterItem(object obj)
        {
            if (string.IsNullOrWhiteSpace(SearchText)) return true;
            if (obj is not Disciplines d) return false;
            var q = SearchText.Trim().ToLower();
            return (d.Name ?? "").ToLower().Contains(q)
                || (d.Code ?? "").ToLower().Contains(q)
                || (d.Description ?? "").ToLower().Contains(q);
        }

        public async Task LoadAsync()
        {
            Items.Clear();
            var list = await _api.GetDisciplinesAsync();
            if (list != null) foreach (var d in list) Items.Add(d);
            View.Refresh();
        }

        [RelayCommand]
        private async Task SaveAsync()
        {
            if (string.IsNullOrWhiteSpace(Name)) return;
            if (IsEditMode && Selected != null)
            {
                Selected.Name = Name;
                Selected.Code = Code;
                Selected.Description = Description;
                Selected.AssessmentCriteria = AssessmentCriteria;
                await _api.UpdateDisciplineAsync(Selected.Id, Selected);
            }
            else
            {
                var created = await _api.CreateDisciplineAsync(new Disciplines
                {
                    Name = Name,
                    Code = Code,
                    Description = Description,
                    AssessmentCriteria = AssessmentCriteria
                });
                if (created != null) Items.Add(created);
            }
            ResetForm();
            View.Refresh();
        }

        [RelayCommand] private void Reset() { Selected = null; ResetForm(); }

        private void ResetForm()
        {
            Name = ""; Code = ""; Description = ""; AssessmentCriteria = "";
            IsEditMode = false; FormTitle = "Новая дисциплина";
        }

        [RelayCommand]
        private async Task DeleteAsync()
        {
            if (Selected == null) return;
            await _api.DeleteDisciplineAsync(Selected.Id);
            Items.Remove(Selected);
            Selected = null; ResetForm();
        }

        [RelayCommand]
        private void ExportPdf()
        {
            var headers = new[] { "Id", "Название", "Код", "Описание" };
            var rows = View.Cast<Disciplines>().Select(d => new[]
            {
                d.Id.ToString(), d.Name, d.Code, d.Description ?? ""
            }).ToList();
            PdfExporter.Export("Дисциплины", headers, rows);
        }
    }
}