using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Share.Models;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Net.Http;
using System.Windows;
using System.Windows.Data;
using WPF.Services;

namespace WPF.ViewModels
{
    public partial class DisciplinesViewModel : ObservableObject
    {
        private readonly ApiClient _api;

        public ObservableCollection<Disciplines> Items { get; } = new();
        public ICollectionView View { get; }

        [ObservableProperty] private Disciplines? selected;
        [ObservableProperty] private string name = "";
        [ObservableProperty] private string code = "";
        [ObservableProperty] private string searchText = "";
        [ObservableProperty] private bool isEditMode;
        [ObservableProperty] private string formTitle = "Новая дисциплина";

        public DisciplinesViewModel(ApiClient api)
        {
            _api = api;
            View = CollectionViewSource.GetDefaultView(Items);
            View.Filter = FilterItem;
        }

        partial void OnSearchTextChanged(string value) => View.Refresh();

        partial void OnSelectedChanged(Disciplines? value)
        {
            if (value == null) return;
            Name = value.Name;
            Code = value.Code;
            IsEditMode = true;
            FormTitle = $"Редактирование дисциплины #{value.Id}";
        }

        private bool FilterItem(object obj)
        {
            if (string.IsNullOrWhiteSpace(SearchText)) return true;
            if (obj is not Disciplines d) return false;
            var q = SearchText.Trim().ToLower();
            return (d.Name ?? "").ToLower().Contains(q)
                || (d.Code ?? "").ToLower().Contains(q);
        }

        public async Task LoadAsync()
        {
            try
            {
                Items.Clear();
                var list = await _api.GetDisciplinesAsync();
                if (list != null) foreach (var d in list) Items.Add(d);
                View.Refresh();
                Logger.Info($"Дисциплины загружены: {Items.Count}");
            }
            catch (HttpRequestException ex)
            {
                Logger.Error("Ошибка API при загрузке дисциплин", ex);
                MessageBox.Show($"Ошибка API:\n{ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                Logger.Error("Ошибка загрузки дисциплин", ex);
                MessageBox.Show($"Ошибка загрузки:\n{ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        [RelayCommand]
        private async Task SaveAsync()
        {
            if (string.IsNullOrWhiteSpace(Name))
            {
                MessageBox.Show("Название дисциплины обязательно для заполнения.", "Проверка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(Code))
            {
                MessageBox.Show("Код дисциплины обязателен для заполнения.", "Проверка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (IsEditMode && Selected != null)
            {
                if (!ConfirmDialog.Yes($"Вы уверены, что хотите сохранить изменения дисциплины «{Selected.Name}»?"))
                    return;
            }
            else
            {
                if (!ConfirmDialog.Yes($"Вы уверены, что хотите добавить дисциплину «{Name}»?"))
                    return;
            }

            try
            {
                if (IsEditMode && Selected != null)
                {
                    Selected.Name = Name;
                    Selected.Code = Code;
                    await _api.UpdateDisciplineAsync(Selected.Id, Selected);
                    Logger.Info($"Дисциплина обновлена: Id={Selected.Id}");
                }
                else
                {
                    var created = await _api.CreateDisciplineAsync(new Disciplines
                    {
                        Name = Name,
                        Code = Code,
                    });
                    if (created != null) Items.Add(created);
                    Logger.Info($"Дисциплина создана: Id={created?.Id}");
                }
                ResetForm();
                View.Refresh();
                MessageBox.Show("Дисциплина сохранена.", "Сохранение",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (HttpRequestException ex)
            {
                Logger.Warn("Ошибка API при сохранении дисциплины", ex);
                MessageBox.Show($"Ошибка API:\n{ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                Logger.Error("Ошибка сохранения дисциплины", ex);
                MessageBox.Show($"Ошибка сохранения:\n{ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        [RelayCommand] private void Reset() { Selected = null; ResetForm(); }

        private void ResetForm()
        {
            Name = ""; Code = ""; Description = ""; AssessmentCriteria = "";
            IsEditMode = false; FormTitle = "Новая дисциплина";
        }

        [RelayCommand]
        private async Task DeleteAsync()
        {
            if (Selected == null)
            {
                MessageBox.Show("Выберите дисциплину для удаления.", "Удаление",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (!ConfirmDialog.Delete($"дисциплину «{Selected.Name}»?"))
                return;

            try
            {
                await _api.DeleteDisciplineAsync(Selected.Id);
                Logger.Info($"Дисциплина удалена: Id={Selected.Id}");
                Items.Remove(Selected);
                Selected = null;
                ResetForm();
                MessageBox.Show("Дисциплина удалена.", "Удаление",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (HttpRequestException ex)
            {
                Logger.Warn("Ошибка API при удалении дисциплины", ex);
                MessageBox.Show(
                    $"Не удалось удалить дисциплину:\n{ex.Message}\n\n" +
                    "Возможно, на запись ссылаются связанные таблицы (TeacherSubjects).",
                    "Удаление", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch (Exception ex)
            {
                Logger.Error("Ошибка удаления дисциплины", ex);
                MessageBox.Show($"Ошибка удаления:\n{ex.Message}", "Удаление",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}