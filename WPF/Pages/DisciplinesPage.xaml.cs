using System.Windows.Controls;
using WPF.Services;
using WPF.ViewModels;

namespace WPF.Pages
{
    public partial class DisciplinesPage : Page
    {
        private readonly DisciplinesViewModel _vm;

        public DisciplinesPage(ApiClient api)
        {
            InitializeComponent();
            _vm = new DisciplinesViewModel(api);
            DataContext = _vm;
            Loaded += async (_, _) => await _vm.LoadAsync();
        }
    }
}