using System.Windows.Controls;
using WPF.Services;
using WPF.ViewModels;

namespace WPF.Pages
{
    public partial class TeacherSubjectsPage : Page
    {
        private readonly TeacherSubjectsViewModel _vm;

        public TeacherSubjectsPage(ApiClient api)
        {
            InitializeComponent();
            _vm = new TeacherSubjectsViewModel(api);
            DataContext = _vm;
            Loaded += async (_, _) => await _vm.LoadAsync();
        }
    }
}