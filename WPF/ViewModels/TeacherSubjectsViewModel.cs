using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Share.Models;
using WPF.Services;

namespace WPF.ViewModels
{
    public partial class TeacherSubjectsViewModel : ObservableObject
    {
        private readonly ApiClient _api;

        public ObservableCollection<TeacherSubjects> Items { get; } = new();

        [ObservableProperty] private TeacherSubjects? selected;
        [ObservableProperty] private int disciplinesId = 1;
        [ObservableProperty] private int teacherId = 1;
        [ObservableProperty] private int groupId = 1;
        [ObservableProperty] private int practiceTime = 1;
        [ObservableProperty] private int lectureTime = 1;
        [ObservableProperty] private int courseTime = 1;

        public TeacherSubjectsViewModel(ApiClient api) => _api = api;

        public async Task LoadAsync()
        {
            Items.Clear();
            var list = await _api.GetTeacherSubjectAsync();
            if (list != null) foreach (var s in list) Items.Add(s);
        }

        [RelayCommand]
        private async Task AddAsync()
        {
            var created = await _api.CreateTeacherSubjectAsync(new TeacherSubjects
            {
                DisciplenesId = DisciplinesId,
                TeacherId = TeacherId,
                GroupId = GroupId,
                PracticeTime = PracticeTime,
                LectureTime = LectureTime,
                CourseTime = CourseTime
            });
            if (created != null) Items.Add(created);
        }

        [RelayCommand]
        private async Task DeleteAsync()
        {
            if (Selected == null) return;
            await _api.DeleteTeacherSubjectAsync(Selected.Id);
            Items.Remove(Selected);
            Selected = null;
        }
    }
}