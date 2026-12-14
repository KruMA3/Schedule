using System.Windows.Controls;
using WPF.Services;
using WPF.ViewModels;

namespace WPF.Pages
{
    public partial class RolesPage : Page
    {
        private readonly RolesViewModel _vm;

        public RolesPage(ApiClient api)
        {
            InitializeComponent();
            _vm = new RolesViewModel(api);
            DataContext = _vm;
            Loaded += async (_, _) => await _vm.LoadAsync();
        }
    }
}