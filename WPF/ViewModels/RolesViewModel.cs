using CommunityToolkit.Mvvm.ComponentModel;
using Share.Models;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Net.Http;
using System.Windows;
using System.Windows.Data;
using WPF.Services;

namespace WPF.ViewModels
{
    public partial class RolesViewModel : ObservableObject
    {
        private readonly ApiClient _api;

        public ObservableCollection<Roles> Items { get; } = new();
        public ICollectionView View { get; }

        [ObservableProperty] private string searchText = "";

        public RolesViewModel(ApiClient api)
        {
            _api = api;
            View = CollectionViewSource.GetDefaultView(Items);
            View.Filter = FilterItem;
        }

        partial void OnSearchTextChanged(string value) => View.Refresh();

        private bool FilterItem(object obj)
        {
            if (string.IsNullOrWhiteSpace(SearchText)) return true;
            if (obj is not Roles r) return false;
            var q = SearchText.Trim().ToLower();
            return (r.Name ?? "").ToLower().Contains(q) || r.Id.ToString().Contains(q);
        }

        public async Task LoadAsync()
        {
            try
            {
                Items.Clear();
                var list = await _api.GetRolesAsync();
                if (list != null) foreach (var r in list) Items.Add(r);
                View.Refresh();
                Logger.Info($"Роли загружены: {Items.Count}");
            }
            catch (HttpRequestException ex)
            {
                Logger.Error("Ошибка API при загрузке ролей", ex);
                MessageBox.Show($"Ошибка API:\n{ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                Logger.Error("Ошибка загрузки ролей", ex);
                MessageBox.Show($"Ошибка загрузки:\n{ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}