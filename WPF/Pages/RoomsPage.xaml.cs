using System.Windows.Controls;
using WPF.Services;
using WPF.ViewModels;

namespace WPF.Pages
{
    public partial class RoomsPage : Page
    {
        private readonly RoomsViewModel _vm;

        public RoomsPage(ApiClient api)
        {
            InitializeComponent();
            _vm = new RoomsViewModel(api);
            DataContext = _vm;
            Loaded += async (_, _) => await _vm.LoadAsync();
        }
    }
}