using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Share.Models;
using System.Collections.ObjectModel;
using System.Windows.Controls.Primitives;
using WPF.Services;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace WPF.ViewModels
{
    public partial class RoomsViewModel : ObservableObject
    {
        private readonly ApiClient _api;

        public ObservableCollection<Rooms> Items { get; } = new();

        [ObservableProperty] private Rooms? selected;
        [ObservableProperty] private string number = "";
        [ObservableProperty] private int countPlace = 0;
        [ObservableProperty] private int typeRoomsId = 1;
        [ObservableProperty] private int sectorsId = 1;

        public RoomsViewModel(ApiClient api) => _api = api;

        public async Task LoadAsync()
        {
            Items.Clear();
            var list = await _api.GetRoomsAsync();
            if (list != null) foreach (var r in list) Items.Add(r);
        }

        [RelayCommand]
        private async Task AddAsync()
        {
            if (string.IsNullOrWhiteSpace(Number)) return;
            var created = await _api.CreateRoomAsync(new Rooms
            {
                Number = Number,
                CountPlace = CountPlace,
                TypeRoomsId = TypeRoomsId,
                SectorsId = SectorsId
            });
            if (created != null) Items.Add(created);
            Number = ""; CountPlace = 0;
        }

        [RelayCommand]
        private async Task DeleteAsync()
        {
            if (Selected == null) return;
            await _api.DeleteRoomAsync(Selected.Id);
            Items.Remove(Selected);
            Selected = null;
        }
    }
}