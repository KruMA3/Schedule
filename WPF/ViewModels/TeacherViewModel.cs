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
    public partial class TeacherViewModel : ObservableObject
    {
        private readonly ApiClient _api;

        public ObservableCollection<Teacher> Items { get; } = new();
        public ICollectionView View { get; }

        [ObservableProperty] private Teacher? selected;
        [ObservableProperty] private string searchText = "";
        [ObservableProperty] private bool isBusy;

        public TeacherViewModel(ApiClient api)
        {
            _api = api;
            View = CollectionViewSource.GetDefaultView(Items);
            View.Filter = FilterItem;
        }

        partial void OnSearchTextChanged(string value) => View.Refresh();

        private bool FilterItem(object obj)
        {
            if (string.IsNullOrWhiteSpace(SearchText)) return true;
            if (obj is not Teacher t) return false;
            var q = SearchText.Trim().ToLower();
            return (t.LastName ?? "").ToLower().Contains(q)
                || (t.FirstName ?? "").ToLower().Contains(q)
                || (t.MiddleName ?? "").ToLower().Contains(q);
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
            catch (HttpRequestException ex)
            {
                Logger.Error("Ошибка API при загрузке преподавателей", ex);
                MessageBox.Show($"Ошибка API:\n{ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                Logger.Error("Ошибка загрузки преподавателей", ex);
                MessageBox.Show($"Ошибка загрузки:\n{ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        [RelayCommand]
        private async Task SynchronizeAsync()
        {
            if (!ConfirmDialog.Yes("Вы уверены, что хотите запустить синхронизацию преподавателей с внешним API?"))
                return;

            IsBusy = true;
            try
            {
                var result = await _api.SynchronizeTeachersAsync();
                if (result != null)
                {
                    Logger.Info($"Синхронизация: added={result.Added}, updated={result.Updated}, skipped={result.Skipped}");
                    MessageBox.Show(
                        $"Синхронизация завершена.\nДобавлено: {result.Added}\nОбновлено: {result.Updated}\nПропущено: {result.Skipped}",
                        "Синхронизация", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                await LoadAsync();
            }
            catch (HttpRequestException ex)
            {
                Logger.Error("Ошибка API при синхронизации преподавателей", ex);
                MessageBox.Show($"Ошибка API:\n{ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                Logger.Error("Ошибка синхронизации преподавателей", ex);
                MessageBox.Show($"Ошибка синхронизации:\n{ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}