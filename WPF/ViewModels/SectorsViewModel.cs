using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Data;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Share.Models;
using WPF.Services;

namespace WPF.ViewModels
{
    public partial class SectorsViewModel : ObservableObject
    {
        private readonly ApiClient _api;

        public ObservableCollection<Sectors> Items { get; } = new();
        public ICollectionView View { get; }

        [ObservableProperty] private Sectors? selected;
        [ObservableProperty] private string name = "";
        [ObservableProperty] private TimeSpan startTime = new(8, 30, 0);
        [ObservableProperty] private TimeSpan endTime = new(10, 0, 0);
        [ObservableProperty] private string searchText = "";
        [ObservableProperty] private bool isEditMode;
        [ObservableProperty] private string formTitle = "Новый сектор";

        public SectorsViewModel(ApiClient api)
        {
            _api = api;
            View = CollectionViewSource.GetDefaultView(Items);
            View.Filter = FilterItem;
        }

        partial void OnSearchTextChanged(string value) => View.Refresh();

        partial void OnSelectedChanged(Sectors? value)
        {
            if (value == null) return;
            Name = value.Name;
            StartTime = value.StartTime;
            EndTime = value.EndTime;
            IsEditMode = true;
            FormTitle = $"Редактирование сектора #{value.Id}";
        }

        private bool FilterItem(object obj)
        {
            if (string.IsNullOrWhiteSpace(SearchText)) return true;
            if (obj is not Sectors s) return false;
            var q = SearchText.Trim().ToLower();
            return (s.Name ?? "").ToLower().Contains(q);
        }

        public async Task LoadAsync()
        {
            Items.Clear();
            var list = await _api.GetSectorsAsync();
            if (list != null) foreach (var s in list) Items.Add(s);
            View.Refresh();
        }

        [RelayCommand]
        private async Task SaveAsync()
        {
            if (string.IsNullOrWhiteSpace(Name)) return;
            if (IsEditMode && Selected != null)
            {
                Selected.Name = Name;
                Selected.StartTime = StartTime;
                Selected.EndTime = EndTime;
                await _api.UpdateSectorAsync(Selected.Id, Selected);
            }
            else
            {
                var created = await _api.CreateSectorAsync(new Sectors
                {
                    Name = Name,
                    StartTime = StartTime,
                    EndTime = EndTime
                });
                if (created != null) Items.Add(created);
            }
            ResetForm();
            View.Refresh();
        }

        [RelayCommand] private void Reset() { Selected = null; ResetForm(); }

        private void ResetForm()
        {
            Name = ""; StartTime = new(8, 30, 0); EndTime = new(10, 0, 0);
            IsEditMode = false; FormTitle = "Новый сектор";
        }

        [RelayCommand]
        private async Task DeleteAsync()
        {
            if (Selected == null) return;
            await _api.DeleteSectorAsync(Selected.Id);
            Items.Remove(Selected);
            Selected = null; ResetForm();
        }

        [RelayCommand]
        private void ExportPdf()
        {
            var headers = new[] { "Id", "Название", "Начало", "Конец" };
            var rows = View.Cast<Sectors>().Select(s => new[]
            {
                s.Id.ToString(), s.Name,
                s.StartTime.ToString(@"hh\:mm"), s.EndTime.ToString(@"hh\:mm")
            }).ToList();
            PdfExporter.Export("Секторы", headers, rows);
        }
    }
}