using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Data;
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
        public ICollectionView View { get; }

        [ObservableProperty] private Group? selected;
        [ObservableProperty] private string name = "";
        [ObservableProperty] private string specialty = "";
        [ObservableProperty] private DateTime enrollmentYear = DateTime.Today;
        [ObservableProperty] private int year = 1;
        [ObservableProperty] private int groupNumber = 1;
        [ObservableProperty] private int count = 0;
        [ObservableProperty] private string searchText = "";
        [ObservableProperty] private bool isEditMode;
        [ObservableProperty] private string formTitle = "Новая группа";

        public GroupViewModel(ApiClient api)
        {
            _api = api;
            View = CollectionViewSource.GetDefaultView(Items);
            View.Filter = FilterItem;
        }

        partial void OnSearchTextChanged(string value) => View.Refresh();

        partial void OnSelectedChanged(Group? value)
        {
            if (value == null) return;
            Name = value.Name;
            Specialty = value.Specialty;
            EnrollmentYear = value.EnrollmentYear;
            Year = value.Year;
            GroupNumber = value.GroupNumber;
            Count = value.Count;
            IsEditMode = true;
            FormTitle = $"Редактирование группы #{value.Id}";
        }

        private bool FilterItem(object obj)
        {
            if (string.IsNullOrWhiteSpace(SearchText)) return true;
            if (obj is not Group g) return false;
            var q = SearchText.Trim().ToLower();
            return (g.Name ?? "").ToLower().Contains(q)
                || (g.Specialty ?? "").ToLower().Contains(q)
                || g.Year.ToString().Contains(q)
                || g.GroupNumber.ToString().Contains(q);
        }

        public async Task LoadAsync()
        {
            try
            {
                Items.Clear();
                var list = await _api.GetGroupsAsync();
                if (list != null) foreach (var g in list) Items.Add(g);
                View.Refresh();
                Logger.Info($"Группы загружены: {Items.Count}");
            }
            catch (Exception ex)
            {
                Logger.Error("Ошибка загрузки групп", ex);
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
                    Selected.Name = Name;
                    Selected.Specialty = Specialty;
                    Selected.EnrollmentYear = EnrollmentYear;
                    Selected.Year = Year;
                    Selected.GroupNumber = GroupNumber;
                    Selected.Count = Count;
                    await _api.UpdateGroupAsync(Selected.Id, Selected);
                    Logger.Info($"Группа обновлена: Id={Selected.Id}");
                }
                else
                {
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
                    Logger.Info($"Группа создана: Id={created?.Id}");
                }
                ResetForm();
                View.Refresh();
            }
            catch (Exception ex)
            {
                Logger.Error("Ошибка сохранения группы", ex);
            }
        }

        [RelayCommand] private void Reset() { Selected = null; ResetForm(); }

        private void ResetForm()
        {
            Name = ""; Specialty = ""; EnrollmentYear = DateTime.Today;
            Year = 1; GroupNumber = 1; Count = 0;
            IsEditMode = false; FormTitle = "Новая группа";
        }

        [RelayCommand]
        private async Task DeleteAsync()
        {
            if (Selected == null) return;
            try
            {
                await _api.DeleteGroupAsync(Selected.Id);
                Logger.Info($"Группа удалена: Id={Selected.Id}");
                Items.Remove(Selected);
                Selected = null; ResetForm();
            }
            catch (Exception ex)
            {
                Logger.Error("Ошибка удаления группы", ex);
            }
        }
    }
}