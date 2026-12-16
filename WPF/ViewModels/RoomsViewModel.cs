using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Data;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Share.Models;
using WPF.Services;

namespace WPF.ViewModels
{
    public partial class RoomsViewModel : ObservableObject
    {
        private readonly ApiClient _api;

        public ObservableCollection<Rooms> Items { get; } = new();
        public ICollectionView View { get; }

        [ObservableProperty] private Rooms? selected;
        [ObservableProperty] private string number = "";
        [ObservableProperty] private int countPlace = 0;
        [ObservableProperty] private int typeRoomsId = 1;
        [ObservableProperty] private int sectorsId = 1;
        [ObservableProperty] private string searchText = "";
        [ObservableProperty] private bool isEditMode;
        [ObservableProperty] private string formTitle = "Новая аудитория";

        public RoomsViewModel(ApiClient api)
        {
            _api = api;
            View = CollectionViewSource.GetDefaultView(Items);
            View.Filter = FilterItem;
        }

        partial void OnSearchTextChanged(string value) => View.Refresh();

        partial void OnSelectedChanged(Rooms? value)
        {
            if (value == null) return;
            Number = value.Number;
            CountPlace = value.CountPlace;
            TypeRoomsId = value.TypeRoomsId;
            SectorsId = value.SectorsId;
            IsEditMode = true;
            FormTitle = $"Редактирование аудитории #{value.Id}";
        }

        private bool FilterItem(object obj)
        {
            if (string.IsNullOrWhiteSpace(SearchText)) return true;
            if (obj is not Rooms r) return false;
            var q = SearchText.Trim().ToLower();
            return (r.Number ?? "").ToLower().Contains(q)
                || r.CountPlace.ToString().Contains(q)
                || r.TypeRoomsId.ToString().Contains(q)
                || r.SectorsId.ToString().Contains(q);
        }

        public async Task LoadAsync()
        {
            try
            {
                Items.Clear();
                var list = await _api.GetRoomsAsync();
                if (list != null) foreach (var r in list) Items.Add(r);
                View.Refresh();
                Logger.Info($"Аудитории загружены: {Items.Count}");
            }
            catch (Exception ex)
            {
                Logger.Error("Ошибка загрузки аудиторий", ex);
            }
        }

        [RelayCommand]
        private async Task SaveAsync()
        {
            if (string.IsNullOrWhiteSpace(Number)) return;
            try
            {
                if (IsEditMode && Selected != null)
                {
                    Selected.Number = Number;
                    Selected.CountPlace = CountPlace;
                    Selected.TypeRoomsId = TypeRoomsId;
                    Selected.SectorsId = SectorsId;
                    await _api.UpdateRoomAsync(Selected.Id, Selected);
                    Logger.Info($"Аудитория обновлена: Id={Selected.Id}");
                }
                else
                {
                    var created = await _api.CreateRoomAsync(new Rooms
                    {
                        Number = Number,
                        CountPlace = CountPlace,
                        TypeRoomsId = TypeRoomsId,
                        SectorsId = SectorsId
                    });
                    if (created != null) Items.Add(created);
                    Logger.Info($"Аудитория создана: Id={created?.Id}");
                }
                ResetForm();
                View.Refresh();
            }
            catch (Exception ex)
            {
                Logger.Error("Ошибка сохранения аудитории", ex);
            }
        }

        [RelayCommand] private void Reset() { Selected = null; ResetForm(); }

        private void ResetForm()
        {
            Number = ""; CountPlace = 0; TypeRoomsId = 1; SectorsId = 1;
            IsEditMode = false; FormTitle = "Новая аудитория";
        }

        [RelayCommand]
        private async Task DeleteAsync()
        {
            if (Selected == null) return;
            try
            {
                await _api.DeleteRoomAsync(Selected.Id);
                Logger.Info($"Аудитория удалена: Id={Selected.Id}");
                Items.Remove(Selected);
                Selected = null; ResetForm();
            }
            catch (Exception ex)
            {
                Logger.Error("Ошибка удаления аудитории", ex);
            }
        }
    }
}