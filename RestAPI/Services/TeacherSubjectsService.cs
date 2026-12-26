using Microsoft.EntityFrameworkCore;
using RestAPI.Data;
using Share.Models;

namespace RestAPI.Services
{
    /// <summary>
    /// Сервис для работы со связями преподавателей, дисциплин и групп.
    /// </summary>
    public class TeacherSubjectsService
    {
        private readonly ScheduleDbContext _context;

        public TeacherSubjectsService(ScheduleDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Получает список всех назначений преподавателей (порядок — по Id).
        /// </summary>
        public async Task<List<TeacherSubjects>> GetAllAsync()
        {
            return await _context.TeacherSubjects
                .AsNoTracking()
                .Include(ts => ts.Teacher)
                .Include(ts => ts.Disciplines)
                .Include(ts => ts.Group)
                .OrderBy(ts => ts.Id)
                .ToListAsync();
        }

        /// <summary>
        /// Получает назначение по идентификатору.
        /// </summary>
        public async Task<TeacherSubjects?> GetByIdAsync(int id)
        {
            return await _context.TeacherSubjects
                .AsNoTracking()
                .Include(ts => ts.Teacher)
                .Include(ts => ts.Disciplines)
                .Include(ts => ts.Group)
                .FirstOrDefaultAsync(ts => ts.Id == id);
        }

        /// <summary>
        /// Получает все назначения конкретного преподавателя (порядок — по Id).
        /// </summary>
        public async Task<List<TeacherSubjects>> GetByTeacherIdAsync(int teacherId)
        {
            return await _context.TeacherSubjects
                .AsNoTracking()
                .Include(ts => ts.Teacher)
                .Include(ts => ts.Disciplines)
                .Include(ts => ts.Group)
                .Where(ts => ts.TeacherId == teacherId)
                .OrderBy(ts => ts.Id)
                .ToListAsync();
        }

        /// <summary>
        /// Получает все назначения конкретной группы (порядок — по Id).
        /// </summary>
        public async Task<List<TeacherSubjects>> GetByGroupIdAsync(int groupId)
        {
            return await _context.TeacherSubjects
                .AsNoTracking()
                .Include(ts => ts.Teacher)
                .Include(ts => ts.Disciplines)
                .Include(ts => ts.Group)
                .Where(ts => ts.GroupId == groupId)
                .OrderBy(ts => ts.Id)
                .ToListAsync();
        }

        /// <summary>
        /// Проверяет существование преподавателя, дисциплины и группы.
        /// </summary>
        public async Task<bool> ReferencesExistAsync(TeacherSubjects model)
        {
            var teacherExists = await _context.Teacher
                .AnyAsync(t => t.Id == model.TeacherId);

            var disciplineExists = await _context.Disciplines
                .AnyAsync(d => d.Id == model.DisciplinesId);

            var groupExists = await _context.Group
                .AnyAsync(g => g.Id == model.GroupId);

            return teacherExists && disciplineExists && groupExists;
        }

        /// <summary>
        /// Создаёт новое назначение преподавателя на дисциплину и группу.
        /// </summary>
        public async Task<TeacherSubjects> CreateAsync(TeacherSubjects model)
        {
            var teacherSubject = new TeacherSubjects
            {
                TeacherId = model.TeacherId,
                DisciplinesId = model.DisciplinesId,
                GroupId = model.GroupId,
                PracticeTime = model.PracticeTime,
                LectureTime = model.LectureTime,
                CourseTime = model.CourseTime
            };

            _context.TeacherSubjects.Add(teacherSubject);
            await _context.SaveChangesAsync();

            return teacherSubject;
        }

        /// <summary>
        /// Обновляет существующее назначение.
        /// </summary>
        public async Task<bool> UpdateAsync(int id, TeacherSubjects model)
        {
            var teacherSubject = await _context.TeacherSubjects
                .FindAsync(id);

            if (teacherSubject == null)
                return false;

            teacherSubject.TeacherId = model.TeacherId;
            teacherSubject.DisciplinesId = model.DisciplinesId;
            teacherSubject.GroupId = model.GroupId;
            teacherSubject.PracticeTime = model.PracticeTime;
            teacherSubject.LectureTime = model.LectureTime;
            teacherSubject.CourseTime = model.CourseTime;

            await _context.SaveChangesAsync();

            return true;
        }

        /// <summary>
        /// Удаляет назначение преподавателя.
        /// </summary>
        public async Task<bool> DeleteAsync(int id)
        {
            var teacherSubject = await _context.TeacherSubjects
                .FindAsync(id);

            if (teacherSubject == null)
                return false;

            _context.TeacherSubjects.Remove(teacherSubject);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}