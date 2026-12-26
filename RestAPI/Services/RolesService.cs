using Microsoft.EntityFrameworkCore;
using RestAPI.Data;
using Share.Models;

namespace RestAPI.Services
{
    /// <summary>
    /// Сервис для получения ролей пользователей.
    /// </summary>
    public class RolesService
    {
        private readonly ScheduleDbContext _context;

        public RolesService(ScheduleDbContext context) => _context = context;

        /// <summary>
        /// Получает список всех ролей.
        /// </summary>
        public async Task<List<Roles>> GetAllAsync()
        {
            return await _context.Roles
                .AsNoTracking()
                .ToListAsync();
        }

        /// <summary>
        /// Получает роль по идентификатору.
        /// </summary>
        public async Task<Roles?> GetByIdAsync(int id)
        {
            return await _context.Roles
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.Id == id);
        }
    }
}
