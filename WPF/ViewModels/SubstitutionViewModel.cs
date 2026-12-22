using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Data;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Share.Enum;
using Share.Models;
using WPF.Services;

namespace WPF.ViewModels
{
    public partial class SubstitutionViewModel : ObservableObject
    {
        private readonly ApiClient _api;

        public ObservableCollection<Substitution> Items { get; } = new();
        public ICollectionView View { get; }

        [ObservableProperty] private Substitution? selected;
        [ObservableProperty] private int numberPair = 1;
        [ObservableProperty] private int academicTerm = 1;
        [ObservableProperty] private GroupScope groupScope = GroupScope.WholeGroup;
        [ObservableProperty] private int dayOfWeek = 1;
        [ObservableProperty] private TypeWeek typeWeek = TypeWeek.EveryWeek;
        [ObservableProperty] private DateTime date = DateTime.Today;
        [ObservableProperty] private PairType pairType = PairType.PracticeTime;
        [ObservableProperty] private string searchText = "";
        [ObservableProperty] private bool isEditMode;
        [ObservableProperty] private string formTitle = "Новая замена";

        public SubstitutionViewModel(ApiClient api)
        {
            _api = api;
            View = CollectionViewSource.GetDefaultView(Items);
            View.Filter = FilterItem;
        }

        partial void OnSearchTextChanged(string value) => View.Refresh();

        partial void OnSelectedChanged(Substitution? value)
        {
            if (value == null) return;
            NumberPair = value.NumberPair;
            AcademicTerm = value.AcademicTerm;
            PairType = value.PairType;
            GroupScope = value.GroupScope;
            DayOfWeek = value.DayOfWeek;
            TypeWeek = value.TypeWeek;
            Date = value.Date;
            IsEditMode = true;
            FormTitle = $"Редактирование замены #{value.Id}";
        }

        private bool FilterItem(object obj)
        {
            if (string.IsNullOrWhiteSpace(SearchText)) return true;
            if (obj is not Substitution s) return false;
            var q = SearchText.Trim().ToLower();
            return s.Id.ToString().Contains(q)
                || s.NumberPair.ToString().Contains(q)
                || s.GroupScope.ToString().ToLower().Contains(q)
                || s.TypeWeek.ToString().ToLower().Contains(q)
                || s.Date.ToString("dd.MM.yyyy").Contains(q)
                || s.PairType.ToString().ToLower().Contains(q);
        }

        public async Task LoadAsync()
        {
            try
            {
                Items.Clear();
                var list = await _api.GetSubstitutionsAsync();
                if (list != null) foreach (var s in list) Items.Add(s);
                View.Refresh();
                Logger.Info($"Замены загружены: {Items.Count}");
            }
            catch (Exception ex)
            {
                Logger.Error("Ошибка загрузки замен", ex);
                MessageBox.Show($"Ошибка загрузки замен:\n{ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        [RelayCommand]
        private async Task SaveAsync()
        {
            if (NumberPair <= 0)
            {
                MessageBox.Show("Номер пары должен быть больше нуля.",
                    "Проверка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (AcademicTerm <= 0)
            {
                MessageBox.Show("Номер семестра должен быть больше нуля.",
                    "Проверка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (DayOfWeek < 1 || DayOfWeek > 7)
            {
                MessageBox.Show("День недели должен быть от 1 до 7.",
                    "Проверка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                if (IsEditMode && Selected != null)
                {
                    Selected.NumberPair = NumberPair;
                    Selected.AcademicTerm = AcademicTerm;
                    Selected.GroupScope = GroupScope;
                    Selected.DayOfWeek = DayOfWeek;
                    Selected.TypeWeek = TypeWeek;
                    Selected.Date = Date;
                    Selected.PairType = PairType;
                    var ok = await _api.UpdateSubstitutionAsync(Selected.Id, Selected);
                    if (!ok)
                    {
                        MessageBox.Show("Не удалось обновить замену.",
                            "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    Logger.Info($"Замена обновлена: Id={Selected.Id}");
                }
                else
                {
                    var created = await _api.CreateSubstitutionAsync(new Substitution
                    {
                        NumberPair = NumberPair,
                        AcademicTerm = AcademicTerm,
                        GroupScope = GroupScope,
                        DayOfWeek = DayOfWeek,
                        TypeWeek = TypeWeek,
                        Date = Date,
                        PairType = PairType
                    });
                    if (created != null) Items.Add(created);
                    Logger.Info($"Замена создана: Id={created?.Id}");
                }
                ResetForm();
                View.Refresh();
            }
            catch (Exception ex)
            {
                Logger.Error("Ошибка сохранения замены", ex);
                MessageBox.Show($"Ошибка сохранения замены:\n{ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        [RelayCommand] private void Reset() { Selected = null; ResetForm(); }

        private void ResetForm()
        {
            NumberPair = 1;
            AcademicTerm = 1;
            GroupScope = GroupScope.WholeGroup;
            DayOfWeek = 1;
            TypeWeek = TypeWeek.EveryWeek;
            Date = DateTime.Today;
            PairType = PairType.PracticeTime;
            IsEditMode = false;
            FormTitle = "Новая замена";
        }

        [RelayCommand]
        private async Task DeleteAsync()
        {
            if (Selected == null) return;

            var confirm = MessageBox.Show(
                $"Удалить замену #{Selected.Id}?",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (confirm != MessageBoxResult.Yes) return;

            try
            {
                await _api.DeleteSubstitutionAsync(Selected.Id);
                Logger.Info($"Замена удалена: Id={Selected.Id}");
                Items.Remove(Selected);
                Selected = null;
                ResetForm();
            }
            catch (Exception ex)
            {
                Logger.Error("Ошибка удаления замены", ex);
                MessageBox.Show($"Не удалось удалить замену:\n{ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}