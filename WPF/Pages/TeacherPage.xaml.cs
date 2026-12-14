using System.Windows.Controls;
using WPF.Services;
using WPF.ViewModels;

namespace WPF.Pages
{
    public partial class TeacherPage : Page
    {
        private readonly TeacherViewModel _vm;

        public TeacherPage(ApiClient api)
        {
            InitializeComponent();
            _vm = new TeacherViewModel(api);
            DataContext = _vm;
            Loaded += async (_, _) => await _vm.LoadAsync();
        }
    }
}