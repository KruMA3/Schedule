using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Data;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Share.Models;
using WPF.Services;

namespace WPF.ViewModels
{
    public partial class TeacherViewModel : ObservableObject
    {
        private readonly ApiClient _api;

        public ObservableCollection<Teacher> Items { get; } = new();
        public ICollectionView View { get; }

        [ObservableProperty] private Teacher? selected;
        [ObservableProperty] private string firstName = "";
        [ObservableProperty] private string middleName = "";
        [ObservableProperty] private string lastName = "";
        [ObservableProperty] private string email = "";
        [ObservableProperty] private string roleId = "1";
        [ObservableProperty] private string password = "";
        [ObservableProperty] private string searchText = "";
        [ObservableProperty] private bool isEditMode;
        [ObservableProperty] private string formTitle = "Новый преподаватель";

        public TeacherViewModel(ApiClient api)
        {
            _api = api;
            View = CollectionViewSource.GetDefaultView(Items);
            View.Filter = FilterItem;
        }

        partial void OnSearchTextChanged(string value) => View.Refresh();

        partial void OnSelectedChanged(Teacher? value)
        {
            if (value == null) return;
            FirstName = value.FirstName;
            MiddleName = value.MiddleName;
            LastName = value.LastName;
            Email = value.Email;
            RoleId = value.RoleId;
            Password = "";
            IsEditMode = true;
            FormTitle = $"Редактирование преподавателя #{value.Id}";
        }

        private bool FilterItem(object obj)
        {
            if (string.IsNullOrWhiteSpace(SearchText)) return true;
            if (obj is not Teacher t) return false;
            var q = SearchText.Trim().ToLower();
            return (t.LastName ?? "").ToLower().Contains(q)
                || (t.FirstName ?? "").ToLower().Contains(q)
                || (t.MiddleName ?? "").ToLower().Contains(q)
                || (t.Email ?? "").ToLower().Contains(q)
                || (t.RoleId ?? "").ToLower().Contains(q);
        }

        public async Task LoadAsync()
        {
            Items.Clear();
            var list = await _api.GetTeachersAsync();
            if (list != null) foreach (var t in list) Items.Add(t);
            View.Refresh();
        }

        [RelayCommand]
        private async Task SaveAsync()
        {
            if (string.IsNullOrWhiteSpace(LastName)) return;
            if (IsEditMode && Selected != null)
            {
                Selected.FirstName = FirstName;
                Selected.MiddleName = MiddleName;
                Selected.LastName = LastName;
                Selected.Email = Email;
                Selected.RoleId = RoleId;
                Selected.Password = Password;
                await _api.UpdateTeacherAsync(Selected.Id, Selected);
            }
            else
            {
                var created = await _api.CreateTeacherAsync(new Teacher
                {
                    FirstName = FirstName,
                    MiddleName = MiddleName,
                    LastName = LastName,
                    Email = Email,
                    RoleId = RoleId,
                    Password = Password
                });
                if (created != null) Items.Add(created);
            }
            ResetForm();
            View.Refresh();
        }

        [RelayCommand] private void Reset() { Selected = null; ResetForm(); }

        private void ResetForm()
        {
            FirstName = ""; MiddleName = ""; LastName = ""; Email = "";
            RoleId = "1"; Password = "";
            IsEditMode = false; FormTitle = "Новый преподаватель";
        }

        [RelayCommand]
        private async Task DeleteAsync()
        {
            if (Selected == null) return;
            await _api.DeleteTeacherAsync(Selected.Id);
            Items.Remove(Selected);
            Selected = null; ResetForm();
        }

        [RelayCommand]
        private void ExportPdf()
        {
            var headers = new[] { "Id", "Фамилия", "Имя", "Отчество", "Email", "RoleId" };
            var rows = View.Cast<Teacher>().Select(t => new[]
            {
                t.Id.ToString(), t.LastName, t.FirstName, t.MiddleName,
                t.Email, t.RoleId ?? ""
            }).ToList();
            PdfExporter.Export("Преподаватели", headers, rows);
        }
    }
}