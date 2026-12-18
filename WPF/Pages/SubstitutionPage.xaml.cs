using System.Windows.Controls;
using Share.Enum;
using WPF.Services;
using WPF.ViewModels;

namespace WPF.Pages
{
    public partial class SubstitutionPage : Page
    {
        private readonly SubstitutionViewModel _vm;

        public SubstitutionPage(ApiClient api)
        {
            InitializeComponent();
            _vm = new SubstitutionViewModel(api);
            DataContext = _vm;

            PairTypeCombo.ItemsSource = Enum.GetValues(typeof(PairType));
            TypeWeekCombo.ItemsSource = Enum.GetValues(typeof(TypeWeek));
            GroupScopeCombo.ItemsSource = Enum.GetValues(typeof(GroupScope));

            Loaded += async (_, _) => await _vm.LoadAsync();
        }
    }
}