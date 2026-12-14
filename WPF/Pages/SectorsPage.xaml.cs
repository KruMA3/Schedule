using System.Windows.Controls;
using WPF.Services;
using WPF.ViewModels;

namespace WPF.Pages
{
    public partial class SectorsPage : Page
    {
        private readonly SectorsViewModel _vm;

        public SectorsPage(ApiClient api)
        {
            InitializeComponent();
            _vm = new SectorsViewModel(api);
            DataContext = _vm;
            Loaded += async (_, _) => await _vm.LoadAsync();
        }
    }
}