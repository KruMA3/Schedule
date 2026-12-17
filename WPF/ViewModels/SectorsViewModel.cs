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
        [ObservableProperty] private string sectorName = "А";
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
            SectorName = value.SectorName;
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
            return (s.Name ?? "").ToLower().Contains(q)
                || (s.SectorName ?? "").ToLower().Contains(q);
        }

        public async Task LoadAsync()
        {
            try
            {
                Items.Clear();
                var list = await _api.GetSectorsAsync();
                if (list != null) foreach (var s in list) Items.Add(s);
                View.Refresh();
                Logger.Info($"Секторы загружены: {Items.Count}");
            }
            catch (Exception ex)
            {
                Logger.Error("Ошибка загрузки секторов", ex);
            }
        }

        [RelayCommand]
        private async Task SaveAsync()
        {
            if (string.IsNullOrWhiteSpace(Name)) return;
            try
            {
                if (IsEditMode && Selected != null)
                {
                    Selected.SectorName = SectorName;
                    Selected.Name = Name;
                    Selected.StartTime = StartTime;
                    Selected.EndTime = EndTime;
                    await _api.UpdateSectorAsync(Selected.Id, Selected);
                    Logger.Info($"Сектор обновлён: Id={Selected.Id}");
                }
                else
                {
                    var created = await _api.CreateSectorAsync(new Sectors
                    {
                        SectorName = SectorName,
                        Name = Name,
                        StartTime = StartTime,
                        EndTime = EndTime
                    });
                    if (created != null) Items.Add(created);
                    Logger.Info($"Сектор создан: Id={created?.Id}");
                }
                ResetForm();
                View.Refresh();
            }
            catch (Exception ex)
            {
                Logger.Error("Ошибка сохранения сектора", ex);
            }
        }

        [RelayCommand] private void Reset() { Selected = null; ResetForm(); }

        private void ResetForm()
        {
            SectorName = "А";
            Name = ""; StartTime = new(8, 30, 0); EndTime = new(10, 0, 0);
            IsEditMode = false; FormTitle = "Новый сектор";
        }

        [RelayCommand]
        private async Task DeleteAsync()
        {
            if (Selected == null) return;
            try
            {
                await _api.DeleteSectorAsync(Selected.Id);
                Logger.Info($"Сектор удалён: Id={Selected.Id}");
                Items.Remove(Selected);
                Selected = null; ResetForm();
            }
            catch (Exception ex)
            {
                Logger.Error("Ошибка удаления сектора", ex);
            }
        }
    }
}