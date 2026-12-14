using System.Windows.Controls;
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
            Loaded += async (_, _) => await _vm.LoadAsync();
        }
    }
}