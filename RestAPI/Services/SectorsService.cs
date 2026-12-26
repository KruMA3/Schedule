using Microsoft.EntityFrameworkCore;
using RestAPI.Data;
using Share.Models;

namespace RestAPI.Services
{
    /// <summary>
    /// Сервис для работы с секторами.
    /// </summary>
    public class SectorsService
    {
        private readonly ScheduleDbContext _context;

        public SectorsService(ScheduleDbContext context) => _context = context;

        /// <summary>
        /// Получает список всех секторов.
        /// </summary>
        public async Task<List<Sectors>> GetAllAsync()
        {
            return await _context.Sectors
                .AsNoTracking()
                .ToListAsync();
        }

        /// <summary>
        /// Получает сектор по идентификатору.
        /// </summary>
        public async Task<Sectors?> GetByIdAsync(int id)
        {
            return await _context.Sectors
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        /// <summary>
        /// Создаёт новый сектор.
        /// </summary>
        public async Task<Sectors> CreateAsync(Sectors model)
        {
            _context.Sectors.Add(model);
            await _context.SaveChangesAsync();

            return model;
        }

        /// <summary>
        /// Обновляет данные существующего сектора.
        /// </summary>
        public async Task<bool> UpdateAsync(int id, Sectors model)
        {
            var sector = await _context.Sectors.FindAsync(id);

            if (sector == null)
                return false;

            sector.Name = model.Name;
            sector.StartTime = model.StartTime;
            sector.EndTime = model.EndTime;
            sector.SectorName = model.SectorName;

            await _context.SaveChangesAsync();

            return true;
        }

        /// <summary>
        /// Удаляет сектор.
        /// </summary>
        public async Task<bool> DeleteAsync(int id)
        {
            var sector = await _context.Sectors.FindAsync(id);

            if (sector == null)
                return false;

            _context.Sectors.Remove(sector);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
