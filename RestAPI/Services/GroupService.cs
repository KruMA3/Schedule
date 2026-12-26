using Microsoft.EntityFrameworkCore;
using RestAPI.Data;
using Share.Models;

namespace RestAPI.Services
{
    /// <summary>
    /// Сервис для работы с учебными группами.
    /// </summary>
    public class GroupService
    {
        private readonly ScheduleDbContext _context;

        public GroupService(ScheduleDbContext context) => _context = context;

        /// <summary>
        /// Получает список всех групп.
        /// </summary>
        public async Task<List<Group>> GetAllAsync()
        {
            return await _context.Group
                .AsNoTracking()
                .ToListAsync();
        }

        /// <summary>
        /// Получает группу по идентификатору.
        /// </summary>
        public async Task<Group?> GetByIdAsync(int id)
        {
            return await _context.Group
                .AsNoTracking()
                .FirstOrDefaultAsync(g => g.Id == id);
        }

        /// <summary>
        /// Создаёт новую группу.
        /// </summary>
        public async Task<Group> CreateAsync(Group model)
        {
            _context.Group.Add(model);
            await _context.SaveChangesAsync();

            return model;
        }

        /// <summary>
        /// Обновляет данные существующей группы.
        /// </summary>
        public async Task<bool> UpdateAsync(int id, Group model)
        {
            var group = await _context.Group.FindAsync(id);

            if (group == null)
                return false;

            group.Name = model.Name;
            group.Specialty = model.Specialty;
            group.EnrollmentYear = model.EnrollmentYear;
            group.Year = model.Year;
            group.GroupNumber = model.GroupNumber;
            group.Count = model.Count;

            await _context.SaveChangesAsync();

            return true;
        }

        /// <summary>
        /// Удаляет группу.
        /// </summary>
        public async Task<bool> DeleteAsync(int id)
        {
            var group = await _context.Group.FindAsync(id);

            if (group == null)
                return false;

            _context.Group.Remove(group);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}