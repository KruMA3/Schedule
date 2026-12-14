using System.Collections.ObjectModel;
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

        [ObservableProperty] private Disciplines? selected;
        [ObservableProperty] private string name = "";
        [ObservableProperty] private string code = "";

        public DisciplinesViewModel(ApiClient api) => _api = api;

        public async Task LoadAsync()
        {
            Items.Clear();
            var list = await _api.GetDisciplinesAsync();
            if (list != null) foreach (var d in list) Items.Add(d);
        }

        [RelayCommand]
        private async Task AddAsync()
        {
            if (string.IsNullOrWhiteSpace(Name)) return;
            var created = await _api.CreateDisciplineAsync(new Disciplines { Name = Name, Code = Code });
            if (created != null) Items.Add(created);
            Name = ""; Code = "";
        }

        [RelayCommand]
        private async Task DeleteAsync()
        {
            if (Selected == null) return;
            await _api.DeleteDisciplineAsync(Selected.Id);
            Items.Remove(Selected);
            Selected = null;
        }
    }
}