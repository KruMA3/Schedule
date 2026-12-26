using System.Windows;
using WPF.Pages;
using WPF.Services;

namespace WPF
{
    public partial class MainWindow : Window
    {
        private readonly ApiClient _api = new();

        public MainWindow()
        {
            InitializeComponent();
        }

        private void OpenDisciplines_Click(object sender, RoutedEventArgs e)
            => frame.Navigate(new DisciplinesPage(_api));

        private void OpenGroups_Click(object sender, RoutedEventArgs e)
            => frame.Navigate(new GroupPage(_api));

        private void OpenRooms_Click(object sender, RoutedEventArgs e)
            => frame.Navigate(new RoomsPage(_api));

        private void OpenTeachers_Click(object sender, RoutedEventArgs e)
            => frame.Navigate(new TeacherPage(_api));

        private void OpenSchedule_Click(object sender, RoutedEventArgs e)
            => frame.Navigate(new SchedulePage(_api));

        private void OpenSubstitutions_Click(object sender, RoutedEventArgs e)
            => frame.Navigate(new SubstitutionPage(_api));

        private void OpenRoles_Click(object sender, RoutedEventArgs e)
            => frame.Navigate(new RolesPage(_api));

        private void OpenSectors_Click(object sender, RoutedEventArgs e)
            => frame.Navigate(new SectorsPage(_api));

        private void OpenTeacherSubjects_Click(object sender, RoutedEventArgs e)
            => frame.Navigate(new TeacherSubjectsPage(_api));

        private void OpenScheduleConstructor_Click(object sender, RoutedEventArgs e)
        {
            var win = new ScheduleConstructorWindow(_api);
            win.Owner = this;
            win.ShowDialog();
        }

        private void OpenAutoScheduleConstructor_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}