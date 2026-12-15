using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Data;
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
        public ICollectionView View { get; }

        [ObservableProperty] private TeacherSubjects? selected;
        [ObservableProperty] private int disciplinesId = 1;
        [ObservableProperty] private int teacherId = 1;
        [ObservableProperty] private int groupId = 1;
        [ObservableProperty] private int practiceTime = 1;
        [ObservableProperty] private int lectureTime = 1;
        [ObservableProperty] private int courseTime = 1;
        [ObservableProperty] private string searchText = "";
        [ObservableProperty] private bool isEditMode;
        [ObservableProperty] private string formTitle = "Новое назначение";

        public TeacherSubjectsViewModel(ApiClient api)
        {
            _api = api;
            View = CollectionViewSource.GetDefaultView(Items);
            View.Filter = FilterItem;
        }

        partial void OnSearchTextChanged(string value) => View.Refresh();

        partial void OnSelectedChanged(TeacherSubjects? value)
        {
            if (value == null) return;
            DisciplinesId = value.DisciplenesId;
            TeacherId = value.TeacherId;
            GroupId = value.GroupId;
            PracticeTime = value.PracticeTime;
            LectureTime = value.LectureTime;
            CourseTime = value.CourseTime;
            IsEditMode = true;
            FormTitle = $"Редактирование назначения #{value.Id}";
        }

        private bool FilterItem(object obj)
        {
            if (string.IsNullOrWhiteSpace(SearchText)) return true;
            if (obj is not TeacherSubjects ts) return false;
            var q = SearchText.Trim().ToLower();
            return ts.DisciplenesId.ToString().Contains(q)
                || ts.TeacherId.ToString().Contains(q)
                || ts.GroupId.ToString().Contains(q);
        }

        public async Task LoadAsync()
        {
            Items.Clear();
            var list = await _api.GetTeacherSubjectsAsync();
            if (list != null) foreach (var s in list) Items.Add(s);
            View.Refresh();
        }

        [RelayCommand]
        private async Task SaveAsync()
        {
            if (IsEditMode && Selected != null)
            {
                Selected.DisciplenesId = DisciplinesId;
                Selected.TeacherId = TeacherId;
                Selected.GroupId = GroupId;
                Selected.PracticeTime = PracticeTime;
                Selected.LectureTime = LectureTime;
                Selected.CourseTime = CourseTime;
                await _api.UpdateTeacherSubjectAsync(Selected.Id, Selected);
            }
            else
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
            ResetForm();
            View.Refresh();
        }

        [RelayCommand] private void Reset() { Selected = null; ResetForm(); }

        private void ResetForm()
        {
            DisciplinesId = 1; TeacherId = 1; GroupId = 1;
            PracticeTime = 1; LectureTime = 1; CourseTime = 1;
            IsEditMode = false; FormTitle = "Новое назначение";
        }

        [RelayCommand]
        private async Task DeleteAsync()
        {
            if (Selected == null) return;
            await _api.DeleteTeacherSubjectAsync(Selected.Id);
            Items.Remove(Selected);
            Selected = null; ResetForm();
        }

        [RelayCommand]
        private void ExportPdf()
        {
            var headers = new[] { "Id", "Дисциплина", "Преподаватель", "Группа",
                                  "Практика", "Лекции", "Курс" };
            var rows = View.Cast<TeacherSubjects>().Select(ts => new[]
            {
                ts.Id.ToString(), ts.DisciplenesId.ToString(), ts.TeacherId.ToString(),
                ts.GroupId.ToString(), ts.PracticeTime.ToString(),
                ts.LectureTime.ToString(), ts.CourseTime.ToString()
            }).ToList();
            PdfExporter.Export("Назначения преподавателей", headers, rows);
        }
    }
}