
using Microsoft.EntityFrameworkCore;
using RestAPI.Data;
using Share.Models;

namespace RestAPI.Services
{
    /// <summary>
    /// Сервис для работы с преподавателями.
    /// </summary>
    public class TeacherService
    {
        private readonly ScheduleDbContext _context;

        public TeacherService(ScheduleDbContext context) => _context = context;

        /// <summary>
        /// Получение списка всех преподавателей.
        /// </summary>
        public async Task<List<Teacher>> GetAllAsync()
        {
            return await _context.Teacher
                .AsNoTracking()
                .Include(t => t.Role)
                .ToListAsync();
        }

        /// <summary>
        /// Получает преподавателя по идентификатору.
        /// </summary>
        public async Task<Teacher?> GetByIdAsync(int id)
        {
            return await _context.Teacher
                .AsNoTracking()
                .Include(t => t.Role)
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        /// <summary>
        /// Создает нового преподавателя.
        /// </summary>
        public async Task<Teacher> CreateAsync(Teacher model)
        {
            _context.Teacher.Add(model);
            await _context.SaveChangesAsync();

            return model;
        }

        /// <summary>
        /// Обновляет данные преподавателя.
        /// </summary>
        public async Task<bool> UpdateAsync(int id, Teacher model)
        {
            var teacher = await _context.Teacher.FindAsync(id);

            if (teacher == null)
                return false;

            teacher.FirstName = model.FirstName;
            teacher.MiddleName = model.MiddleName;
            teacher.LastName = model.LastName;
            teacher.Email = model.Email;
            teacher.RoleId = model.RoleId;

            if (!string.IsNullOrWhiteSpace(model.Password))
                teacher.Password = model.Password;

            await _context.SaveChangesAsync();

            return true;
        }

        /// <summary>
        /// Удаляет преподавателя.
        /// </summary>
        public async Task<bool> DeleteAsync(int id)
        {
            var teacher = await _context.Teacher.FindAsync(id);

            if (teacher == null)
                return false;

            _context.Teacher.Remove(teacher);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
