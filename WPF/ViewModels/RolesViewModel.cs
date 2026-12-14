using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Share.Models;
using System.Collections.ObjectModel;
using System.Windows.Controls.Primitives;
using System.Xml.Linq;
using WPF.Services;

namespace WPF.ViewModels
{
    public partial class RolesViewModel : ObservableObject
    {
        private readonly ApiClient _api;

        public ObservableCollection<Roles> Items { get; } = new();

        [ObservableProperty] private Roles? selected;
        [ObservableProperty] private string name = "";

        public RolesViewModel(ApiClient api) => _api = api;

        public async Task LoadAsync()
        {
            Items.Clear();
            var list = await _api.GetRolesAsync();
            if (list != null) foreach (var r in list) Items.Add(r);
        }

        [RelayCommand]
        private async Task AddAsync()
        {
            if (string.IsNullOrWhiteSpace(Name)) return;
            var created = await _api.CreateRoleAsync(new Roles { Name = Name });
            if (created != null) Items.Add(created);
            Name = "";
        }

        [RelayCommand]
        private async Task DeleteAsync()
        {
            if (Selected == null) return;
            await _api.DeleteRoleAsync(Selected.Id);
            Items.Remove(Selected);
            Selected = null;
        }
    }
}