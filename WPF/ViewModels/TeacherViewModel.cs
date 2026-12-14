using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Share.Models;
using System.Collections.ObjectModel;
using System.Data;
using System.Windows.Controls.Primitives;
using WPF.Services;

namespace WPF.ViewModels
{
    public partial class TeacherViewModel : ObservableObject
    {
        private readonly ApiClient _api;

        public ObservableCollection<Teacher> Items { get; } = new();

        [ObservableProperty] private Teacher? selected;
        [ObservableProperty] private string firstName = "";
        [ObservableProperty] private string middleName = "";
        [ObservableProperty] private string lastName = "";
        [ObservableProperty] private string email = "";
        [ObservableProperty] private string role = "Преподаватель";
        [ObservableProperty] private string password = "";

        public TeacherViewModel(ApiClient api) => _api = api;

        public async Task LoadAsync()
        {
            Items.Clear();
            var list = await _api.GetTeachersAsync();
            if (list != null) foreach (var t in list) Items.Add(t);
        }

        [RelayCommand]
        private async Task AddAsync()
        {
            if (string.IsNullOrWhiteSpace(LastName)) return;
            var created = await _api.CreateTeacherAsync(new Teacher
            {
                FirstName = FirstName,
                MiddleName = MiddleName,
                LastName = LastName,
                Email = Email,
                Role = Role,
                Password = Password
            });
            if (created != null) Items.Add(created);
            FirstName = ""; MiddleName = ""; LastName = ""; Email = ""; Password = "";
        }

        [RelayCommand]
        private async Task DeleteAsync()
        {
            if (Selected == null) return;
            await _api.DeleteTeacherAsync(Selected.Id);
            Items.Remove(Selected);
            Selected = null;
        }
    }
}