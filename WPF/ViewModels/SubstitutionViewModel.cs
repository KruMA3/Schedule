using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Share.Models;
using System.Collections.ObjectModel;
using System.Diagnostics.Eventing.Reader;
using System.Windows.Controls.Primitives;
using WPF.Services;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace WPF.ViewModels
{
    public partial class SubstitutionViewModel : ObservableObject
    {
        private readonly ApiClient _api;

        public ObservableCollection<Substitution> Items { get; } = new();

        [ObservableProperty] private Substitution? selected;
        [ObservableProperty] private int roomsId = 1;
        [ObservableProperty] private int teacherSubjectsId = 1;
        [ObservableProperty] private int numberPair = 1;
        [ObservableProperty] private int academicTerm = 1;
        [ObservableProperty] private string pairType = "0";
        [ObservableProperty] private int dayOfWeek = 1;
        [ObservableProperty] private string typeWeek = "0";
        [ObservableProperty] private DateTime date = DateTime.Today;

        public SubstitutionViewModel(ApiClient api) => _api = api;

        public async Task LoadAsync()
        {
            Items.Clear();
            var list = await _api.GetSubstitutionsAsync();
            if (list != null) foreach (var s in list) Items.Add(s);
        }

        [RelayCommand]
        private async Task AddAsync()
        {
            var created = await _api.CreateSubstitutionAsync(new Substitution
            {
                RoomsId = RoomsId,
                TeacherSubjectsId = TeacherSubjectsId,
                NumberPair = NumberPair,
                AcademicTerm = AcademicTerm,
                PairType = PairType,
                DayOfWeek = DayOfWeek,
                TypeWeek = TypeWeek,
                Date = Date
            });
            if (created != null) Items.Add(created);
        }

        [RelayCommand]
        private async Task DeleteAsync()
        {
            if (Selected == null) return;
            await _api.DeleteSubstitutionAsync(Selected.Id);
            Items.Remove(Selected);
            Selected = null;
        }
    }
}