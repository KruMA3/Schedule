using System.Windows.Controls;
using WPF.Services;
using WPF.ViewModels;

namespace WPF.Pages
{
    /// <summary>
    /// Логика взаимодействия для TeacherSubjectsPage.xaml
    /// </summary>
    public partial class TeacherSubjectsPage : Page
    {
        private readonly TeacherViewModel _vm;
        public TeacherSubjectsPage(ApiClient api)
        {
            InitializeComponent();
            _vm = new TeacherViewModel(api);
            DataContext = _vm;
            Loaded += async (_, _) => await _vm.LoadAsync();

        }
    }
}
