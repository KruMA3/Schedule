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
        [ObservableProperty] private int roleId = 1;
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
                || (t.Email ?? "").ToLower().Contains(q);
        }

        public async Task LoadAsync()
        {
            try
            {
                Items.Clear();
                var list = await _api.GetTeachersAsync();
                if (list != null) foreach (var t in list) Items.Add(t);
                View.Refresh();
                Logger.Info($"Преподаватели загружены: {Items.Count}");
            }
            catch (Exception ex)
            {
                Logger.Error("Ошибка загрузки преподавателей", ex);
            }
        }

        [RelayCommand]
        private async Task SaveAsync()
        {
            if (string.IsNullOrWhiteSpace(LastName)) return;
            try
            {
                if (IsEditMode && Selected != null)
                {
                    Selected.FirstName = FirstName;
                    Selected.MiddleName = MiddleName;
                    Selected.LastName = LastName;
                    Selected.Email = Email;
                    Selected.RoleId = RoleId;
                    Selected.Password = Password;
                    await _api.UpdateTeacherAsync(Selected.Id, Selected);
                    Logger.Info($"Преподаватель обновлён: Id={Selected.Id}");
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
                    Logger.Info($"Преподаватель создан: Id={created?.Id}");
                }
                ResetForm();
                View.Refresh();
            }
            catch (Exception ex)
            {
                Logger.Error("Ошибка сохранения преподавателя", ex);
            }
        }

        [RelayCommand] private void Reset() { Selected = null; ResetForm(); }

        private void ResetForm()
        {
            FirstName = ""; MiddleName = ""; LastName = ""; Email = "";
            RoleId = 1; Password = "";
            IsEditMode = false; FormTitle = "Новый преподаватель";
        }

        [RelayCommand]
        private async Task DeleteAsync()
        {
            if (Selected == null) return;
            try
            {
                await _api.DeleteTeacherAsync(Selected.Id);
                Logger.Info($"Преподаватель удалён: Id={Selected.Id}");
                Items.Remove(Selected);
                Selected = null; ResetForm();
            }
            catch (Exception ex)
            {
                Logger.Error("Ошибка удаления преподавателя", ex);
            }
        }
    }
}