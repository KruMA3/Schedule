using System.Windows.Controls;
using WPF.Services;
using WPF.ViewModels;

namespace WPF.Pages
{
    public partial class GroupPage : Page
    {
        private readonly GroupViewModel _vm;

        public GroupPage(ApiClient api)
        {
            InitializeComponent();
            _vm = new GroupViewModel(api);
            DataContext = _vm;
            Loaded += async (_, _) => await _vm.LoadAsync();
        }
    }
}