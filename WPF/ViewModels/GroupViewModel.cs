using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Share.Models;
using WPF.Services;

namespace WPF.ViewModels
{
    public partial class GroupViewModel : ObservableObject
    {
        private readonly ApiClient _api;

        public ObservableCollection<Group> Items { get; } = new();

        [ObservableProperty] private Group? selected;
        [ObservableProperty] private string name = "";
        [ObservableProperty] private string specialty = "";
        [ObservableProperty] private DateTime enrollmentYear = DateTime.Today;
        [ObservableProperty] private int year = 1;
        [ObservableProperty] private int groupNumber = 1;
        [ObservableProperty] private int count = 0;

        public GroupViewModel(ApiClient api) => _api = api;

        public async Task LoadAsync()
        {
            Items.Clear();
            var list = await _api.GetGroupsAsync();
            if (list != null) foreach (var g in list) Items.Add(g);
        }

        [RelayCommand]
        private async Task AddAsync()
        {
            if (string.IsNullOrWhiteSpace(Name)) return;
            var created = await _api.CreateGroupAsync(new Group
            {
                Name = Name,
                Specialty = Specialty,
                EnrollmentYear = EnrollmentYear,
                Year = Year,
                GroupNumber = GroupNumber,
                Count = Count
            });
            if (created != null) Items.Add(created);
            Name = ""; Specialty = "";
        }

        [RelayCommand]
        private async Task DeleteAsync()
        {
            if (Selected == null) return;
            await _api.DeleteGroupAsync(Selected.Id);
            Items.Remove(Selected);
            Selected = null;
        }
    }
}