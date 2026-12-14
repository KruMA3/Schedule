using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Share.Models;
using System.Collections.ObjectModel;
using System.Windows.Controls.Primitives;
using System.Xml.Linq;
using WPF.Services;

namespace WPF.ViewModels
{
    public partial class SectorsViewModel : ObservableObject
    {
        private readonly ApiClient _api;

        public ObservableCollection<Sectors> Items { get; } = new();

        [ObservableProperty] private Sectors? selected;
        [ObservableProperty] private string name = "";
        [ObservableProperty] private TimeSpan startTime = new(8, 0, 0);
        [ObservableProperty] private TimeSpan endTime = new(9, 30, 0);

        public SectorsViewModel(ApiClient api) => _api = api;

        public async Task LoadAsync()
        {
            Items.Clear();
            var list = await _api.GetSectorsAsync();
            if (list != null) foreach (var s in list) Items.Add(s);
        }

        [RelayCommand]
        private async Task AddAsync()
        {
            if (string.IsNullOrWhiteSpace(Name)) return;
            var created = await _api.CreateSectorAsync(new Sectors
            {
                Name = Name,
                StartTime = StartTime,
                EndTime = EndTime
            });
            if (created != null) Items.Add(created);
            Name = "";
        }

        [RelayCommand]
        private async Task DeleteAsync()
        {
            if (Selected == null) return;
            await _api.DeleteSectorAsync(Selected.Id);
            Items.Remove(Selected);
            Selected = null;
        }
    }
}