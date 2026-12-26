using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Share.Models;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Net.Http;
using System.Windows;
using System.Windows.Data;
using WPF.Services;

namespace WPF.ViewModels
{
    public partial class SectorsViewModel : ObservableObject
    {
        private readonly ApiClient _api;

        public ObservableCollection<Sectors> Items { get; } = new();
        public ICollectionView View { get; }

        [ObservableProperty] private Sectors? selected;
        [ObservableProperty] private string sectorName = "А";
        [ObservableProperty] private string name = "";
        [ObservableProperty] private string startTimeText = "08:30";
        [ObservableProperty] private string endTimeText = "10:00";
        [ObservableProperty] private string searchText = "";
        [ObservableProperty] private bool isEditMode;
        [ObservableProperty] private string formTitle = "Новый сектор";

        public SectorsViewModel(ApiClient api)
        {
            _api = api;
            View = CollectionViewSource.GetDefaultView(Items);
            View.Filter = FilterItem;
        }

        partial void OnSearchTextChanged(string value) => View.Refresh();

        partial void OnSelectedChanged(Sectors? value)
        {
            if (value == null) return;
            SectorName = value.SectorName;
            Name = value.Name;
            StartTimeText = value.StartTime.ToString(@"hh\:mm");
            EndTimeText = value.EndTime.ToString(@"hh\:mm");
            IsEditMode = true;
            FormTitle = $"Редактирование сектора #{value.Id}";
        }

        private bool FilterItem(object obj)
        {
            if (string.IsNullOrWhiteSpace(SearchText)) return true;
            if (obj is not Sectors s) return false;
            var q = SearchText.Trim().ToLower();
            return (s.Name ?? "").ToLower().Contains(q)
                || (s.SectorName ?? "").ToLower().Contains(q);
        }

        public async Task LoadAsync()
        {
            try
            {
                Items.Clear();
                var list = await _api.GetSectorsAsync();
                if (list != null) foreach (var s in list) Items.Add(s);
                View.Refresh();
                Logger.Info($"Секторы загружены: {Items.Count}");
            }
            catch (HttpRequestException ex)
            {
                Logger.Error("Ошибка API при загрузке секторов", ex);
                MessageBox.Show($"Ошибка API:\n{ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                Logger.Error("Ошибка загрузки секторов", ex);
                MessageBox.Show($"Ошибка загрузки:\n{ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private static bool TryParseTime(string text, out TimeSpan ts)
        {
            return TimeSpan.TryParseExact(text?.Trim(), @"hh\:mm", CultureInfo.InvariantCulture, out ts)
                || TimeSpan.TryParse(text?.Trim(), CultureInfo.InvariantCulture, out ts);
        }

        [RelayCommand]
        private async Task SaveAsync()
        {
            if (string.IsNullOrWhiteSpace(Name))
            {
                MessageBox.Show("Название сектора обязательно для заполнения.", "Проверка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!TryParseTime(StartTimeText, out var start) || !TryParseTime(EndTimeText, out var end))
            {
                MessageBox.Show("Время должно быть в формате чч:мм (например, 08:30).", "Проверка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (end <= start)
            {
                MessageBox.Show("Время окончания должно быть больше времени начала.", "Проверка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (IsEditMode && Selected != null)
            {
                if (!ConfirmDialog.Yes($"Вы уверены, что хотите сохранить изменения сектора «{Selected.SectorName} — {Selected.Name}»?"))
                    return;
            }
            else
            {
                if (!ConfirmDialog.Yes($"Вы уверены, что хотите добавить сектор «{SectorName} — {Name}»?"))
                    return;
            }

            try
            {
                if (IsEditMode && Selected != null)
                {
                    Selected.SectorName = SectorName;
                    Selected.Name = Name;
                    Selected.StartTime = start;
                    Selected.EndTime = end;
                    await _api.UpdateSectorAsync(Selected.Id, Selected);
                    Logger.Info($"Сектор обновлён: Id={Selected.Id}");
                }
                else
                {
                    var created = await _api.CreateSectorAsync(new Sectors
                    {
                        SectorName = SectorName,
                        Name = Name,
                        StartTime = start,
                        EndTime = end
                    });
                    if (created != null) Items.Add(created);
                    Logger.Info($"Сектор создан: Id={created?.Id}");
                }
                ResetForm();
                View.Refresh();
                MessageBox.Show("Сектор сохранён.", "Сохранение",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (HttpRequestException ex)
            {
                Logger.Warn("Ошибка API при сохранении сектора", ex);
                MessageBox.Show($"Ошибка API:\n{ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                Logger.Error("Ошибка сохранения сектора", ex);
                MessageBox.Show($"Ошибка сохранения:\n{ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        [RelayCommand] private void Reset() { Selected = null; ResetForm(); }

        private void ResetForm()
        {
            SectorName = "А";
            Name = "";
            StartTimeText = "08:30";
            EndTimeText = "10:00";
            IsEditMode = false; FormTitle = "Новый сектор";
        }

        [RelayCommand]
        private async Task DeleteAsync()
        {
            if (Selected == null)
            {
                MessageBox.Show("Выберите сектор для удаления.", "Удаление",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (!ConfirmDialog.Delete($"сектор «{Selected.SectorName} — {Selected.Name}»?"))
                return;

            try
            {
                await _api.DeleteSectorAsync(Selected.Id);
                Logger.Info($"Сектор удалён: Id={Selected.Id}");
                Items.Remove(Selected);
                Selected = null;
                ResetForm();
                MessageBox.Show("Сектор удалён.", "Удаление",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (HttpRequestException ex)
            {
                Logger.Warn("Ошибка API при удалении сектора", ex);
                MessageBox.Show(
                    $"Не удалось удалить сектор:\n{ex.Message}\n\n" +
                    "Возможно, на запись ссылаются связанные таблицы (Rooms).",
                    "Удаление", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch (Exception ex)
            {
                Logger.Error("Ошибка удаления сектора", ex);
                MessageBox.Show($"Ошибка удаления:\n{ex.Message}", "Удаление",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}