using System.Windows.Controls;
using WPF.Services;
using WPF.ViewModels;

namespace WPF.Pages
{
    public partial class SchedulePage : Page
    {
        private readonly ScheduleViewModel _vm;

        public SchedulePage(ApiClient api)
        {
            InitializeComponent();
            _vm = new ScheduleViewModel(api);
            DataContext = _vm;
            Loaded += async (_, _) => await _vm.LoadAsync();
        }
    }
}